using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
namespace UniversalPaperclipsXbox.Ascent
{
 [DataContract] public sealed class OperatingPlan
 {
  [DataMember] public int AssetId,TargetBatches=5;
  [DataMember] public string Recipe,Notice="";
  [DataMember] public bool Enabled,Purchase,Sell;
  [DataMember] public decimal Budget=20,Spent;
  [DataMember] public long Window;
 }
 public sealed partial class CampaignEngine
 {
  bool applyingPlan;
  public OperatingPlan PlanFor(int id)=>State.Plans.FirstOrDefault(p=>p.AssetId==id);
  public decimal PayrollPerHour=>State.Workers.Where(w=>!w.Retired).Sum(w=>HourlyWage(w))*(State.Overtime?1.5m:1);
  public decimal ProtectedCash=>State.MaintenanceReserve+Math.Max(5,PayrollPerHour/12);
  public decimal InTransit(int id,string item)=>State.Shipments.Where(s=>s.To==id&&s.Item==item).Sum(s=>s.Amount);
  public decimal FinishedStock(string item)=>State.Assets.Sum(a=>Get(a.Stock,item))+State.Shipments.Sum(s=>s.Item==item?s.Amount:0);
  public int TransportLanes=>1+State.Workers.Count(w=>w.Role=="laborer"&&!w.Retired&&w.Assignment==-1&&w.Arrival==0&&w.Commute==0&&w.Fatigue<95)+(State.Tech>=3?2:0)+(Installed("operations")?1:0)+(State.Phase>=3?State.Assets.Count(a=>a.Robotic):0);
  public decimal TransportLimit=>State.Tech<2?8:State.Tech<5?30:80;
  public decimal KeepForWork(Asset a,string item)
  {
   decimal keep=Content.Recipe.TryGetValue(a.Recipe,out var r)&&r.Input.ContainsKey(item)&&(a.Queue>0||a.Pending!=""||PlanFor(a.Id)?.Enabled==true)?r.Input[item]*2:0;
   if(EnergyCatalog.ByKind.TryGetValue(a.Kind,out var g)&&g.Fuel==item)keep=Math.Max(keep,item=="nuclearfuel"?.01m:5);
   keep+=State.Maintenance.Count(m=>m.AssetId==a.Id&&m.Status=="queued"&&m.Mode!="inspect"&&m.Part==item);
   return keep;
  }
  public decimal AvailableToShip(Asset a,string item)=>Math.Max(0,Get(a.Stock,item)-KeepForWork(a,item));
  Result PlanCommand(Command c,Asset a)
  {
   if(c.Kind!=CommandKind.Plan&&c.Kind!=CommandKind.PlanBudget)return null;
   if(a==null||a.Id==0||a.Construction>0)return Result.No("Choose a completed production building","Choisissez un bâtiment de production terminé");
   var p=PlanFor(a.Id);
   if(c.Kind==CommandKind.PlanBudget){if(p==null)return Result.No("Choose a plan first","Choisissez d'abord un plan");p.Budget=p.Budget>=100?10:p.Budget==10?20:p.Budget==20?50:100;return Result.Yes();}
   if(c.Key=="off"){if(p!=null)p.Enabled=false;return Result.Yes("Plan suspended; already ordered batches finish","Plan suspendu; les lots déjà commandés se terminent");}
   if(!Content.Recipe.TryGetValue(c.Key,out var recipe)||recipe.Machine!=a.Kind||recipe.Tech>State.Tech||a.Recipe!=c.Key||c.Other<0||c.Other>2||c.Amount<1||c.Amount>10||c.Amount!=Math.Floor(c.Amount))return Result.No("Choose a product first, then a target of 1–10 batches","Choisissez un produit, puis une cible de 1 à 10 lots");
   if(c.Other==2&&State.Tech<1)return Result.No("Workshop organization unlocks automatic sales","L'organisation de l'atelier débloque les ventes automatiques");
   if(p==null){p=new OperatingPlan{AssetId=a.Id,Recipe=c.Key,Window=State.Ticks/1200};State.Plans.Add(p);}
   // Changing settings never refreshes spending allowance or cancels reserved work.
   p.Recipe=c.Key;p.Enabled=true;p.TargetBatches=(int)c.Amount;p.Purchase=c.Other>0;p.Sell=c.Other==2;p.Notice="";a.RepeatOrders=false;
   return Result.Yes("Plan saved. Manual product orders suspend it; paused machines stay paused.","Plan enregistré. Une commande manuelle le suspend; une machine en pause y reste.");
  }
  bool PlanExecute(Command c){applyingPlan=true;try{return Execute(c).Ok;}finally{applyingPlan=false;}}
  void AdvancePlans()
  {
   foreach(var p in State.Plans.OrderBy(x=>x.AssetId)){
    if(!p.Enabled)continue;var a=Find(p.AssetId);if(a==null)continue;
    if(p.Window!=State.Ticks/1200){p.Window=State.Ticks/1200;p.Spent=0;}
    if(State.Phase>=6||State.Phase>=4&&!a.Isolated){p.Notice="authority";continue;}
    if(a.Stopped||a.Isolated||a.Construction>0||a.Fault!=""){p.Notice="stopped";continue;}
    var r=Content.Recipe[p.Recipe];var output=r.Output.First(x=>x.Key!="scrap"&&x.Key!="slag"&&x.Key!="tailings");
    if(a.Recipe!=p.Recipe){p.Enabled=false;p.Notice="override";continue;}
    if(p.Sell){
     // Protect promises and all inputs being used by another active line.
     decimal promised=State.CustomerOrders.Where(o=>o.Product==output.Key).Sum(o=>o.Quantity);
     foreach(var store in State.Assets.Where(x=>x.Road&&!x.Isolated&&x.Construction==0).OrderBy(x=>x.Id)){
      decimal free=Math.Max(0,Get(store.Stock,output.Key)-KeepForWork(store,output.Key)-promised);promised=Math.Max(0,promised-Get(store.Stock,output.Key));
      decimal q=Math.Min(free,Math.Max(0,MarketDemand(Content.Item[output.Key])-Get(State.MarketSold,output.Key)));
      if(q>0)PlanExecute(new Command{Kind=CommandKind.Sell,Target=store.Id,Key=output.Key,Amount=Math.Min(10000,q)});
     }
    }
    decimal committed=State.Assets.Where(x=>x.Recipe==p.Recipe).Sum(x=>x.Queue*output.Value);
    bool target=FinishedStock(output.Key)+committed>=output.Value*p.TargetBatches;
    p.Notice=target?"target":"working";
    if(!target&&a.Queue==0&&a.Pending=="")PlanExecute(new Command{Kind=CommandKind.Queue,Target=a.Id,Key=p.Recipe,Amount=1});
    if(a.Queue==0&&a.Pending=="")continue;
    if(!p.Purchase)continue;
    foreach(var input in r.Input){
     decimal available=Get(a.Stock,input.Key)+InTransit(a.Id,input.Key);
     // Prefer existing, unreserved local supply before importing more.
     available+=State.Assets.Where(x=>x.Id!=a.Id&&x.Road&&!x.Isolated&&x.Construction==0).Sum(x=>AvailableToShip(x,input.Key));
     decimal q=Math.Max(0,input.Value*2-available);var item=Content.Item[input.Key];
     q=Math.Min(q,Free(a)/item.Mass);if(item.Unit=="pc")q=Math.Floor(q);
     if(q<=0)continue;if(item.Buy<=0){p.Notice="supply";continue;}
     decimal allowance=Math.Max(0,Math.Min(p.Budget-p.Spent,State.Cash-ProtectedCash));
     q=Math.Min(q,item.Unit=="pc"?Math.Floor(allowance/item.Buy):Math.Floor(allowance/item.Buy*100)/100);
     if(q<=0||q<Math.Max(0,input.Value-Get(a.Stock,input.Key)-InTransit(a.Id,input.Key))){p.Notice="budget";continue;}
     decimal price=Math.Round(q*item.Buy,2,MidpointRounding.AwayFromZero);
     if(price<=0||price>p.Budget-p.Spent||State.Cash-price<ProtectedCash){p.Notice="budget";continue;}
     if(PlanExecute(new Command{Kind=CommandKind.Buy,Target=a.Id,Key=input.Key,Amount=q}))p.Spent+=price;else p.Notice="supply";
    }
   }
  }
  public string PlanSummary(OperatingPlan p,bool fr)
  {
   if(p==null)return fr?"Aucun plan. Vos commandes restent manuelles.":"No plan. You control each production order.";
   var r=Content.Recipe[p.Recipe];var product=r.Output.First(x=>x.Key!="scrap"&&x.Key!="slag"&&x.Key!="tailings");var item=Content.Item[product.Key];
   string notice=p.Notice=="budget"?(fr?"Achats retenus : budget ou réserve protégée.":"Purchases held: spending cap or protected cash."):p.Notice=="target"?(fr?"Cible atteinte, commandes en cours comprises.":"Target reached, including queued batches."):p.Notice=="authority"?(fr?"Plan manuel suspendu par l'autorité autonome.":"Manual plan suspended by autonomous authority."):"";
   return (p.Enabled?(fr?"ACTIF":"ACTIVE"):(fr?"SUSPENDU":"SUSPENDED"))+" · "+(product.Value*p.TargetBatches)+" "+item.Unit+" "+(fr?item.Fr:item.En)+"\n"+(fr?"Cible : stock de toute l'usine + commandes. Intrants et espace restent locaux.":"Target counts factory stock + queued orders. Materials and space remain local.")+"\n"+(p.Purchase?(fr?"Achats : ":"Purchases: ")+p.Spent.ToString("0.00")+" / $"+p.Budget+(fr?" par 5 min actives":" per 5 active min"):(fr?"Matériaux disponibles uniquement":"Existing materials only"))+"\n"+(fr?"Trésorerie protégée : ":"Protected cash: ")+ProtectedCash.ToString("C2")+". "+(fr?"Vente automatique : ":"Automatic sales: ")+(p.Sell?(fr?"oui":"on"):(fr?"non":"off"))+"\n"+notice;
  }
 }
}
