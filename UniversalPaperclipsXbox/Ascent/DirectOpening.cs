using System;
using System.Linq;
using System.Collections.Generic;
namespace UniversalPaperclipsXbox.Ascent
{
 public sealed partial class CampaignEngine
 {
  public bool DirectIntro=>State.Tactile&&State.Tech<2;
  public decimal WireClips=>Math.Floor(Get(Depot.Stock,"wire")/.002m);
  public bool WireCredit=>State.Cash<SpoolPrice&&State.Debt==0&&FinishedStock("wire")==0&&FinishedStock("clips")==0&&Free(Depot)>=2&&!Depot.Isolated;
  public decimal ClipperPrice=>5+State.Clippers*3;
  public const decimal SpoolPrice=4,WorkshopKitPrice=152.5m;
  public Asset FirstWorkshop=>State.Assets.FirstOrDefault(a=>a.Kind=="workshop");
  public bool WorkshopDiscovered=>State.Clippers>0&&Get(State.Produced,"clips")>=500;
  Result DirectCommand(Command c)
  {
   if(!State.Tactile||c.AI)return Result.No("Unavailable in this campaign","Indisponible dans cette campagne");
   switch(c.Key){
    case "clip":
     if(Depot.Pending!="")return Result.No("Finish the reserved job first","Terminez la tâche réservée");
     if(!DirectClips(1))return Result.No("WIRE EMPTY","PLUS DE FIL");
     return Result.Yes("+1","+1");
    case "credit-wire":
     if(!WireCredit)return Result.No("Wire credit unavailable","Crédit de fil indisponible");
     Earn(4,"debt","financing");State.Debt=4;return DirectCommand(new Command{Kind=CommandKind.Tactile,Key="spool"});
    case "spool":
     if(Free(Depot)<2||Depot.Isolated||!Pay(SpoolPrice,"inventory"))return Result.No("$4 · 2 kg free space required","4 $ · 2 kg libres requis");
     Add(State.Books.InventoryCost,"wire",SpoolPrice);PutStock(Depot,"wire",2,90);State.ExternalMass+=2;
     return Result.Yes("+1,000 wire","+1 000 fil");
    case "clipper":
     if(State.Clippers>=4||!CapitalPay(ClipperPrice))return Result.No("Autoclipper funds or counter space unavailable","Fonds ou espace insuffisants");
     Depot.AcquisitionCost+=ClipperPrice;Depot.BookValue+=ClipperPrice;State.Clippers++;
     RecordMilestone("autoclipper-"+State.Clippers,"AUTOCLIPPER · +1 clip/s","AUTOCLIPPER · +1 trombone/s");return Result.Yes();
    case "workshop":
     if(!WorkshopDiscovered||FirstWorkshop!=null||State.Cash-State.MaintenanceReserve<WorkshopKitPrice)return Result.No("Workshop: 500 clips made and $152.50","Atelier : 500 trombones et 152,50 $");
     int site=Enumerable.Range(1,8).FirstOrDefault(p=>!State.Assets.Any(a=>a.Site/10==0&&a.Site<p+2&&a.Site+Content.Building[a.Kind].Width>p));
     if(site==0)return Result.No("No adjacent two-plot site","Aucun terrain adjacent de deux cases");
     CapitalPay(25,"research");CapitalPay(WorkshopKitPrice-25);State.ExternalMass+=15;State.UsedMass+=15;
     State.Tech=Math.Max(1,State.Tech);State.ChapterTicks.Add(State.Ticks);
     State.Assets.Add(new Asset{Id=State.NextId++,Kind="workshop",Site=site,Road=true,Contractor=true,Construction=24,AcquisitionCost=127.5m,BookValue=127.5m});return Result.Yes();
    case "operator":
     var shop=FirstWorkshop;
     if(shop==null||shop.Construction>0||State.Workers.Any(w=>!w.Retired&&w.Assignment==shop.Id))return Result.No("Workshop is not ready or already staffed","Atelier indisponible ou déjà pourvu");
     // This is one explicit hire-and-assign action. Arrival and wages remain real.
     var hired=Execute(new Command{Kind=CommandKind.Hire,Key="operator"});if(!hired.Ok)return hired;
     var worker=State.Workers.Last();worker.Assignment=shop.Id;worker.OriginSite=0;
     if(shop.Recipe==""){shop.Recipe="staples";shop.Queue=5;}
     if(PlanFor(shop.Id)==null)State.Plans.Add(new OperatingPlan{AssetId=shop.Id,Recipe=shop.Recipe,Enabled=true,TargetBatches=2,Window=State.Ticks/1200});
     return Result.Yes(worker.Name+" → workshop · 15 s",worker.Name+" → atelier · 15 s");
    case "engineer":return Execute(new Command{Kind=CommandKind.Hire,Key="engineer"});
    case "power":return Execute(new Command{Kind=CommandKind.Research});
    case "retail":State.AutoRetail=!State.AutoRetail;return Result.Yes();
    case "repay":return Execute(new Command{Kind=CommandKind.Dividend});

   }
   return Result.No("Unknown control","Commande inconnue");
  }
  bool DirectClips(int count)
  {
   decimal wire=count*.002m;if(count<=0||Get(Depot.Stock,"wire")<wire||Depot.Stopped||Depot.Isolated)return false;
   decimal cost=RemoveCost("wire",wire);RemoveStock(Depot,"wire",wire);Add(State.Books.InventoryCost,"clips",cost);
   PutStock(Depot,"clips",count,90);Add(State.Produced,"clips",count);RecordOutput("clips",count);return true;
  }
  void AdvanceDirect()
  {
   if(!State.Tactile)return;
   // Up to four co-located countertop appliances share the yard's local stock.
   // A purchased 0.2 kW retail mains connection cannot power industrial buildings.
   bool operating=State.Clippers>0&&!Depot.Stopped&&!Depot.Isolated&&!Depot.Dormant&&Depot.Fault==""&&State.CounterUtility<.01m&&WireClips>0;
   if(operating){State.ClipperFraction+=Step;State.CounterUtility+=(decimal)Step*State.Clippers/6000m;State.EnergyKWh+=(decimal)(Step*.05*State.Clippers/3600);Depot.RunSeconds+=Step;Depot.Status="running";
    if(State.ClipperFraction>=1){State.ClipperFraction-=1;DirectClips(Math.Min(State.Clippers,(int)Math.Min(4,WireClips)));}}
   else if(Depot.Pending=="")Depot.Status=WireClips==0?"input":"idle";
   if(State.CounterUtility>=.01m&&Pay(.01m,"energy"))State.CounterUtility-=.01m;
   if(State.AutoRetail&&State.Phase<4&&State.Ticks%4==0){
    decimal clips=Math.Min(8,CampaignMenus.ClipsToSell(this));if(clips>0)Execute(new Command{Kind=CommandKind.Sell,Key="clips",Amount=clips});
    if(State.Ticks%20==0){decimal staples=Math.Min(20,Math.Min(Get(Depot.Stock,"staples"),Math.Max(0,MarketDemand(Content.Item["staples"])-Get(State.MarketSold,"staples"))));if(staples>0&&!State.CustomerOrders.Any(o=>o.Product=="staples"))Execute(new Command{Kind=CommandKind.Sell,Key="staples",Amount=staples});}
   }
  }
 }
 public static class DirectMenu
 {
  static MenuEntry Button(string en,string fr,string key,string icon,string detail="",string detailFr="")=>new MenuEntry(en,fr,command:new Command{Kind=CommandKind.Tactile,Key=key}){Icon=icon,DetailEn=detail,DetailFr=detailFr};
  public static List<MenuEntry> Rows(CampaignEngine e)
  {
   var s=e.State;var rows=new List<MenuEntry>{Button("Make paperclip  ·  +1","Fabriquer un trombone  ·  +1","clip","clip"),Button("Buy wire  ·  $4  /  1,000","Acheter du fil  ·  4 $  /  1 000","spool","wire")};
   if(s.Clippers<4)rows.Add(Button("Autoclipper  ·  $"+e.ClipperPrice+"  ·  +1 / s","Autoclipper  ·  "+e.ClipperPrice+" $  ·  +1 / s","clipper","machine","Makes 1 clip/s using wire at this counter. No operator needed. Retail electricity costs $0.01 per 60 running seconds per unit; 0.05 kW each, four outlets. Press A to keep making clips yourself.","Produit 1 trombone/s avec le fil du comptoir. Aucun opérateur. Électricité : 0,01 $ par 60 secondes actives, 0,05 kW par appareil, quatre prises. A fabrique aussi vos propres trombones."));
   if(e.WireCredit)rows[1]=Button("Wire on credit  ·  borrow $4","Fil à crédit  ·  emprunter 4 $","credit-wire","wire","One emergency spool loan. 1% interest per five active minutes. Repay from sales before borrowing again.","Emprunt pour une bobine de secours. Intérêt de 1 % par cinq minutes actives. Remboursez avec vos ventes avant de réemprunter.");
   if(s.Debt>0)rows.Add(Button("Repay wire loan  ·  $"+s.Debt.ToString("0.00"),"Rembourser le fil  ·  "+s.Debt.ToString("0.00")+" $","repay","cash"));
   var shop=e.FirstWorkshop;
   if(e.WorkshopDiscovered&&shop==null)rows.Add(Button("Workshop  ·  $152.50","Atelier  ·  152,50 $","workshop","factory","Includes the building, materials, installation crew and workshop capability. Makes staples with an operator.","Bâtiment, matériaux, équipe d'installation et savoir-faire compris. Fabrique des agrafes avec un opérateur."));
   if(shop!=null&&shop.Construction==0&&!s.Workers.Any(w=>!w.Retired&&w.Assignment==shop.Id))rows.Add(Button("Hire operator  ·  $20  →  500 staples / batch","Embaucher  ·  20 $  →  500 agrafes / lot","operator","worker","Assigned directly to this workshop. $18/hour wages, 15 seconds to arrive. Production uses local wire; the saved plan repeats batches and can be overridden in Production.","Affectation directe à cet atelier. Salaire : 18 $/heure, arrivée dans 15 secondes. Fil local requis; plan répétitif modifiable en Production."));
   if(shop!=null&&s.Tech<2&&s.Workers.Any(w=>!w.Retired&&w.Assignment==shop.Id))rows.Add(new MenuEntry("Workshop production","Production de l’atelier","visit:1"));
   if(shop!=null&&shop.RunSeconds>0&&s.Tech==1){if(!s.Workers.Any(w=>w.Role=="engineer"&&!w.Retired))rows.Add(Button("Engineer  ·  $40  →  electricity","Ingénieur  ·  40 $  →  électricité","engineer","power","$35/hour. Designs your electrical installations. Produce 500 staples, then commission electricity for $100.","35 $/heure. Conçoit les installations électriques. Produisez 500 agrafes, puis débloquez l'électricité pour 100 $."));else rows.Add(Button("Electricity  ·  $100","Électricité  ·  100 $","power","power",e.ResearchNeeds(false),e.ResearchNeeds(true)));}
   if(s.Tech>=2){rows.Add(Button(s.AutoRetail?"Automatic clip sales: on":"Automatic clip sales: off",s.AutoRetail?"Ventes auto : activées":"Ventes auto : désactivées","retail","cash"));rows.Add(new MenuEntry("Customers / sell stock","Clients / vendre le stock","customers"));rows.Add(new MenuEntry("Production","Production","visit:1"));rows.Add(new MenuEntry("What needs attention?","Que faut-il surveiller?","exceptions"));}
   return rows;
  }
 }
}
