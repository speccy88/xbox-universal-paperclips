using System;
using System.Linq;
namespace UniversalPaperclipsXbox.Ascent
{
 public sealed partial class CampaignEngine
 {
  bool RoboticService(string kind)=>State.Assets.Any(a=>a.Kind==kind&&a.Robotic&&a.Construction==0&&!a.Isolated&&a.Status=="running");
  public string AutonomyRequirements(bool fr)=>
   (fr?"Générateurs robotiques en marche : ":"Live robotic generators: ")+State.Assets.Count(a=>EnergyCatalog.ByKind.ContainsKey(a.Kind)&&a.Robotic&&a.Status=="running")+" / 2\n"+
   (fr?"Coordination robotique alimentée : ":"Powered robotic coordination: ")+RoboticService("compute")+"\n"+
   (fr?"Maintenance robotique alimentée : ":"Powered robotic maintenance: ")+RoboticService("maintenance")+"\n"+
   (fr?"Dépôt — carburant / pièces / roulements : ":"Depot — fuel / parts / bearings: ")+Get(Depot.Stock,"fuel").ToString("0.0")+" / 10 kg · "+Get(Depot.Stock,"parts")+" / 6 · "+Get(Depot.Stock,"bearing")+" / 3\n"+
   (fr?"Une ligne robotique configurée et trois domaines délégués sont également requis. Le point de contrôle sera créé avant ratification.":"A configured robotic production line and three delegated domains are also required. A checkpoint is created before ratification.");
  public bool AutonomousReady=>RoboticService("compute")&&RoboticService("maintenance")&&State.Assets.Count(a=>EnergyCatalog.ByKind.ContainsKey(a.Kind)&&a.Robotic&&a.Status=="running")>=2&&State.Assets.Any(a=>a.Id!=0&&a.Robotic&&a.Recipe!=""&&!a.Isolated&&a.Road)&&Get(Depot.Stock,"fuel")>=10&&Get(Depot.Stock,"parts")>=6&&Get(Depot.Stock,"bearing")>=3;
  void AutonomousPolicies()
  {
   foreach(var a in State.Assets.Where(x=>!x.Isolated&&!x.Dormant&&x.Id!=0).OrderBy(x=>EnergyCatalog.ByKind.ContainsKey(x.Kind)?0:x.Kind=="maintenance"||x.Kind=="compute"?1:2).ThenBy(x=>x.Id).ToArray()){
    if(a.Fault!=""||a.Condition<45)Execute(new Command{Kind=CommandKind.Repair,Target=a.Id,Key=a.Fault!=""?"corrective":"preventive",AI=true});
    if(State.Delegated>=2&&Content.Recipe.TryGetValue(a.Recipe,out var scheduled)){var product=scheduled.Output.First();decimal onHand=State.Assets.Sum(x=>Get(x.Stock,product.Key));decimal limit=Content.Item[product.Key].Unit=="pc"&&Content.Item[product.Key].Sell>0?Math.Max(product.Value*2,MarketDemand(Content.Item[product.Key])/2):product.Value*4;bool halt=onHand>=limit;if(a.Stopped!=halt)Execute(new Command{Kind=CommandKind.Stop,Target=a.Id,AI=true});}
    if(a.Robotic&&!a.Power)Execute(new Command{Kind=CommandKind.Power,Target=a.Id,AI=true});
    if(State.Delegated>=2&&!a.Stopped&&(State.Phase<5||a.Robotic)&&a.Queue<2&&a.Recipe!="")Execute(new Command{Kind=CommandKind.Queue,Target=a.Id,Key=a.Recipe,Amount=5,AI=true});
    if(State.Delegated<3)continue;
    if(EnergyCatalog.ByKind.TryGetValue(a.Kind,out var generator)&&generator.Fuel!="")Restock(a,generator.Fuel,generator.Fuel=="nuclearfuel"?.01m:10);
    if(!a.Stopped&&(State.Phase<5||a.Robotic)&&Content.Recipe.TryGetValue(a.Recipe,out var r)&&Staffed(a,r.Role))foreach(var input in r.Input)Restock(a,input.Key,input.Value*4);
    foreach(var m in State.Maintenance.Where(m=>m.AssetId==a.Id&&m.Status=="queued"&&m.Mode!="inspect"))Restock(a,m.Part,1);
    if(State.Phase>=5&&State.RemoteSites>=3&&!a.Robotic&&a.Kind!="plot"&&a.Kind!="warehouse"&&a.Kind!="housing"&&a.Kind!="shelter"){
     if(State.Cash>=Content.Item["robot"].Buy+Math.Max(100,ProtectedCash))Restock(a,"robot",1);if(Get(a.Stock,"robot")>=1)Execute(new Command{Kind=CommandKind.Automate,Target=a.Id,AI=true});
    }
   }
   if(State.Delegated<3)return;
   // Never sell the production inputs, spares or regional expansion kits that sustain autonomy.
   var protectedItems=State.Assets.Where(a=>a.Recipe!=""&&Content.Recipe.ContainsKey(a.Recipe)).SelectMany(a=>Content.Recipe[a.Recipe].Input.Keys).Concat(new[]{"fuel","parts","bearing","sensor","robot","assembly","electronics","drive","cabinet"}).Distinct().ToArray();
   foreach(var a in State.Assets.Where(a=>a.Road&&!a.Isolated))foreach(var item in Content.Items.Where(i=>i.Sell>0)){decimal reserve=0;if(protectedItems.Contains(item.Id)){reserve=State.Assets.Where(x=>Content.Recipe.ContainsKey(x.Recipe)).Sum(x=>Get(Content.Recipe[x.Recipe].Input,item.Id)*4)+(item.Id=="parts"?6:item.Id=="bearing"?3:item.Id=="robot"||item.Id=="assembly"?1:0);}
    decimal global=State.Assets.Sum(x=>Get(x.Stock,item.Id));decimal local=Math.Max(0,Get(a.Stock,item.Id)-LocalReserve(a,item.Id));decimal qty=Math.Min(local,Math.Min(Math.Max(0,global-reserve),Math.Max(0,MarketDemand(item)-Get(State.MarketSold,item.Id))));if(item.Unit=="pc")qty=Math.Floor(qty);if(qty>0)Execute(new Command{Kind=CommandKind.Sell,Target=a.Id,Key=item.Id,Amount=Math.Min(10000,qty),AI=true});}
   BalanceDispatchStore();Restock(Depot,"fuel",12);Restock(Depot,"parts",6);Restock(Depot,"bearing",3);
   if(State.Phase>=5&&State.RemoteSites<3){Restock(Depot,"assembly",1);Restock(Depot,"robot",1);}
   // Human displacement is recorded gradually by AdvanceDisplacement, never by a blanket wipe.
  }
  void BalanceDispatchStore()
  {
   if(Free(Depot)>=30)return;
   foreach(var stock in Depot.Stock.OrderBy(x=>x.Key).ToArray()){
    decimal keep=stock.Key=="fuel"?12:stock.Key=="parts"?6:stock.Key=="bearing"?3:stock.Key=="robot"||stock.Key=="assembly"?1:0;if(stock.Value<=keep)continue;
    var item=Content.Item[stock.Key];var destination=State.Assets.FirstOrDefault(x=>x.Kind=="warehouse"&&x.Road&&!x.Isolated&&x.Construction==0&&Free(x)>=item.Mass);
    decimal q=Math.Min(stock.Value-keep,30/item.Mass);if(destination!=null)q=Math.Min(q,Free(destination)/item.Mass);else q=Math.Min(q,Math.Max(0,MarketDemand(item)-Get(State.MarketSold,item.Id)));
    if(item.Unit=="pc")q=Math.Floor(q);if(q<=0)continue;
    Execute(new Command{Kind=destination==null?CommandKind.Sell:CommandKind.Transfer,Target=Depot.Id,Other=destination?.Id??0,Key=item.Id,Amount=q,AI=true});if(Free(Depot)>=30)break;
   }
  }
  void Restock(Asset a,string item,decimal target)
  {
   decimal incoming=State.Shipments.Where(s=>s.To==a.Id&&s.Item==item).Sum(s=>s.Amount);decimal shortage=target-Get(a.Stock,item)-incoming;
   if(shortage<=0||Content.Item[item].Buy<=0)return;
   if(Content.Item[item].Unit=="pc")shortage=Math.Ceiling(shortage);
   var source=State.Assets.Where(x=>x!=a&&x.Road&&!x.Isolated&&x.Construction==0&&Get(x.Stock,item)>LocalReserve(x,item)).OrderBy(x=>Distance(x.Site,a.Site)).FirstOrDefault();
   if(source!=null){decimal transfer=Math.Min(shortage,Math.Min(Get(source.Stock,item)-LocalReserve(source,item),Math.Min(Free(a),80)/Content.Item[item].Mass));if(Content.Item[item].Unit=="pc")transfer=Math.Floor(transfer);if(transfer>0)Execute(new Command{Kind=CommandKind.Transfer,Target=source.Id,Other=a.Id,Key=item,Amount=transfer,AI=true});return;}
   Execute(new Command{Kind=CommandKind.Buy,Target=a.Id,Key=item,Amount=shortage,AI=true});
  }
  decimal LocalReserve(Asset a,string item)
  {
   if(a.Id==0){if(item=="fuel")return 12;if(item=="parts")return 6;if(item=="bearing")return 3;if(item=="assembly"||item=="robot")return 1;}
   if(EnergyCatalog.ByKind.TryGetValue(a.Kind,out var generator)&&generator.Fuel==item)return item=="nuclearfuel"?.01m:5;
   if(Content.Recipe.TryGetValue(a.Recipe,out var recipe))return Get(recipe.Input,item)*2;
   // Storage and a robot-producing line hold distributable stock, not a
   // privately reserved retrofit. Preserve a delivered robot at its installation.
   return item=="robot"&&!a.Robotic&&a.Kind!="warehouse"&&a.Recipe!="robot"?1:0;
  }
 }
}
