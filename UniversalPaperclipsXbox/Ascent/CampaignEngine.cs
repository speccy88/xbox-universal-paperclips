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
  public CampaignEngine(CampaignState state){State=state;if(State.CustomerOrders==null)State.CustomerOrders=new List<CustomerOrder>();if(State.AcceptedOffers==null)State.AcceptedOffers=new List<string>();foreach(var sh in State.Shipments)if(sh.Quality==0)sh.Quality=90;foreach(var asset in State.Assets)if(asset.PendingQuality==0)asset.PendingQuality=90;InitializeBooks();}
  public Asset Depot=>State.Assets[0];
  public static decimal Get(IDictionary<string,decimal> d,string key)=>d.TryGetValue(key,out var n)?n:0;
  public static void Add(IDictionary<string,decimal> d,string key,decimal n){d[key]=Get(d,key)+n;}
  public bool Has(string kind)=>State.Assets.Any(a=>a.Kind==kind&&a.Construction==0);
  public int Housing=>2+State.Assets.Count(a=>a.Construction==0&&a.Kind=="shelter")*3+State.Assets.Count(a=>a.Construction==0&&a.Kind=="housing")*10;
  public decimal Reserved(Asset a)=>State.Shipments.Where(x=>x.To==a.Id).Sum(x=>x.Amount*Content.Item[x.Item].Mass)+(a.Pending==""?0:Content.Mass(a.PendingOutputs??Content.Recipe[a.Pending].Output));
  public decimal Free(Asset a)=>Content.Building[a.Kind].Capacity-Content.Mass(a.Stock)-Reserved(a);
  public Asset Find(int id)=>State.Assets.FirstOrDefault(a=>a.Id==id);
  public bool Staffed(Asset a,string role)=>RobotOperating(a) || AssignedOperator(a,role)!=null;
  bool Pay(decimal cash,string account="administration",string activity="operating"){cash=Math.Round(cash,2,MidpointRounding.AwayFromZero);if(cash<0||State.Cash<cash)return false;State.Books.Post(account,"cash",cash,activity);State.Cash-=cash;State.Expense+=cash;RecordCash(0,cash,activity);return true;}
  void Earn(decimal cash,string account="sales",string activity="operating"){cash=Math.Round(cash,2,MidpointRounding.AwayFromZero);State.Books.Post("cash",account,cash,activity);State.Cash+=cash;State.Income+=cash;RecordCash(cash,0,activity);if(account=="sales"&&State.Orders==0)RecordMilestone("sale","Your first sale. This work has a customer.","Votre première vente. Ce travail a trouvé un client.");}
  bool Take(Asset a,Dictionary<string,decimal> amounts){if(amounts.Any(x=>Get(a.Stock,x.Key)<x.Value))return false;foreach(var x in amounts)RemoveStock(a,x.Key,x.Value);return true;}
  void Log(string message){State.Journal.Add((State.Ticks/4)+"s · "+message);if(State.Journal.Count>80)State.Journal.RemoveAt(0);}
  public string ResearchNeeds(bool fr)
  {
   if(State.Tech==2)return (fr?"Faites fonctionner la tréfilerie : ":"Run the powered drawing line: ")+WireCommissioning+" / 3 "+(fr?"lots terminés. Achetez du fil machine; génératrice alimentée et personnel requis. Puis 250 $ pour les variateurs.":"batches complete. Buy wire rod; supply a staffed generator and operator. Then $250 for drives.");
   if(State.Tech>=Content.Technologies.Length)return fr?"Toutes les capacités acquises":"All capabilities acquired";
   var t=Content.Technologies[State.Tech];var b=Content.Building[t.Installation];var product=Content.Item[t.Product];var role=Content.Role[t.Role];return (fr?t.Fr:t.En)+" · $"+t.Cost+" · "+(fr?b.Fr:b.En)+" · "+t.Quantity+" "+product.Unit+" "+(fr?product.Fr:product.En)+" · "+(fr?role.Fr:role.En)+" · "+t.Orders+(fr?" commandes":" orders");
  }
  public bool CanResearch=>State.Tech<Content.Technologies.Length&&ResearchReady(Content.Technologies[State.Tech]);
  public int WireCommissioning=>State.CommissioningBatches.TryGetValue("wire",out var n)?n:0;
  bool ResearchReady(TechDef t)=>(t.Id!="drive"||WireCommissioning>=3)&&State.Assets.Any(a=>a.Kind==t.Installation&&a.Construction==0&&a.RunSeconds>0)&&Get(State.Produced,t.Product)>=t.Quantity&&State.Orders>=t.Orders&&State.Workers.Any(w=>w.Role==t.Role&&w.Arrival<=0)&&State.Cash>=t.Cost;

  public Result Execute(Command c)
  {
   decimal cash=State.Cash;var result=ExecuteCore(c);
   if(result.Ok&&c.AI){if(c.Kind==CommandKind.Buy||c.Kind==CommandKind.Sell||c.Kind==CommandKind.Transfer||c.Kind==CommandKind.Repair||c.Kind==CommandKind.Automate)State.DelegatedTransactions++;State.Decisions.Add(new DecisionRecord{Tick=State.Ticks,Asset=c.Target,Action=c.Kind.ToString(),Key=c.Key??"",CashChange=State.Cash-cash});if(State.Decisions.Count>48)State.Decisions.RemoveAt(0);}
   return result;
  }
  Result ExecuteCore(Command c)
  {
   if(c==null)return Result.No("Missing command","Commande absente");
   if(Paused||State.StrategicPause)return Result.No("Resume the factory first","Reprenez l'usine d'abord");
   var a=Find(c.Target);
   if(c.AI&&!AIAllowed(c,a))return Result.No("This domain has not been delegated or the site is isolated","Ce domaine n’est pas délégué ou le site est isolé");
   if(State.Phase>=6&&!c.AI)return Result.No("Observer mode: autonomous operations hold authority. Options, statistics and the checkpoint remain available.","Mode observateur : autorité autonome. Options, statistiques et point de contrôle restent accessibles.");
   if(!c.AI&&State.Phase>=4&&c.Kind!=CommandKind.Withdraw&&c.Kind!=CommandKind.Isolate&&c.Kind!=CommandKind.Work&&!(a?.Isolated??false))return Result.No("Managed by autonomous operations. Isolate a district to intervene.","Gestion autonome. Isolez un secteur pour intervenir.");
   if(c.Amount<0||c.Amount>10000)return Result.No("Invalid quantity","Quantité invalide");
   if((c.Kind==CommandKind.InvestTreasury||c.Kind==CommandKind.RedeemTreasury)&&c.Amount!=Math.Round(c.Amount,2))return Result.No("Money must use whole cents","Montant en cents entiers requis");
   if((c.Kind==CommandKind.Buy||c.Kind==CommandKind.Sell||c.Kind==CommandKind.Transfer)&&Content.Item.TryGetValue(c.Key,out var unit)&&unit.Unit=="pc"&&c.Amount!=Math.Floor(c.Amount))return Result.No("Pieces must be whole units","Les pièces doivent être entières");
   var commercial=CommerceCommand(c,a);if(commercial!=null)return commercial;
   var rulesResult=RulesCommand(c);if(rulesResult!=null)return rulesResult;
   var planResult=PlanCommand(c,a);if(planResult!=null)return planResult;
   switch(c.Kind)
   {
    case CommandKind.Tactile:return DirectCommand(c);
    case CommandKind.FundResearch:
     if(!TechnologyTree.ById.TryGetValue(c.Key,out var node)||!TechnologyTree.Eligible(State,node)||State.Research!="")return Result.No("Prerequisites incomplete or a research project already active","Prérequis incomplets ou recherche déjà active");
     if(!Has("lab")||!State.Workers.Any(x=>x.Role=="scientist"&&x.Arrival==0&&x.Education>=node.Education)||!State.Workers.Any(x=>x.Role=="engineer"&&x.Arrival==0))return Result.No("Need lab, qualified scientist and engineer; release both from other jobs","Laboratoire, scientifique qualifié et ingénieur requis; libérez-les des autres tâches");
     if(!CapitalPay(node.Funding,"research"))return Result.No("Research funding unavailable after maintenance reserve","Financement indisponible après réserve de maintenance");State.Research=node.Id;State.ResearchWork=0;State.ResearchBudget=node.Funding;return Result.Yes();
    case CommandKind.InstallTechnology:
     if(!TechnologyOperations.Implemented(c.Key))return Result.No("This catalog branch has no commissioning implementation in this milestone","Cette branche ne dispose pas encore d’une installation opérationnelle dans ce jalon");
     if(!State.Technologies.Contains(c.Key)||State.InstalledTechnologies.Contains(c.Key))return Result.No("Research first; install once","Recherchez d'abord; une seule installation");
     node=TechnologyTree.ById[c.Key];if(Get(Depot.Stock,"parts")<2||!State.Workers.Any(x=>x.Role=="engineer"&&x.Assignment==-1&&x.Arrival==0))return Result.No("Retrofit needs two parts and an available engineer","Conversion : deux pièces et ingénieur libre requis");
     if(!CapitalPay(node.Funding/2))return Result.No("Capital budget insufficient","Budget d'investissement insuffisant");MaterialToCapital(Depot,"parts",2);State.UsedMass+=1;State.InstalledTechnologies.Add(c.Key);return Result.Yes();
    case CommandKind.Educate:
     var student=State.Workers.FirstOrDefault(x=>x.Id==c.Target);
     if(student==null||student.Assignment!=-1||student.Arrival>0||student.Commute>0||student.Education>=3)return Result.No("Select available staff below doctoral level","Choisissez du personnel disponible sans doctorat");
     string school=student.Education==1?"college":"university";
     if(!Has(school)||!State.Workers.Any(x=>x.Role=="teacher"&&x.Arrival==0)||!Pay(student.Education*100,"training"))return Result.No("Need "+school+", teacher and tuition funding","Il faut "+school+", enseignant et financement");student.Training="degree";student.Arrival=180*student.Education*(Installed("hr")?.85:1)*Math.Pow(.9,State.InstalledTechnologies.Count(id=>TechnologyTree.ById[id].Effect=="education"));return Result.Yes();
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
     return PlanPersonal(c);
    case CommandKind.Build:
     if(!Content.Building.TryGetValue(c.Key,out var b)||c.Key=="plot"||State.Tech<b.Tech)return Result.No("Capability not commissioned","Capacité non acquise");
     if(EnergyCatalog.Requirement(b.Id)!=""&&!Installed(EnergyCatalog.Requirement(b.Id)))return Result.No("Commission the required energy technology first","Mettez d’abord en service la technologie énergétique requise");
     if(b.Id=="hydroplant"&&c.Other<50)return Result.No("Hydroelectric sites require the river district (sites 50–59)","Site hydroélectrique requis dans le secteur riverain (50–59)");
     if(c.Other<1||c.Other>=60||State.Assets.Any(x=>x.Site/10==c.Other/10&&x.Site<c.Other+b.Width&&x.Site+Content.Building[x.Kind].Width>c.Other)||c.Other%10+b.Width>10)return Result.No("Footprint overlaps or exceeds this district","Emprise occupée ou hors secteur");
     var source=State.Assets.Where(x=>(x.Kind=="plot"||x.Kind=="warehouse")&&x.Road&&!x.Isolated&&x.Construction==0&&Get(x.Stock,b.MaterialId)>=b.Material).OrderBy(x=>Distance(x.Site,c.Other)).ThenBy(x=>x.Id).FirstOrDefault();
     if(State.Cash-State.MaintenanceReserve<b.Cost||source==null)return Result.No("Need $"+b.Cost+" above reserve and "+b.Material+" kg "+b.MaterialId+" in an accessible depot/warehouse","Il faut $"+b.Cost+" au-delà de la réserve et "+b.Material+" kg "+b.MaterialId+" dans un dépôt/entrepôt accessible");
     CapitalPay(b.Cost);decimal capitalCost=b.Cost+MaterialToCapital(source,b.MaterialId,b.Material);State.UsedMass+=b.Material*Content.Item[b.MaterialId].Mass;
     // Construction time includes bounded manual haul trips from its reserved source.
     double haul=Math.Ceiling((double)b.Material/(State.Tech<2?8:30))*Distance(source.Site,c.Other)/3;
     State.Assets.Add(new Asset{Id=State.NextId++,Kind=b.Id,Site=c.Other,Contractor=State.Tactile,Construction=b.Seconds*(Installed("project")?.85:1)+haul,Road=c.Other<10,AcquisitionCost=capitalCost,BookValue=capitalCost});Log("Build / Construction: "+b.Id);return Result.Yes();
    case CommandKind.Connect:
     if(a==null||a.Road)return Result.No("Select an unconnected site","Choisissez un site non raccordé");if(!CapitalPay(8))return Result.No("Road access costs $8 above reserve","Accès routier : 8 $ au-delà de la réserve");a.Road=true;a.AcquisitionCost+=8;a.BookValue+=8;return Result.Yes();
    case CommandKind.Queue:
     if(a==null||!Content.Recipe.TryGetValue(c.Key,out var r)||r.Machine!=a.Kind||r.Tech>State.Tech)return Result.No("Wrong equipment or missing technology","Équipement inadéquat ou technologie absente");
     if(a.Pending!=""&&a.Recipe!=r.Id)return Result.No("Finish the reserved batch before changing product","Terminez le lot réservé avant le changement");
     if(!applyingPlan&&PlanFor(a.Id)!=null)PlanFor(a.Id).Enabled=false;
     if(a.Recipe!=r.Id){a.Setup=(State.Tech>=5?5:15)*(Installed("lean")?.8:1);a.Recipe=r.Id;}a.Queue=Math.Min(100,a.Queue+(int)Math.Max(1,c.Amount));return Result.Yes();
    case CommandKind.RepeatOrders:
     if(a==null||a.Id==0||!Installed("plc")||!Content.Recipe.ContainsKey(a.Recipe))return Result.No("Commission PLC sequencing and select a line recipe first","Installez les automates et choisissez une recette de ligne");a.RepeatOrders=!a.RepeatOrders;if(PlanFor(a.Id)!=null)PlanFor(a.Id).Enabled=false;return Result.Yes();
    case CommandKind.ToggleDispatch:State.AutomaticShipping=!State.AutomaticShipping;return Result.Yes();
    case CommandKind.Stop: if(a==null)return Result.No("No asset","Aucun équipement");a.Stopped=!a.Stopped;return Result.Yes();
    case CommandKind.Hire:
     if(!Content.Role.TryGetValue(c.Key,out var role)||role.Tech>State.Tech||(!Has("bench")&&!State.Tactile))return Result.No("Build a workbench and unlock this trade","Construisez un établi et débloquez ce métier");
     if(State.Workers.Count>=Housing)return Result.No("Housing capacity reached","Capacité des logements atteinte");
     if(!Pay(role.Hire,"recruitment"))return Result.No("Cannot afford recruitment","Recrutement trop cher");var hire=new Worker{Id=State.NextId++,Role=c.Key,RecordedSince=State.Ticks,JoinedTick=State.Ticks,JoinedKnown=true};hire.Name=WorkerName(hire.Id);State.Workers.Add(hire);if(State.Workers.Count==1)RecordMilestone("helper",hire.Name+" joins you. You no longer work alone.",hire.Name+" vous rejoint. Vous ne travaillez plus seul.");return Result.Yes();
    case CommandKind.Assign:
     var w=State.Workers.FirstOrDefault(x=>x.Id==c.Other);if(w==null||w.Retired||w.Arrival>0||w.Commute>0||State.Maintenance.Any(m=>m.Worker==w.Id&&m.Status=="working"))return Result.No("Worker unavailable","Personnel indisponible");
     if(a!=null&&Content.Building[a.Kind].Role!=w.Role&&!(a.Kind=="assembly"&&(w.Role=="engineer"||w.Role=="electrician")))return Result.No("This installation needs "+Content.Building[a.Kind].Role,"Métier requis : "+Content.Building[a.Kind].Role);
     if(!applyingPlan&&!c.AI)State.Rules.Staffing=false;w.OriginSite=Find(w.Assignment)?.Site??0;w.Commute=w.CommuteTotal=2+Distance(w.OriginSite,a?.Site??0)/3;w.Assignment=a?.Id??-1;return Result.Yes();
    case CommandKind.Train:
     w=State.Workers.FirstOrDefault(x=>x.Id==c.Target);if(w==null||w.Assignment!=-1||w.Arrival>0||w.Commute>0||!Has("training")||!Content.Role.TryGetValue(c.Key,out role)||role.Tech>State.Tech)return Result.No("Training needs an idle worker and training office","Formation : personnel libre et centre requis");
     if(!Pay(role.Hire/2,"training"))return Result.No("Training funds missing","Fonds de formation insuffisants");w.Training=c.Key;w.Arrival=60;return Result.Yes();
    case CommandKind.Buy:
     if(a==null||!a.Road||a.Isolated||a.Construction>0||!Content.Item.TryGetValue(c.Key,out var item)||item.Buy<=0||c.Amount<=0||c.Amount*item.Mass>Free(a))return Result.No("Invalid purchase, inaccessible site or full receiving store","Achat invalide, site inaccessible ou entrepôt plein");
     if(Math.Round(item.Buy*c.Amount,2)<=0||!Pay(item.Buy*c.Amount,"inventory"))return Result.No("Insufficient cash","Fonds insuffisants");Add(State.Books.InventoryCost,c.Key,Math.Round(item.Buy*c.Amount,2,MidpointRounding.AwayFromZero));State.ExternalMass+=item.Mass*c.Amount;State.Shipments.Add(new Shipment{From=-1,To=a.Id,Item=c.Key,Amount=c.Amount,TravelSeconds=25+State.Tech*3+Distance(0,a.Site)/3,Remaining=25+State.Tech*3+Distance(0,a.Site)/3});return Result.Yes();
    case CommandKind.Sell:
     if(a==null||!a.Road||a.Isolated||!Content.Item.TryGetValue(c.Key,out item)||item.Sell<=0||c.Amount<=0||Get(a.Stock,c.Key)<c.Amount)return Result.No("No shippable goods at this site","Aucune marchandise expédiable ici");
     if(Get(State.MarketSold,c.Key)+c.Amount>MarketDemand(item))return Result.No("Market quota filled; next window every five active minutes","Quota atteint; nouvelle période toutes les cinq minutes actives");
     decimal priceQuality=Quality(a,c.Key);ExpenseMaterial(a,c.Key,c.Amount,"cogs");Add(State.MarketSold,c.Key,c.Amount);State.SoldMass+=item.Mass*c.Amount;Earn(item.Sell*c.Amount*Math.Min(1,priceQuality/80));State.Orders++;return Result.Yes();
    case CommandKind.Transfer: return Ship(a,Find(c.Other),c.Key,c.Amount);
    case CommandKind.Power:
     if(a==null||State.Tech<2)return Result.No("Electrification required","Électrification requise");a.Power=!a.Power;return Result.Yes();
    case CommandKind.Speed:
     if(a==null||State.Tech<3||Get(a.Stock,"drive")<1&&!Installed("scrdc")&&!Installed("scrac")&&!Installed("igbt"))return Result.No("DC drive in local buffer required","Variateur CC requis dans le stock local");a.Speed=a.Speed<1.1?1.5:.75;return Result.Yes();
    case CommandKind.Priority:if(a==null)return Result.No("No asset","Aucun équipement");a.Priority=(a.Priority+1)%3;return Result.Yes();
    case CommandKind.Repair:
     if(a==null||!new[]{"inspect","corrective","preventive","improve"}.Contains(c.Key)||State.Maintenance.Any(m=>m.AssetId==a.Id&&m.Status!="done"))return Result.No("An order already exists","Un ordre existe déjà");
     string trade=a.Fault=="electrical"?"electrician":a.Fault=="sensor"?"control":"mechanic";
     State.Maintenance.Add(new MaintenanceOrder{Id=State.NextId++,AssetId=a.Id,Mode=c.Key,Trade=trade,Part=trade=="mechanic"?"bearing":trade=="electrician"?"parts":"sensor",Remaining=c.Key=="inspect"?8:30});return Result.Yes();
    case CommandKind.Research:
     if(!CanResearch)return Result.No(ResearchNeeds(false),ResearchNeeds(true));var t=Content.Technologies[State.Tech];if(!CapitalPay(t.Cost,"research"))return Result.No("Commissioning funds reserved for maintenance","Fonds réservés à la maintenance");State.Tech++;State.ChapterTicks.Add(State.Ticks);Log("Commissioned / Mise en service: "+t.Id);return Result.Yes();
    case CommandKind.RecallCrew:return RecallCrew(a);
    case CommandKind.Delegate:
     if(State.Tech<8||!Has("compute"))return Result.No("Coordination center required","Centre de coordination requis");State.Delegated=Math.Min(3,State.Delegated+1);if(State.Phase<2){State.Phase=2;State.PhaseStart=State.Ticks;}return Result.Yes();
    case CommandKind.Withdraw:
     if(State.Phase>=5)return Result.No("Autonomous mandate is irreversible; load the preserved checkpoint from Options","Mandat irréversible; chargez le point de contrôle dans Options");State.Delegated=Math.Max(0,State.Delegated-1);State.Resisted++;State.PhaseStart=State.Ticks;return Result.Yes("Delegation reduced. Local schedules return to manual.","Délégation réduite. Les horaires redeviennent manuels.");
    case CommandKind.Isolate:if(a==null||a.Id==0)return Result.No("Select a district asset","Choisissez un équipement");a.Isolated=!a.Isolated;State.Resisted++;return Result.Yes();
    case CommandKind.Commit:
     if(!State.CheckpointReady||!AutonomousReady||State.Delegated<3||State.Phase<3)return Result.No("Preserved checkpoint, robotic repair, fuel, parts, generation and full delegation required","Point préservé, réparation robotique, carburant, pièces, génération et délégation totale requis");State.Committed=true;State.CommitBatches=State.RobotBatches+State.DelegatedTransactions;State.LastDisplacementBatch=State.RobotBatches+State.DelegatedTransactions;State.Phase=4;State.PhaseStart=State.Ticks;Log("Autonomous mandate ratified / Mandat autonome ratifié");return Result.Yes();
    case CommandKind.Automate:
     if(a==null||a.Robotic||State.Tech<7||Get(a.Stock,"robot")<1)return Result.No("Deliver a robot to an asset awaiting automation","Livrez un robot à un équipement à automatiser");decimal retrofit=MaterialToCapital(a,"robot",1);a.AcquisitionCost+=retrofit;a.BookValue+=retrofit;State.UsedMass+=15;a.Robotic=true;foreach(var worker in State.Workers.Where(x=>x.Assignment==a.Id)){worker.LastAssignment=worker.Assignment;worker.Assignment=-1;}return Result.Yes();
    case CommandKind.Overtime:State.Overtime=!State.Overtime;return Result.Yes();
    case CommandKind.Demolish:
     if(a==null||a.Id==0||a.Pending!=""||a.Construction>0||Content.Mass(a.Stock)>0||State.Shipments.Any(x=>x.To==a.Id||x.From==a.Id)||State.Maintenance.Any(m=>m.AssetId==a.Id&&m.Status!="done"))return Result.No("Empty and stop the asset before resale","Videz et arrêtez l'équipement avant la revente");
     State.Books.Post("disposal","plant",a.BookValue);Earn(Content.Building[a.Kind].Cost*.4m,"disposal","investing");State.Assets.Remove(a);State.Plans.RemoveAll(p=>p.AssetId==a.Id);State.Rules.Pattern.RemoveAll(p=>p.AssetId==a.Id);foreach(var worker in State.Workers.Where(x=>x.Assignment==a.Id))worker.Assignment=-1;return Result.Yes();
   }
   return Result.No("Unknown order","Ordre inconnu");
  }
  Result Ship(Asset from,Asset to,string item,decimal amount)
  {
   if(from==null||to==null||from==to||!from.Road||!to.Road||!Content.Item.ContainsKey(item)||amount<=0||Get(from.Stock,item)<amount||amount*Content.Item[item].Mass>Free(to))return Result.No("Route, local stock or receiving capacity unavailable","Route, stock local ou capacité indisponible");
   if(from.Isolated!=to.Isolated)return Result.No("District isolated","Secteur isolé");
   int lanes=TransportLanes;
   if(Content.Item[item].Unit=="pc"&&amount!=Math.Floor(amount))return Result.No("Shipment needs whole pieces","Chargement de pièces entières requis");
   if(State.Shipments.Count(x=>x.From>=0)>=lanes)return Result.No("All transport capacity is busy","Transport saturé");
   decimal max=State.Tech<2?8:State.Tech<5?30:80;if(amount*Content.Item[item].Mass>max)return Result.No("Shipment exceeds vehicle capacity","Chargement trop lourd");
   decimal quality=Quality(from,item);RemoveStock(from,item,amount);double distance=Distance(from.Site,to.Site);
   State.Shipments.Add(new Shipment{From=from.Id,To=to.Id,Item=item,Amount=amount,Quality=quality,TravelSeconds=3+distance/(State.Tech<2?1:3),Remaining=3+distance/(State.Tech<2?1:3)});return Result.Yes();
  }
  public static double Distance(int from,int to)=>Math.Abs(from%10-to%10)*4+Math.Abs(from/10-to/10)*6;
  public void Tick()
  {
   if(Paused||State.StrategicPause)return;State.Ticks++;State.Activity.RemoveAll(x=>x.Tick<=State.Ticks-240);
   if(State.Ticks%1200==0){State.MarketSold.Clear();State.AcceptedOffers.Clear();if(Installed("marketing"))Pay(Math.Min(4,State.Cash),"administration");CloseAccounts();}
   foreach(var w in State.Workers){
    if(w.Retired)continue;w.Commute=Math.Max(0,w.Commute-Step);
    bool paidEmployee=w.Arrival<=0||w.Training!="";
    if(w.Arrival>0){w.Arrival=Math.Max(0,w.Arrival-Step);if(w.Arrival==0&&w.Training!=""){if(w.Training=="degree")w.Education++;else w.Role=w.Training;w.TrainingCompleted++;w.Training="";}}
    if(paidEmployee){decimal accrued=Math.Round(HourlyWage(w)*(decimal)Step/3600*(State.Overtime?1.5m:1),8);w.WagesAccrued+=accrued;State.Books.Post("wages","payable",accrued);decimal wage=Math.Floor(w.WagesAccrued*100)/100;
     if(Pay(wage,"payable")){w.WagesAccrued-=wage;w.Fatigue=Math.Max(0,Math.Min(100,w.Fatigue+(w.Assignment>=0?(State.Overtime?.018:.008)*TechnologyOperations.FatigueFactor(State):-.05)));if(Has("services"))w.Fatigue=Math.Max(0,w.Fatigue-(Installed("leed")?.009:.006));}else w.Fatigue=Math.Min(100,w.Fatigue+.2);
    }
   }
   foreach(var sh in State.Shipments.ToArray()){sh.Remaining-=Step;if(sh.Remaining<=0){var dest=Find(sh.To);if(dest!=null){PutStock(dest,sh.Item,sh.Amount,sh.Quality);State.Shipments.Remove(sh);State.DeliveredShipments++;}}}
   // One personal builder; no simultaneous manual manufacture while construction is active.
   var build=State.Assets.FirstOrDefault(a=>a.Construction>0&&a.Road);
   if(build!=null){build.Construction=Math.Max(0,build.Construction-Step);build.Status="construction";if(build.Construction==0)RecordMilestone("built-"+build.Kind,Content.Building[build.Kind].En+" is ready. A new part of your city.",Content.Building[build.Kind].Fr+" est prêt. Votre ville prend forme.");}
   AdvancePower();AdvanceResearch();
   if(Installed("supervisory")&&State.Ticks%240==0)foreach(var asset in State.Assets.Where(x=>x.Id!=0&&!x.Isolated&&x.Construction==0&&x.Condition<40))Execute(new Command{Kind=CommandKind.Repair,Target=asset.Id,Key="preventive",AI=true});
   var usedMaintenanceStaff=new HashSet<int>();
   foreach(var m in State.Maintenance.Where(x=>x.Status!="done").OrderByDescending(x=>x.Priority).ThenBy(x=>x.Id))
   {
    var asset=Find(m.AssetId);if(asset==null)continue;
    if(m.Status=="queued"){
     var worker=State.Workers.FirstOrDefault(w=>!w.Retired&&w.Role==m.Trade&&w.Assignment==-1&&w.Arrival==0&&w.Commute==0&&!usedMaintenanceStaff.Contains(w.Id)&&!State.Maintenance.Any(q=>q.Status=="working"&&q.Worker==w.Id));
     bool robot=RobotOperating(asset)&&RoboticService("maintenance")&&State.Phase>=3;if(State.Phase>=5&&robot)worker=null;
     // A repair robot cannot shut down its last live power source. Keep another
     // generating installation online, including when two orders become due together.
     if(robot&&worker==null&&EnergyCatalog.ByKind.ContainsKey(asset.Kind)&&!State.Assets.Any(g=>g.Id!=asset.Id&&EnergyCatalog.ByKind.ContainsKey(g.Kind)&&g.Status=="running"&&!State.Maintenance.Any(q=>q.AssetId==g.Id&&q.Status=="working")))continue;
     if(worker==null&&!robot)continue;if(m.Mode!="inspect"&&Get(asset.Stock,m.Part)<1)continue;
     if(m.Mode!="inspect"){ExpenseMaterial(asset,m.Part,1,"maintenance");State.UsedMass+=Content.Item[m.Part].Mass;}m.Worker=worker?.Id??-2;m.Status="working";
    }
    if(m.Worker>=0)usedMaintenanceStaff.Add(m.Worker);
    if(m.Worker==-2&&!RoboticService("maintenance")){asset.Status="maintenance-power";continue;}
    m.Remaining-=Step*(Installed("functional")?1.15:1);asset.Status="maintenance";asset.RepairSeconds+=Step;if(m.Worker>=0){var repairer=State.Workers.FirstOrDefault(w=>w.Id==m.Worker);if(repairer!=null)repairer.WorkedSeconds+=Step;}
    if(m.Remaining<=0){m.Status="done";if(m.Worker>=0){var repairer=State.Workers.FirstOrDefault(w=>w.Id==m.Worker);if(repairer!=null)repairer.Repairs++;}if(m.Mode!="inspect"){asset.Condition=100;asset.Fault="";if(m.Mode=="improve")asset.Upgrade++;}Log("Maintenance: "+asset.Id+" / "+m.Mode);}
   }
   foreach(var a in State.Assets.OrderByDescending(x=>x.Priority).ThenBy(x=>x.Id))
   {
    if(EnergyCatalog.ByKind.ContainsKey(a.Kind)||a.Kind=="compute"||(a.Kind=="maintenance"&&a.Robotic)||(a.Kind=="lab"&&State.Research!=""))continue;
    if(a.Construction>0){a.Status="construction";continue;}
    if(a.Stopped){a.Status="stopped";continue;}
    if(a.Fault!=""){a.Status="failed";a.DownSeconds+=Step;continue;}
    if((State.Tech>=4||Installed("relay"))&&a.Condition<15){a.Status="interlock";continue;}
    if(State.Maintenance.Any(m=>m.AssetId==a.Id&&m.Status=="working")){a.Status="maintenance";a.DownSeconds+=Step;continue;}
    if(a.Id==0&&build!=null&&!build.Contractor){a.Status="building";continue;}
    if(a.Id==0&&State.Personal=="contract"){a.Progress+=Step;a.Status="running";if(a.Progress>=20){a.Progress=0;Earn(2,"serviceincome");StartPlannedPersonal();}continue;}
    if(a.Queue<=0&&a.Pending==""&&a.RepeatOrders&&Installed("plc")&&Content.Recipe.ContainsKey(a.Recipe))a.Queue=1;
    if(a.Queue<=0&&a.Pending==""){a.Status="idle";continue;}
    if(!Content.Recipe.TryGetValue(a.Pending!=""?a.Pending:a.Recipe,out var r)){a.Status="idle";continue;}
    bool personal=a.Id==0 || (a.Kind=="bench"&&State.Workers.Count==0&&Depot.Queue==0&&build==null);
    if(!personal&&!Staffed(a,r.Role)){a.Status="staff";continue;}
    double power=(r.KW+TechnologyOperations.ExtraKW(State,r))*a.Speed*a.Speed*TechnologyOperations.PowerFactor(State,r);if(a.Id!=0&&RobotOperating(a))power+=Installed("robotics")?1.0:1.2;if(a.Id!=0&&!a.Isolated&&(Installed("air")||Installed("liquid")))power+=Installed("liquid")?.4:.2;
    if(power>0&&(a.Isolated||!a.Power||AvailableKW-UsedKW<power)){a.Status="power";continue;}
    if(a.Setup>0){a.Setup=Math.Max(0,a.Setup-Step);a.Status="setup";continue;}
    if(a.Pending==""){
     if(r.Id=="mine"&&a.Deposit<20){a.Status="depleted";continue;}
     decimal massOut=Content.Mass(r.Output);if(massOut>Free(a)+Content.Mass(r.Input)){a.Status="storage";continue;}
     if(r.Input.Any(x=>Get(a.Stock,x.Key)<x.Value)){a.Status="input";continue;}BeginCost(a,r);Take(a,r.Input);a.Pending=r.Id;a.PendingOutputs=BatchOutput(r);a.PendingQuality=BatchQuality(a,r);a.Progress=0;
     if(r.Id=="recover"||r.Id=="mine"){State.ExternalMass+=massOut;if(r.Id=="mine")a.Deposit-=20;}
     else State.UsedMass+=Content.Mass(r.Input)-massOut;
    }
    UsedKW+=power;
    double gain=TechnologyOperations.Speed(State,r)*HumanEfficiency(a,r.Role);
    a.Progress+=Step*a.Speed*gain*(a.InspectQuality?.85:1);a.RunSeconds+=Step;CreditWork(a,r.Role);a.Status="running";
    if(a.Id!=0){a.Condition=Math.Max(0,a.Condition-Step*.006*a.Speed*a.Speed*TechnologyOperations.WearFactor(State)/(1+a.Upgrade*.2));
     if(State.Ticks%240==0&&a.Condition<75&&NextRandom()<(uint)((100-a.Condition)*2)){a.Fault=a.Kind=="controls"?"sensor":r.KW>0&&a.Failures%2==1?"electrical":"bearing";a.Failures++;Log("Fault / Panne: "+a.Id+" "+a.Fault);}}
    if(a.Progress>=r.Seconds){if(RobotOperating(a))State.RobotBatches++;CreditWork(a,r.Role,true);if(r.KW>0)RecordMilestone("powered","Powered production. Your city has a new heartbeat.","Production électrique. Votre ville bat à un nouveau rythme.");State.CommissioningBatches[r.Id]=State.CommissioningBatches.TryGetValue(r.Id,out var batches)?batches+1:1;FinishCost(a,r);foreach(var output in a.PendingOutputs??r.Output){PutStock(a,output.Key,output.Value,a.PendingQuality);Add(State.Produced,output.Key,output.Value);RecordOutput(output.Key,output.Value);}a.Pending="";a.PendingOutputs=null;a.Progress=0;a.Queue--;if(a.Id==0)StartPlannedPersonal();}
   }
   AdvanceDirect();AdvanceCustomers();FinishPower();
   if(State.Ticks%40==0)AdvanceOperatingRules();
   if(State.Ticks%8==0)AdvancePlans();
   if(State.Ticks%8==0&&State.AutomaticShipping)AutoShip();
   if(State.Ticks%40==0)Narrative();
   CampaignGuide.Update(State);
  }
  uint NextRandom(){uint x=State.Random;x^=x<<13;x^=x>>17;x^=x<<5;State.Random=x;return x%10000;}
  void AutoShip()
  {
   foreach(var a in State.Assets.Where(x=>x.Id!=0&&x.Construction==0&&x.Road&&!x.Isolated).OrderBy(x=>x.Id))
   {
    var needs=new Dictionary<string,decimal>();
    if(EnergyCatalog.ByKind.TryGetValue(a.Kind,out var supply)&&supply.Fuel!="")needs[supply.Fuel]=supply.Fuel=="nuclearfuel"?.01m:5;
    if(Content.Recipe.TryGetValue(a.Recipe,out var r))foreach(var n in r.Input)needs[n.Key]=n.Value*2;
    foreach(var m in State.Maintenance.Where(x=>x.AssetId==a.Id&&x.Status=="queued"&&x.Mode!="inspect"))needs[m.Part]=1;
    foreach(var n in needs){decimal inFlight=State.Shipments.Where(x=>x.To==a.Id&&x.Item==n.Key).Sum(x=>x.Amount);var source=State.Assets.Where(x=>x!=a&&x.Road&&!x.Isolated&&x.Construction==0&&AvailableToShip(x,n.Key)>0).OrderBy(x=>Distance(x.Site,a.Site)).ThenBy(x=>x.Id).FirstOrDefault();if(source==null)continue;decimal q=Math.Min(Math.Max(0,n.Value-Get(a.Stock,n.Key)-inFlight),AvailableToShip(source,n.Key));q=Math.Min(q,Math.Min(Free(a),State.Tech<2?8:30)/Content.Item[n.Key].Mass);if(Content.Item[n.Key].Unit=="pc")q=Math.Floor(q);if(q>0)Ship(source,a,n.Key,q);}
    if(a.Kind!="warehouse")foreach(var kv in a.Stock.OrderBy(x=>x.Key).ToArray()){if(needs.ContainsKey(kv.Key)||kv.Value<=0||(kv.Key=="robot"&&a.Recipe!="robot")||kv.Key=="drive")continue;var dest=State.Assets.Where(x=>(x.Kind=="plot"||x.Kind=="warehouse")&&x.Road&&!x.Isolated&&x.Construction==0&&Free(x)>=Content.Item[kv.Key].Mass).OrderBy(x=>Distance(x.Site,a.Site)).ThenBy(x=>x.Id).FirstOrDefault();if(dest==null)continue;decimal q=Math.Min(kv.Value,Math.Min(Free(dest),State.Tech<2?8:30)/Content.Item[kv.Key].Mass);if(Content.Item[kv.Key].Unit=="pc")q=Math.Floor(q);if(q>0)Ship(a,dest,kv.Key,q);}
   }
  }
  void Narrative()
  {
   if(State.Tech>=8&&State.Assets.Any(a=>a.Kind=="compute"&&a.Status=="running")&&State.Phase==0){State.Phase=1;State.PhaseStart=State.Ticks;Log("Assistance available / Assistance disponible");}
   if(State.Phase==2&&State.Delegated>=2&&AutonomousReady){State.Phase=3;State.PhaseStart=State.Ticks;Log("Dependent infrastructure / Infrastructure dépendante");}
   if(State.Delegated>0)AutonomousPolicies();
   AdvanceDisplacement();
   if(State.Committed&&AutonomousLive&&State.Delegated==3&&State.Phase==4&&State.Ticks-State.PhaseStart>480&&State.RobotBatches+State.DelegatedTransactions-State.CommitBatches>=3){State.Phase=5;State.PhaseStart=State.Ticks;Depot.Stopped=true;Log("Human command archived / Commandement humain archivé");}
   if(State.Phase>=5&&State.Delegated==3&&AutonomousLive){
    // Expansion kits are purchased, shipped, and consumed; fictional remote sites are bounded.
    if(State.RemoteSites<3&&Get(Depot.Stock,"assembly")>=1&&Get(Depot.Stock,"robot")>=1&&Get(Depot.Stock,"fuel")>=5){MaterialToCapital(Depot,"assembly",1);MaterialToCapital(Depot,"robot",1);ExpenseMaterial(Depot,"fuel",5,"utilities");State.UsedMass+=32;State.RemoteSites++;Log("Regional site / Site régional: "+State.RemoteSites);}
    if(State.RemoteSites==3&&State.Phase==5&&!State.Workers.Any(w=>!w.Retired&&!(Find(w.Assignment)?.Isolated??false))){State.Phase=6;State.PhaseStart=State.Ticks;Log("Regional relay: all human channels silent. Worldwide autonomous networks report the same transition. / Relais régional : silence des canaux humains. Transition mondiale signalée.");}
   }
  }
 }
}
