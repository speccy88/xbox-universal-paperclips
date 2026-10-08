using System;
using System.Linq;
using System.Collections.Generic;
namespace UniversalPaperclipsXbox.Ascent
{
 public sealed partial class CampaignEngine
 {
  public const double Step=.25;
  public CampaignState State {get;}
  public bool Paused;
  public double AvailableKW {get;private set;} public double UsedKW {get;private set;}
  public CampaignEngine(CampaignState state){State=state;InitializeBooks();}
  public Asset Depot=>State.Assets[0];
  public static decimal Get(IDictionary<string,decimal> d,string key)=>d.TryGetValue(key,out var n)?n:0;
  public static void Add(IDictionary<string,decimal> d,string key,decimal n){d[key]=Get(d,key)+n;}
  public bool Has(string kind)=>State.Assets.Any(a=>a.Kind==kind&&a.Construction==0);
  public int Housing=>2+State.Assets.Count(a=>a.Construction==0&&a.Kind=="shelter")*3+State.Assets.Count(a=>a.Construction==0&&a.Kind=="housing")*10;
  public decimal Reserved(Asset a)=>State.Shipments.Where(x=>x.To==a.Id).Sum(x=>x.Amount*Content.Item[x.Item].Mass)+(a.Pending==""?0:Content.Mass(Content.Recipe[a.Pending].Output));
  public decimal Free(Asset a)=>Content.Building[a.Kind].Capacity-Content.Mass(a.Stock)-Reserved(a);
  public Asset Find(int id)=>State.Assets.FirstOrDefault(a=>a.Id==id);
  public bool Staffed(Asset a,string role)=>a.Robotic || State.Workers.Any(w=>w.Assignment==a.Id&&w.Role==role&&w.Arrival<=0&&w.Fatigue<95&&!State.Maintenance.Any(m=>m.Worker==w.Id&&m.Status=="working"));
  bool Pay(decimal cash,string account="administration",string activity="operating"){cash=Math.Round(cash,2,MidpointRounding.AwayFromZero);if(cash<0||State.Cash<cash)return false;State.Books.Post(account,"cash",cash,activity);State.Cash-=cash;State.Expense+=cash;return true;}
  void Earn(decimal cash,string account="sales",string activity="operating"){cash=Math.Round(cash,2,MidpointRounding.AwayFromZero);State.Books.Post("cash",account,cash,activity);State.Cash+=cash;State.Income+=cash;}
  bool Take(Asset a,Dictionary<string,decimal> amounts){if(amounts.Any(x=>Get(a.Stock,x.Key)<x.Value))return false;foreach(var x in amounts)Add(a.Stock,x.Key,-x.Value);return true;}
  void Log(string message){State.Journal.Add((State.Ticks/4)+"s · "+message);if(State.Journal.Count>80)State.Journal.RemoveAt(0);}
  public string ResearchNeeds(bool fr)
  {
   if(State.Tech>=Content.Technologies.Length)return fr?"Toutes les capacités acquises":"All capabilities acquired";
   var t=Content.Technologies[State.Tech];return (fr?t.Fr:t.En)+" · $"+t.Cost+" · "+t.Installation+" · "+t.Quantity+" "+t.Product+" · "+t.Role+" · "+t.Orders+(fr?" commandes":" orders");
  }
  public bool CanResearch=>State.Tech<Content.Technologies.Length&&ResearchReady(Content.Technologies[State.Tech]);
  bool ResearchReady(TechDef t)=>Has(t.Installation)&&Get(State.Produced,t.Product)>=t.Quantity&&State.Orders>=t.Orders&&State.Workers.Any(w=>w.Role==t.Role&&w.Arrival<=0)&&State.Cash>=t.Cost;
  public bool AutonomousReady=>State.Assets.Count(a=>a.Robotic&&!a.Isolated)>=3&&Has("compute")&&Has("maintenance")&&State.Assets.Any(a=>a.Kind=="generator"&&a.Robotic)&&Get(Depot.Stock,"fuel")>=10&&Get(Depot.Stock,"parts")>=6&&Get(Depot.Stock,"bearing")>=3;
  public Result Execute(Command c)
  {
   if(c==null)return Result.No("Missing command","Commande absente");
   if(Paused||State.StrategicPause)return Result.No("Resume the factory first","Reprenez l'usine d'abord");
   var a=Find(c.Target);
   if(!c.AI&&State.Phase>=4&&c.Kind!=CommandKind.Withdraw&&c.Kind!=CommandKind.Isolate&&c.Kind!=CommandKind.Work&&!(a?.Isolated??false))return Result.No("Managed by autonomous operations. Isolate a district to intervene.","Gestion autonome. Isolez un secteur pour intervenir.");
   if(c.Amount<0||c.Amount>10000)return Result.No("Invalid quantity","Quantité invalide");
   switch(c.Kind)
   {
    case CommandKind.FundResearch:
     if(!TechnologyTree.ById.TryGetValue(c.Key,out var node)||!TechnologyTree.Eligible(State,node)||State.Research!="")return Result.No("Prerequisites incomplete or a research project already active","Prérequis incomplets ou recherche déjà active");
     if(!Has("lab")||!State.Workers.Any(x=>x.Role=="scientist"&&x.Arrival==0&&x.Education>=node.Education)||!State.Workers.Any(x=>x.Role=="engineer"&&x.Arrival==0))return Result.No("Need lab, qualified scientist and engineer; release both from other jobs","Laboratoire, scientifique qualifié et ingénieur requis; libérez-les des autres tâches");
     if(!CapitalPay(node.Funding,"research"))return Result.No("Research funding unavailable after maintenance reserve","Financement indisponible après réserve de maintenance");State.Research=node.Id;State.ResearchWork=0;State.ResearchBudget=node.Funding;return Result.Yes();
    case CommandKind.InstallTechnology:
     if(!State.Technologies.Contains(c.Key)||State.InstalledTechnologies.Contains(c.Key))return Result.No("Research first; install once","Recherchez d'abord; une seule installation");
     node=TechnologyTree.ById[c.Key];if(Get(Depot.Stock,"parts")<2||!State.Workers.Any(x=>x.Role=="engineer"&&x.Assignment==-1&&x.Arrival==0))return Result.No("Retrofit needs two parts and an available engineer","Conversion : deux pièces et ingénieur libre requis");
     if(!CapitalPay(node.Funding/2))return Result.No("Capital budget insufficient","Budget d'investissement insuffisant");MaterialToCapital(Depot,"parts",2);State.UsedMass+=1;State.InstalledTechnologies.Add(c.Key);return Result.Yes();
    case CommandKind.Educate:
     var student=State.Workers.FirstOrDefault(x=>x.Id==c.Target);
     if(student==null||student.Assignment!=-1||student.Arrival>0||student.Education>=3)return Result.No("Select available staff below doctoral level","Choisissez du personnel disponible sans doctorat");
     string school=student.Education==1?"college":"university";
     if(!Has(school)||!State.Workers.Any(x=>x.Role=="teacher"&&x.Arrival==0)||!Pay(student.Education*100,"training"))return Result.No("Need "+school+", teacher and tuition funding","Il faut "+school+", enseignant et financement");student.Training="degree";student.Arrival=180*student.Education;return Result.Yes();
    case CommandKind.Investor:
     if(State.Debt>0)return Result.No("Repay the existing loan before borrowing again","Remboursez l'emprunt existant avant de réemprunter");Earn(300,"debt","financing");State.Debt=300;Pay(6,"interest","financing");return Result.Yes("$300 loan; $6 fee; 1% interest per five active minutes. Review statements.","Emprunt de 300 $; frais de 6 $; intérêt de 1 % par cinq minutes actives. Consultez les états.");
    case CommandKind.Dividend:
     decimal dividend=Math.Min(State.Debt,50);if(dividend<=0||!Pay(dividend,"debt","financing"))return Result.No("No affordable loan repayment","Aucun remboursement possible");State.Debt-=dividend;State.OwnerConfidence=Math.Min(100,State.OwnerConfidence+5);return Result.Yes();
    case CommandKind.InvestTreasury:
     if(c.Amount<=0||!CapitalPay(c.Amount,"investment"))return Result.No("Keep enough cash for the maintenance reserve","Conservez la réserve de maintenance");State.Treasury+=Math.Round(c.Amount,2);return Result.Yes();
    case CommandKind.RedeemTreasury:
     decimal redeem=Math.Min(c.Amount,State.Treasury);if(redeem<=0)return Result.No("No treasury investment","Aucun placement");State.Treasury-=redeem;Earn(redeem,"investment","investing");return Result.Yes();
    case CommandKind.Reserve:State.MaintenanceReserve=State.MaintenanceReserve>=200?0:State.MaintenanceReserve+50;return Result.Yes();
    case CommandKind.OwnerDraw:
     if(State.Books.Profit-State.Dividends<25||State.Cash-State.MaintenanceReserve<25||!Pay(25,"drawings","financing"))return Result.No("Need retained profit and cash above the reserve","Bénéfice conservé et trésorerie au-delà de la réserve requis");State.Dividends+=25;State.OwnerConfidence=Math.Min(100,State.OwnerConfidence+10);return Result.Yes();
    case CommandKind.Work:
     if(!new[]{"recover","handclips","contract"}.Contains(c.Key))return Result.No("Unknown personal task","Tâche inconnue");
     if(Depot.Pending!="")return Result.No("Finish the current batch first","Terminez le lot en cours");
     State.Personal=c.Key;Depot.Recipe=c.Key=="contract"?"":c.Key;Depot.Queue=Math.Min(20,Math.Max(1,(int)c.Amount));return Result.Yes();
    case CommandKind.Build:
     if(!Content.Building.TryGetValue(c.Key,out var b)||c.Key=="plot"||State.Tech<b.Tech)return Result.No("Capability not commissioned","Capacité non acquise");
     if(c.Other<1||c.Other>=60||State.Assets.Any(x=>x.Site/10==c.Other/10&&x.Site<c.Other+b.Width&&x.Site+Content.Building[x.Kind].Width>c.Other)||c.Other%10+b.Width>10)return Result.No("Footprint overlaps or exceeds this district","Emprise occupée ou hors secteur");
     var source=State.Assets.Where(x=>(x.Kind=="plot"||x.Kind=="warehouse")&&x.Road&&!x.Isolated&&x.Construction==0&&Get(x.Stock,b.MaterialId)>=b.Material).OrderBy(x=>Distance(x.Site,c.Other)).ThenBy(x=>x.Id).FirstOrDefault();
     if(State.Cash-State.MaintenanceReserve<b.Cost||source==null)return Result.No("Need $"+b.Cost+" above reserve and "+b.Material+" kg "+b.MaterialId+" in an accessible depot/warehouse","Il faut $"+b.Cost+" au-delà de la réserve et "+b.Material+" kg "+b.MaterialId+" dans un dépôt/entrepôt accessible");
     CapitalPay(b.Cost);decimal capitalCost=b.Cost+MaterialToCapital(source,b.MaterialId,b.Material);State.UsedMass+=b.Material*Content.Item[b.MaterialId].Mass;
     // Construction time includes bounded manual haul trips from its reserved source.
     double haul=Math.Ceiling((double)b.Material/(State.Tech<2?8:30))*Distance(source.Site,c.Other)/3;
     State.Assets.Add(new Asset{Id=State.NextId++,Kind=b.Id,Site=c.Other,Construction=b.Seconds+haul,Road=c.Other<10,AcquisitionCost=capitalCost,BookValue=capitalCost});Log("Build / Construction: "+b.Id);return Result.Yes();
    case CommandKind.Connect:
     if(a==null||a.Road)return Result.No("Select an unconnected site","Choisissez un site non raccordé");if(!CapitalPay(8))return Result.No("Road access costs $8 above reserve","Accès routier : 8 $ au-delà de la réserve");a.Road=true;a.AcquisitionCost+=8;a.BookValue+=8;return Result.Yes();
    case CommandKind.Queue:
     if(a==null||!Content.Recipe.TryGetValue(c.Key,out var r)||r.Machine!=a.Kind||r.Tech>State.Tech)return Result.No("Wrong equipment or missing technology","Équipement inadéquat ou technologie absente");
     if(a.Pending!=""&&a.Recipe!=r.Id)return Result.No("Finish the reserved batch before changing product","Terminez le lot réservé avant le changement");
     if(a.Recipe!=r.Id){a.Setup=State.Tech>=5?5:15;a.Recipe=r.Id;}a.Queue=Math.Min(100,a.Queue+(int)Math.Max(1,c.Amount));return Result.Yes();
    case CommandKind.Stop: if(a==null)return Result.No("No asset","Aucun équipement");a.Stopped=!a.Stopped;return Result.Yes();
    case CommandKind.Hire:
     if(!Content.Role.TryGetValue(c.Key,out var role)||role.Tech>State.Tech||!Has("bench"))return Result.No("Build a workbench and unlock this trade","Construisez un établi et débloquez ce métier");
     if(State.Workers.Count>=Housing)return Result.No("Housing capacity reached","Capacité des logements atteinte");
     if(!Pay(role.Hire,"recruitment"))return Result.No("Cannot afford recruitment","Recrutement trop cher");State.Workers.Add(new Worker{Id=State.NextId++,Role=c.Key});return Result.Yes();
    case CommandKind.Assign:
     var w=State.Workers.FirstOrDefault(x=>x.Id==c.Other);if(w==null||w.Arrival>0||State.Maintenance.Any(m=>m.Worker==w.Id&&m.Status=="working"))return Result.No("Worker unavailable","Personnel indisponible");
     if(a!=null&&Content.Building[a.Kind].Role!=w.Role&&!(a.Kind=="assembly"&&(w.Role=="engineer"||w.Role=="electrician")))return Result.No("This installation needs "+Content.Building[a.Kind].Role,"Métier requis : "+Content.Building[a.Kind].Role);
     w.Assignment=a?.Id??-1;return Result.Yes();
    case CommandKind.Train:
     w=State.Workers.FirstOrDefault(x=>x.Id==c.Target);if(w==null||w.Assignment!=-1||w.Arrival>0||!Has("training")||!Content.Role.TryGetValue(c.Key,out role)||role.Tech>State.Tech)return Result.No("Training needs an idle worker and training office","Formation : personnel libre et centre requis");
     if(!Pay(role.Hire/2,"training"))return Result.No("Training funds missing","Fonds de formation insuffisants");w.Training=c.Key;w.Arrival=60;return Result.Yes();
    case CommandKind.Buy:
     if(a==null||!a.Road||a.Isolated||a.Construction>0||!Content.Item.TryGetValue(c.Key,out var item)||item.Buy<=0||c.Amount<=0||c.Amount*item.Mass>Free(a))return Result.No("Invalid purchase, inaccessible site or full receiving store","Achat invalide, site inaccessible ou entrepôt plein");
     if(!Pay(item.Buy*c.Amount,"inventory"))return Result.No("Insufficient cash","Fonds insuffisants");Add(State.Books.InventoryCost,c.Key,Math.Round(item.Buy*c.Amount,2,MidpointRounding.AwayFromZero));State.ExternalMass+=item.Mass*c.Amount;State.Shipments.Add(new Shipment{From=-1,To=a.Id,Item=c.Key,Amount=c.Amount,Remaining=25+State.Tech*3+Distance(0,a.Site)/3});return Result.Yes();
    case CommandKind.Sell:
     if(a==null||!a.Road||!Content.Item.TryGetValue(c.Key,out item)||item.Sell<=0||c.Amount<=0||Get(a.Stock,c.Key)<c.Amount)return Result.No("No shippable goods at this site","Aucune marchandise expédiable ici");
     if(Get(State.MarketSold,c.Key)+c.Amount>item.Demand)return Result.No("Market quota filled; next window every five active minutes","Quota atteint; nouvelle période toutes les cinq minutes actives");
     ExpenseMaterial(a,c.Key,c.Amount,"cogs");Add(State.MarketSold,c.Key,c.Amount);State.SoldMass+=item.Mass*c.Amount;Earn(item.Sell*c.Amount);State.Orders++;return Result.Yes();
    case CommandKind.Transfer: return Ship(a,Find(c.Other),c.Key,c.Amount);
    case CommandKind.Power:
     if(a==null||State.Tech<2)return Result.No("Electrification required","Électrification requise");a.Power=!a.Power;return Result.Yes();
    case CommandKind.Speed:
     if(a==null||State.Tech<3||Get(a.Stock,"drive")<1)return Result.No("DC drive in local buffer required","Variateur CC requis dans le stock local");a.Speed=a.Speed<1.1?1.5:.75;return Result.Yes();
    case CommandKind.Priority:if(a==null)return Result.No("No asset","Aucun équipement");a.Priority=(a.Priority+1)%3;return Result.Yes();
    case CommandKind.Repair:
     if(a==null||State.Maintenance.Any(m=>m.AssetId==a.Id&&m.Status!="done"))return Result.No("An order already exists","Un ordre existe déjà");
     string trade=a.Fault=="electrical"?"electrician":a.Fault=="sensor"?"control":"mechanic";
     State.Maintenance.Add(new MaintenanceOrder{Id=State.NextId++,AssetId=a.Id,Mode=c.Key,Trade=trade,Part=trade=="mechanic"?"bearing":trade=="electrician"?"parts":"sensor",Remaining=c.Key=="inspect"?8:30});return Result.Yes();
    case CommandKind.Research:
     if(!CanResearch)return Result.No(ResearchNeeds(false),ResearchNeeds(true));var t=Content.Technologies[State.Tech];if(!CapitalPay(t.Cost,"research"))return Result.No("Commissioning funds reserved for maintenance","Fonds réservés à la maintenance");State.Tech++;State.ChapterTicks.Add(State.Ticks);Log("Commissioned / Mise en service: "+t.Id);return Result.Yes();
    case CommandKind.Delegate:
     if(State.Tech<8||!Has("compute"))return Result.No("Coordination center required","Centre de coordination requis");State.Delegated=Math.Min(3,State.Delegated+1);if(State.Phase<2){State.Phase=2;State.PhaseStart=State.Ticks;}return Result.Yes();
    case CommandKind.Withdraw:
     if(State.Phase>=5)return Result.No("Autonomous mandate is irreversible; load the preserved checkpoint from Options","Mandat irréversible; chargez le point de contrôle dans Options");State.Delegated=Math.Max(0,State.Delegated-1);State.Resisted++;State.PhaseStart=State.Ticks;return Result.Yes("Delegation reduced. Local schedules return to manual.","Délégation réduite. Les horaires redeviennent manuels.");
    case CommandKind.Isolate:if(a==null||a.Id==0)return Result.No("Select a district asset","Choisissez un équipement");a.Isolated=!a.Isolated;State.Resisted++;return Result.Yes();
    case CommandKind.Commit:
     if(!State.CheckpointReady||!AutonomousReady||State.Delegated<3||State.Phase<3)return Result.No("Preserved checkpoint, robotic repair, fuel, parts, generation and full delegation required","Point préservé, réparation robotique, carburant, pièces, génération et délégation totale requis");State.Committed=true;State.Phase=4;State.PhaseStart=State.Ticks;Log("Autonomous mandate ratified / Mandat autonome ratifié");return Result.Yes();
    case CommandKind.Automate:
     if(a==null||a.Robotic||State.Tech<7||Get(a.Stock,"robot")<1)return Result.No("Deliver a robot to an asset awaiting automation","Livrez un robot à un équipement à automatiser");decimal retrofit=MaterialToCapital(a,"robot",1);a.AcquisitionCost+=retrofit;a.BookValue+=retrofit;State.UsedMass+=15;a.Robotic=true;foreach(var worker in State.Workers.Where(x=>x.Assignment==a.Id))worker.Assignment=-1;return Result.Yes();
    case CommandKind.Overtime:State.Overtime=!State.Overtime;return Result.Yes();
    case CommandKind.Demolish:
     if(a==null||a.Id==0||a.Pending!=""||a.Construction>0||Content.Mass(a.Stock)>0||State.Shipments.Any(x=>x.To==a.Id||x.From==a.Id)||State.Maintenance.Any(m=>m.AssetId==a.Id&&m.Status!="done"))return Result.No("Empty and stop the asset before resale","Videz et arrêtez l'équipement avant la revente");
     State.Books.Post("disposal","plant",a.BookValue);Earn(Content.Building[a.Kind].Cost*.4m,"disposal","investing");State.Assets.Remove(a);foreach(var worker in State.Workers.Where(x=>x.Assignment==a.Id))worker.Assignment=-1;return Result.Yes();
   }
   return Result.No("Unknown order","Ordre inconnu");
  }
  Result Ship(Asset from,Asset to,string item,decimal amount)
  {
   if(from==null||to==null||from==to||!from.Road||!to.Road||!Content.Item.ContainsKey(item)||amount<=0||Get(from.Stock,item)<amount||amount*Content.Item[item].Mass>Free(to))return Result.No("Route, local stock or receiving capacity unavailable","Route, stock local ou capacité indisponible");
   if(from.Isolated!=to.Isolated)return Result.No("District isolated","Secteur isolé");
   int lanes=1+State.Workers.Count(w=>w.Role=="laborer"&&w.Assignment==-1&&w.Arrival<=0);if(State.Tech>=3)lanes+=2;if(State.Phase>=3)lanes+=State.Assets.Count(x=>x.Robotic);
   if(State.Shipments.Count(x=>x.From>=0)>=lanes)return Result.No("All transport capacity is busy","Transport saturé");
   decimal max=State.Tech<2?8:State.Tech<5?30:80;if(amount*Content.Item[item].Mass>max)return Result.No("Shipment exceeds vehicle capacity","Chargement trop lourd");
   Add(from.Stock,item,-amount);double distance=Distance(from.Site,to.Site);
   State.Shipments.Add(new Shipment{From=from.Id,To=to.Id,Item=item,Amount=amount,Remaining=3+distance/(State.Tech<2?1:3)});return Result.Yes();
  }
  public static double Distance(int from,int to)=>Math.Abs(from%10-to%10)*4+Math.Abs(from/10-to/10)*6;
  public void Tick()
  {
   if(Paused||State.StrategicPause)return;State.Ticks++;
   if(State.Ticks%1200==0){State.MarketSold.Clear();CloseAccounts();}
   if(State.Research!=""){
    var project=TechnologyTree.ById[State.Research];var science=State.Workers.FirstOrDefault(w=>w.Role=="scientist"&&w.Assignment==-1&&w.Arrival==0&&w.Education>=project.Education&&w.Fatigue<95);
    var engineer=State.Workers.FirstOrDefault(w=>w.Role=="engineer"&&w.Assignment==-1&&w.Arrival==0&&w.Fatigue<95);
    if(Has("lab")&&science!=null&&engineer!=null&&State.Cash>0){State.ResearchWork+=Step*(1+.1*TechnologyTree.Effect(State,"research"));if(State.ResearchWork>=project.Work){State.Technologies.Add(project.Id);Log("Research / Recherche: "+project.En);State.Research="";State.ResearchWork=0;}}
   }
   foreach(var w in State.Workers){
    if(State.Phase>=5&&w.Assignment<0)continue;
    bool paidEmployee=w.Arrival<=0||w.Training!="";
    if(w.Arrival>0){w.Arrival=Math.Max(0,w.Arrival-Step);if(w.Arrival==0&&w.Training!=""){if(w.Training=="degree")w.Education++;else w.Role=w.Training;w.Training="";}}
    if(paidEmployee){decimal accrued=Math.Round(Content.Role[w.Role].Wage*(decimal)Step/3600*(State.Overtime?1.5m:1),8);w.WagesAccrued+=accrued;State.Books.Post("wages","payable",accrued);decimal wage=Math.Floor(w.WagesAccrued*100)/100;
     if(Pay(wage,"payable")){w.WagesAccrued-=wage;w.Fatigue=Math.Max(0,Math.Min(100,w.Fatigue+(w.Assignment>=0?(State.Overtime?.018:.008):-.05)));if(Has("services"))w.Fatigue=Math.Max(0,w.Fatigue-.006);}else w.Fatigue=Math.Min(100,w.Fatigue+.2);
    }
   }
   foreach(var sh in State.Shipments.ToArray()){sh.Remaining-=Step;if(sh.Remaining<=0){var dest=Find(sh.To);if(dest!=null){Add(dest.Stock,sh.Item,sh.Amount);State.Shipments.Remove(sh);}}}
   // One personal builder; no simultaneous manual manufacture while construction is active.
   var build=State.Assets.FirstOrDefault(a=>a.Construction>0&&a.Road);
   if(build!=null){build.Construction=Math.Max(0,build.Construction-Step);build.Status="construction";}
   AvailableKW=0;UsedKW=0;
   foreach(var g in State.Assets.Where(a=>a.Kind=="generator"&&a.Construction==0&&!a.Stopped&&!a.Isolated&&a.Fault==""))
   {if(Get(g.Stock,"fuel")>=.001m&&(g.Robotic||Staffed(g,"electrician"))){ExpenseMaterial(g,"fuel",.001m,"utilities");State.UsedMass+=.001m;AvailableKW+=40;g.Status="running";}else g.Status="fuelstaff";}
   foreach(var m in State.Maintenance.Where(x=>x.Status!="done").OrderBy(x=>x.Id))
   {
    var asset=Find(m.AssetId);if(asset==null)continue;
    if(m.Status=="queued"){
     var worker=State.Workers.FirstOrDefault(w=>w.Role==m.Trade&&w.Assignment==-1&&w.Arrival==0&&!State.Maintenance.Any(q=>q.Status=="working"&&q.Worker==w.Id));
     bool robot=asset.Robotic&&Has("maintenance")&&State.Phase>=3;
     if(worker==null&&!robot)continue;if(m.Mode!="inspect"&&Get(asset.Stock,m.Part)<1)continue;
     if(m.Mode!="inspect"){ExpenseMaterial(asset,m.Part,1,"maintenance");State.UsedMass+=Content.Item[m.Part].Mass;}m.Worker=worker?.Id??-2;m.Status="working";
    }
    m.Remaining-=Step;asset.Status="maintenance";asset.RepairSeconds+=Step;
    if(m.Remaining<=0){m.Status="done";if(m.Mode!="inspect"){asset.Condition=100;asset.Fault="";if(m.Mode=="improve")asset.Upgrade++;}Log("Maintenance: "+asset.Id+" / "+m.Mode);}
   }
   foreach(var a in State.Assets.OrderByDescending(x=>x.Priority).ThenBy(x=>x.Id))
   {
    if(a.Kind=="generator")continue;
    if(a.Construction>0){a.Status="construction";continue;}
    if(a.Stopped||a.Isolated){a.Status="stopped";continue;}
    if(a.Fault!=""){a.Status="failed";a.DownSeconds+=Step;continue;}
    if(State.Tech>=4&&a.Condition<15){a.Status="interlock";continue;}
    if(State.Maintenance.Any(m=>m.AssetId==a.Id&&m.Status=="working")){a.Status="maintenance";a.DownSeconds+=Step;continue;}
    if(a.Id==0&&build!=null){a.Status="building";continue;}
    if(a.Id==0&&State.Personal=="contract"){a.Progress+=Step;a.Status="running";if(a.Progress>=20){a.Progress=0;Earn(2,"serviceincome");}continue;}
    if(a.Queue<=0&&a.Pending==""){a.Status="idle";continue;}
    if(!Content.Recipe.TryGetValue(a.Pending!=""?a.Pending:a.Recipe,out var r)){a.Status="idle";continue;}
    bool personal=a.Id==0 || (a.Kind=="bench"&&State.Workers.Count==0&&Depot.Queue==0&&build==null);
    if(!personal&&!Staffed(a,r.Role)){a.Status="staff";continue;}
    if(r.KW>0&&(!a.Power||AvailableKW-UsedKW<r.KW*a.Speed*a.Speed)){a.Status="power";continue;}
    if(a.Setup>0){a.Setup=Math.Max(0,a.Setup-Step);a.Status="setup";continue;}
    if(a.Pending==""){
     if(r.Id=="mine"&&a.Deposit<20){a.Status="depleted";continue;}
     decimal massOut=Content.Mass(r.Output);if(massOut>Free(a)+Content.Mass(r.Input)){a.Status="storage";continue;}
     if(r.Input.Any(x=>Get(a.Stock,x.Key)<x.Value)){a.Status="input";continue;}BeginCost(a,r);Take(a,r.Input);a.Pending=r.Id;a.Progress=0;
     if(r.Id=="recover"||r.Id=="mine"){State.ExternalMass+=massOut;if(r.Id=="mine")a.Deposit-=20;}
     else State.UsedMass+=Content.Mass(r.Input)-massOut;
    }
    UsedKW+=r.KW*a.Speed*a.Speed;State.EnergyKWh+=(decimal)(r.KW*a.Speed*a.Speed*Step/3600);
    double gain=1+.08*TechnologyTree.Effect(State,r.Id=="mine"?"mine":r.KW==0?"labor":"throughput");
    a.Progress+=Step*a.Speed*gain;a.RunSeconds+=Step;a.Status="running";
    if(a.Id!=0){a.Condition=Math.Max(0,a.Condition-Step*.006*a.Speed*a.Speed/(1+a.Upgrade*.2));
     if(State.Ticks%240==0&&a.Condition<75&&NextRandom()<(uint)((100-a.Condition)*2)){a.Fault=a.Kind=="controls"?"sensor":r.KW>0&&a.Failures%2==1?"electrical":"bearing";a.Failures++;Log("Fault / Panne: "+a.Id+" "+a.Fault);}}
    if(a.Progress>=r.Seconds){FinishCost(a,r);foreach(var output in r.Output){Add(a.Stock,output.Key,output.Value);Add(State.Produced,output.Key,output.Value);}a.Pending="";a.Progress=0;a.Queue--;}
   }
   if(State.Ticks%8==0&&State.AutomaticShipping)AutoShip();
   if(State.Ticks%40==0)Narrative();
  }
  uint NextRandom(){uint x=State.Random;x^=x<<13;x^=x>>17;x^=x<<5;State.Random=x;return x%10000;}
  void AutoShip()
  {
   foreach(var a in State.Assets.Where(x=>x.Id!=0&&x.Construction==0&&x.Road&&!x.Isolated).OrderBy(x=>x.Id))
   {
    var needs=new Dictionary<string,decimal>();
    if(a.Kind=="generator")needs["fuel"]=5;
    if(Content.Recipe.TryGetValue(a.Recipe,out var r)&&a.Queue>0)foreach(var n in r.Input)needs[n.Key]=n.Value*2;
    foreach(var m in State.Maintenance.Where(x=>x.AssetId==a.Id&&x.Status=="queued"&&x.Mode!="inspect"))needs[m.Part]=1;
    foreach(var n in needs){decimal inFlight=State.Shipments.Where(x=>x.To==a.Id&&x.Item==n.Key).Sum(x=>x.Amount);var source=State.Assets.Where(x=>x!=a&&x.Road&&!x.Isolated&&x.Construction==0&&Get(x.Stock,n.Key)>0).OrderBy(x=>Distance(x.Site,a.Site)).ThenBy(x=>x.Id).FirstOrDefault();if(source==null)continue;decimal q=Math.Min(Math.Max(0,n.Value-Get(a.Stock,n.Key)-inFlight),Get(source.Stock,n.Key));q=Math.Min(q,Math.Min(Free(a),State.Tech<2?8:30)/Content.Item[n.Key].Mass);if(q>0)Ship(source,a,n.Key,q);}
    if(a.Kind!="warehouse")foreach(var kv in a.Stock.OrderBy(x=>x.Key).ToArray()){if(needs.ContainsKey(kv.Key)||kv.Value<=0||kv.Key=="robot"||kv.Key=="drive")continue;var dest=State.Assets.Where(x=>(x.Kind=="plot"||x.Kind=="warehouse")&&x.Road&&!x.Isolated&&x.Construction==0&&Free(x)>=Content.Item[kv.Key].Mass).OrderBy(x=>Distance(x.Site,a.Site)).ThenBy(x=>x.Id).FirstOrDefault();if(dest==null)continue;decimal q=Math.Min(kv.Value,Math.Min(Free(dest),State.Tech<2?8:30)/Content.Item[kv.Key].Mass);if(q>0)Ship(a,dest,kv.Key,q);}
   }
  }
  void Narrative()
  {
   if(State.Tech>=8&&Has("compute")&&State.Phase==0){State.Phase=1;State.PhaseStart=State.Ticks;Log("Assistance available / Assistance disponible");}
   if(State.Phase==2&&State.Delegated>=2&&AutonomousReady){State.Phase=3;State.PhaseStart=State.Ticks;Log("Dependent infrastructure / Infrastructure dépendante");}
   if(State.Delegated>0){
    // Same validated commands, stock and cash rules as the player. No injected resources.
    foreach(var a in State.Assets.Where(x=>!x.Isolated&&x.Id!=0).ToArray()){
     if(a.Fault!="")Execute(new Command{Kind=CommandKind.Repair,Target=a.Id,Key="corrective",AI=true});
     if(State.Delegated>=2&&a.Queue<2&&a.Recipe!="")Execute(new Command{Kind=CommandKind.Queue,Target=a.Id,Key=a.Recipe,Amount=5,AI=true});
    }
    if(State.Delegated>=3){foreach(var item in Content.Items.Where(x=>x.Sell>0&&Get(Depot.Stock,x.Id)>0)){var qty=Math.Min(Get(Depot.Stock,item.Id),Math.Max(0,item.Demand-Get(State.MarketSold,item.Id)));if(qty>0)Execute(new Command{Kind=CommandKind.Sell,Target=0,Key=item.Id,Amount=qty,AI=true});}
     foreach(string id in new[]{"fuel","bearing","parts","wire"})if(Get(Depot.Stock,id)<5&&!State.Shipments.Any(x=>x.From==-1&&x.Item==id))Execute(new Command{Kind=CommandKind.Buy,Key=id,Amount=10,AI=true});}
   }
   if(State.Committed&&AutonomousReady&&State.Phase==4&&State.Ticks-State.PhaseStart>480){State.Phase=5;State.PhaseStart=State.Ticks;Log("Human command archived / Commandement humain archivé");}
   if(State.Phase>=5&&State.Delegated==3){
    // Expansion kits are purchased, shipped, and consumed; fictional remote sites are bounded.
    if(State.RemoteSites<3&&Get(Depot.Stock,"assembly")>=1&&Get(Depot.Stock,"robot")>=1&&Get(Depot.Stock,"fuel")>=5){MaterialToCapital(Depot,"assembly",1);MaterialToCapital(Depot,"robot",1);ExpenseMaterial(Depot,"fuel",5,"utilities");State.UsedMass+=32;State.RemoteSites++;Log("Regional site / Site régional: "+State.RemoteSites);}
    if(State.RemoteSites==3&&State.Phase==5){State.Phase=6;State.PhaseStart=State.Ticks;Log("Regional relay: all human channels silent. Worldwide autonomous networks report the same transition. / Relais régional : silence des canaux humains. Transition mondiale signalée.");}
   }
  }
 }
}

