using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
namespace UniversalPaperclipsXbox.Ascent
{
 [DataContract] public sealed class CampaignState
 {
  [DataMember] public bool Tactile,AutoRetail;
  [DataMember] public int Clippers;
  [DataMember] public double ClipperFraction;
  [DataMember] public decimal CounterUtility;
  [DataMember] public string Format="industrial-ascent";
  [DataMember] public string RunId=Guid.NewGuid().ToString("N");
  [DataMember] public Ledger Books;
  [DataMember] public decimal Treasury,MaintenanceReserve;
  [DataMember] public decimal GeneratedKWh,SpilledKWh,StorageLossKWh;
  [DataMember] public decimal Reputation=60;
  [DataMember] public int PlayRevision=2,DeliveredOrders,MissedOrders;
  [DataMember] public int PeopleRevision=1,DeliveredShipments;
  [DataMember] public int AuthorityRevision=1,RobotBatches,CommitBatches,LastDisplacementBatch,DelegatedTransactions;
  [DataMember] public List<DecisionRecord> Decisions=new List<DecisionRecord>();
  [DataMember] public OperatingRules Rules=new OperatingRules();
  [DataMember] public List<JourneyEvent> Celebrations=new List<JourneyEvent>();
  [DataMember] public List<OperatingPlan> Plans=new List<OperatingPlan>();
  [DataMember] public Dictionary<string,int> CommissioningBatches=new Dictionary<string,int>();
  [DataMember] public List<CustomerOrder> CustomerOrders=new List<CustomerOrder>();
  [DataMember] public List<string> AcceptedOffers=new List<string>();
  [DataMember] public int Version=2,Tech,Orders,NextId=1,Phase,Delegated,Resisted,RemoteSites;
  [DataMember] public long Ticks;
  [DataMember] public bool Guided;
  [DataMember] public int GuideRevision;
  [DataMember] public int GuideStage,GuideSeen;
  [DataMember] public uint Random=123456789;
  [DataMember] public decimal Cash,Income,Expense,ExternalMass,SoldMass,UsedMass,EnergyKWh;
  [DataMember] public bool CheckpointReady;
  [DataMember] public List<string> Technologies=new List<string>(),InstalledTechnologies=new List<string>();
  [DataMember] public string Research="";
  [DataMember] public double ResearchWork;
  [DataMember] public decimal ResearchBudget,Debt,Dividends;
  [DataMember] public double OwnerConfidence=60;
  [DataMember] public bool Committed,AutomaticShipping=true,Overtime,StrategicPause;
  [DataMember] public string Personal="recover";
  [DataMember] public int ActivityRevision=1,PlannedBatches;
  [DataMember] public string PlannedPersonal="";
  [DataMember] public List<ActivitySample> Activity=new List<ActivitySample>();
  [DataMember] public Dictionary<string,long> OfferNext=new Dictionary<string,long>();
  [DataMember] public List<Asset> Assets=new List<Asset>();
  [DataMember] public List<Worker> Workers=new List<Worker>();
  [DataMember] public List<Shipment> Shipments=new List<Shipment>();
  [DataMember] public List<MaintenanceOrder> Maintenance=new List<MaintenanceOrder>();
  [DataMember] public Dictionary<string,decimal> Produced=new Dictionary<string,decimal>(),MarketSold=new Dictionary<string,decimal>();
  [DataMember] public List<string> Journal=new List<string>();
  [DataMember] public List<long> ChapterTicks=new List<long>();
  [DataMember] public long PhaseStart;
  public static CampaignState NewDirect(uint seed=123456789){var s=New(seed);s.Tactile=s.AutoRetail=true;s.Personal="handclips";s.Assets[0].Recipe="";s.Assets[0].Queue=0;s.Assets[0].Stock["wire"]=2;s.Assets[0].QualityTotals["wire"]=180;s.ExternalMass=2;return s;}
  public static CampaignState New(uint seed=123456789){var s=new CampaignState{Random=seed==0?1:seed,Guided=true,GuideRevision=1};s.Assets.Add(new Asset{Id=0,Kind="plot",Site=0,Recipe="recover",Queue=1,Road=true,Power=true});return s;}
 }
 [DataContract] public sealed class Asset
 {
  [DataMember] public int Id,Site,Queue,Upgrade,Priority=1,Failures;
  [DataMember] public string Kind,Recipe="",Pending="",Fault="",Status="idle";
  [DataMember] public bool Contractor,Road,Power,Stopped,Isolated,Robotic,RobotParked,Dormant;
  [DataMember] public double Construction,Progress,Setup,Condition=100,Speed=1,RunSeconds,DownSeconds,RepairSeconds;
  [DataMember] public decimal Deposit=20000;
  [DataMember] public decimal PendingCost,AcquisitionCost,BookValue;
  [DataMember] public decimal StoredKWh;
  [DataMember] public bool InspectQuality,RepeatOrders;
  [DataMember] public decimal PendingQuality=90;
  [DataMember] public Dictionary<string,decimal> QualityTotals=new Dictionary<string,decimal>(),PendingOutputs;
  [DataMember] public Dictionary<string,decimal> Stock=new Dictionary<string,decimal>();
 }
 [DataContract] public sealed class Worker
 {
  [DataMember] public string Name="";
  [DataMember] public long RecordedSince,JoinedTick;
  [DataMember] public bool JoinedKnown;
  [DataMember] public double WorkedSeconds,Commute,CommuteTotal;
  [DataMember] public int Batches,Repairs,TrainingCompleted,OriginSite;
  [DataMember] public int Id,Assignment=-1,Education=1;
  [DataMember] public string Role,Training="";
  [DataMember] public double Arrival=15,Fatigue;
  [DataMember] public decimal WagesAccrued;
  [DataMember] public bool Retired;
  [DataMember] public int LastAssignment=-1;
  [DataMember] public long RetiredAt;
 }
 [DataContract] public sealed class Shipment
 {
  [DataMember] public double TravelSeconds;
  [DataMember] public int From,To,Carrier=-1;
  [DataMember] public string Item;
  [DataMember] public decimal Amount;
  [DataMember] public decimal Quality=90;
  [DataMember] public double Remaining;
 }
 [DataContract] public sealed class MaintenanceOrder
 {
  [DataMember] public int Id,AssetId,Worker=-1,Priority=1;
  [DataMember] public string Mode,Trade,Part,Status="queued";
  [DataMember] public double Remaining;
 }
 public enum CommandKind { Work,Build,Connect,Queue,Stop,Hire,Assign,Train,Buy,Sell,Transfer,Power,Speed,Priority,Repair,Research,Delegate,Withdraw,Isolate,Commit,Demolish,Overtime,Automate,FundResearch,InstallTechnology,Educate,Investor,Dividend,InvestTreasury,RedeemTreasury,Reserve,OwnerDraw,AcceptOrder,FulfillOrder,InspectQuality,DisposeWaste,RepeatOrders,ToggleDispatch,Plan,PlanBudget,StaffPattern,MaintenancePolicy,RepairPriority,RecallCrew,Tactile }
 public sealed class Command {public CommandKind Kind;public int Target,Other;public string Key="";public decimal Amount=1;public bool AI;}
 public sealed class Result {public bool Ok;public string En,Fr;public static Result Yes(string en="Order accepted",string fr="Ordre accepté")=>new Result{Ok=true,En=en,Fr=fr};public static Result No(string en,string fr)=>new Result{En=en,Fr=fr};}
 public sealed class SimulationClock
 {
  double remainder;
  public void Reset(){remainder=0;}
  public void Advance(double elapsed,bool paused,Action tick,int playback=1){if(paused||double.IsNaN(elapsed)||double.IsInfinity(elapsed)||elapsed<0){Reset();return;}remainder+=Math.Min(.25,elapsed)*(playback==4||playback==16?playback:1);while(remainder>=.25){remainder-=.25;tick();}}
 }
}
