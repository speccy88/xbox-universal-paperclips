using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
namespace UniversalPaperclipsXbox.Ascent
{
 public static class CampaignCodec
 {
  public const string SaveFile="ascent-v1.json",BackupFile="ascent-v1.backup.json",CheckpointFile="ascent-pre-takeover.json";
  public static string Encode(CampaignState s){Validate(s);using(var m=new MemoryStream()){new DataContractJsonSerializer(typeof(CampaignState)).WriteObject(m,s);return Encoding.UTF8.GetString(m.ToArray());}}
  public static CampaignState Decode(string json){using(var m=new MemoryStream(Encoding.UTF8.GetBytes(json))){var s=(CampaignState)new DataContractJsonSerializer(typeof(CampaignState)).ReadObject(m);Upgrade(s);if(s?.Assets!=null)foreach(var a in s.Assets)if(a.Pending!=""&&a.PendingOutputs==null&&Content.Recipe.ContainsKey(a.Pending))a.PendingOutputs=new System.Collections.Generic.Dictionary<string,decimal>(Content.Recipe[a.Pending].Output);Validate(s);return s;}}
  static void Upgrade(CampaignState s){
   if(s?.Format!="industrial-ascent")return;
   if(s.Version==1){s.Version=2;foreach(var a in s.Assets??new System.Collections.Generic.List<Asset>())if(a.Pending!=""&&a.PendingOutputs==null&&Content.Recipe.ContainsKey(a.Pending))a.PendingOutputs=new System.Collections.Generic.Dictionary<string,decimal>(Content.Recipe[a.Pending].Output);if(string.IsNullOrEmpty(s.RunId))s.RunId="prototype-"+s.Random+"-"+s.Ticks;}
   if(s.Version==2&&s.GuideRevision==0){s.GuideRevision=1;s.Guided=true;s.GuideStage=CampaignGuide.ExistingStage(s);s.GuideSeen=s.GuideStage;}
   if(s.Version==2&&s.ActivityRevision==0){s.ActivityRevision=1;s.Activity=new System.Collections.Generic.List<ActivitySample>();s.OfferNext=new System.Collections.Generic.Dictionary<string,long>();s.PlannedPersonal="";s.PlannedBatches=0;}
   if(s.Version==2&&s.PlayRevision==0){s.PlayRevision=1;s.Plans=new System.Collections.Generic.List<OperatingPlan>();s.DeliveredOrders=0;s.MissedOrders=0;}
   if(s.Version==2&&s.PlayRevision==1){s.PlayRevision=2;if(s.CommissioningBatches==null)s.CommissioningBatches=new System.Collections.Generic.Dictionary<string,int>();}
   if(s.Version==2&&s.AuthorityRevision==0){s.AuthorityRevision=1;s.Decisions=new System.Collections.Generic.List<DecisionRecord>();foreach(var w in s.Workers??new System.Collections.Generic.List<Worker>())w.LastAssignment=-1;}
   if(s.Version==2&&s.PeopleRevision==0){
    s.PeopleRevision=1;s.Rules=new OperatingRules();s.Celebrations=new System.Collections.Generic.List<JourneyEvent>();
    foreach(var w in s.Workers??new System.Collections.Generic.List<Worker>()){w.Name=CampaignEngine.WorkerName(w.Id);w.RecordedSince=s.Ticks;w.JoinedKnown=false;}
    foreach(var sh in s.Shipments??new System.Collections.Generic.List<Shipment>())sh.TravelSeconds=Math.Max(1,sh.Remaining);
    foreach(var m in s.Maintenance??new System.Collections.Generic.List<MaintenanceOrder>())m.Priority=1;
   }
  }
  static void Need(bool ok){if(!ok)throw new SerializationException("Invalid or unsupported Industrial Ascent save. Original retained.");}
  public static void Validate(CampaignState s)
  {
   Need(s!=null&&s.Clippers>=0&&s.Clippers<=4&&s.ClipperFraction>=0&&s.ClipperFraction<1&&s.CounterUtility>=0&&s.CounterUtility<.02m);
   Need(s!=null&&s.Format=="industrial-ascent"&&s.Version==2&&!string.IsNullOrEmpty(s.RunId)&&s.Tech>=0&&s.Tech<=8&&s.Phase>=0&&s.Phase<=6&&s.Ticks>=0&&s.Random!=0);
   Need(s.Cash>=0&&s.Income>=0&&s.Expense>=0&&s.Cash==s.Income-s.Expense);
   Need(s.GuideRevision==1&&s.GuideStage>=0&&s.GuideStage<=9&&s.GuideSeen>=0&&s.GuideSeen<=s.GuideStage);
   Need(s.ActivityRevision==1&&s.Activity!=null&&s.Activity.Count<=241&&s.OfferNext!=null);
   Need(s.CommissioningBatches!=null&&s.CommissioningBatches.All(x=>Content.Recipe.ContainsKey(x.Key)&&x.Value>=0));
   Need(s.DeliveredShipments>=0);
   Need(s.AuthorityRevision==1&&s.DelegatedTransactions>=0&&s.RobotBatches>=0&&s.CommitBatches>=0&&s.CommitBatches<=s.RobotBatches+s.DelegatedTransactions&&s.LastDisplacementBatch>=0&&s.LastDisplacementBatch<=s.RobotBatches+s.DelegatedTransactions&&s.Decisions!=null&&s.Decisions.Count<=48&&s.Decisions.All(d=>d.Tick>=0&&d.Tick<=s.Ticks&&d.Action!=null&&d.Key!=null));
   foreach(var w in s.Workers)Need(w.LastAssignment>=-1&&w.RetiredAt>=0&&w.RetiredAt<=s.Ticks);
   Need(s.PeopleRevision==1&&s.Rules!=null&&s.Celebrations!=null&&s.Celebrations.Count<=64&&s.Celebrations.All(x=>x.Tick>=0&&x.Tick<=s.Ticks)&&s.Celebrations.Select(x=>x.Code).Distinct().Count()==s.Celebrations.Count);
   Need(s.Rules.Maintenance>=0&&s.Rules.Maintenance<=3&&s.Rules.RepairBudget>=0&&s.Rules.RepairBudget<=100&&s.Rules.RepairSpent>=0&&s.Rules.Window>=0&&s.Rules.Window<=s.Ticks/1200&&s.Rules.Pattern!=null&&s.Rules.Pattern.Count<=120);
   Need(s.PlayRevision==2&&s.Plans!=null&&s.Plans.Count<=60&&s.Plans.Select(p=>p.AssetId).Distinct().Count()==s.Plans.Count&&s.DeliveredOrders>=0&&s.MissedOrders>=0&&s.Reputation>=0&&s.Reputation<=100);
   Need(s.Activity.All(x=>x.Tick>=0&&x.Tick<=s.Ticks&&x.Tick>s.Ticks-240&&x.Clips>=0&&x.Received>=0&&x.Spent>=0&&x.Operating+x.Investing+x.Financing==x.Received-x.Spent));
   Need(s.Activity.Select(x=>x.Tick).SequenceEqual(s.Activity.Select(x=>x.Tick).Distinct().OrderBy(x=>x)));
   Need(s.PlannedPersonal==""?s.PlannedBatches==0:new[]{"recover","handclips","contract"}.Contains(s.PlannedPersonal)&&s.PlannedBatches>=1&&s.PlannedBatches<=20);
   Need(s.OfferNext.All(x=>CommerceCatalog.Offers.Any(o=>o.Id==x.Key)&&x.Value>=0));
   Need(s.Assets!=null&&s.Assets.Count>0&&s.Assets.Count<=60&&s.Assets[0].Id==0&&s.Assets[0].Kind=="plot"&&s.Assets.Select(a=>a.Id).Distinct().Count()==s.Assets.Count);
   Need(s.Workers!=null&&s.Shipments!=null&&s.Maintenance!=null&&s.Journal!=null&&s.Produced!=null&&s.MarketSold!=null&&s.ChapterTicks!=null&&s.Technologies!=null&&s.InstalledTechnologies!=null&&s.Technologies.All(TechnologyTree.ById.ContainsKey)&&s.InstalledTechnologies.All(s.Technologies.Contains));
   Need((s.Research==""||TechnologyTree.ById.ContainsKey(s.Research))&&s.ResearchWork>=0&&!double.IsInfinity(s.ResearchWork)&&!double.IsNaN(s.ResearchWork));
   Need(s.Technologies.Distinct().Count()==s.Technologies.Count&&s.InstalledTechnologies.Distinct().Count()==s.InstalledTechnologies.Count);
   foreach(var a in s.Assets){Need(Content.Building.ContainsKey(a.Kind)&&a.Stock!=null&&a.Site>=0&&a.Site<60&&a.Queue>=0&&a.Queue<=100&&a.Progress>=0&&!double.IsInfinity(a.Progress)&&!double.IsNaN(a.Progress)&&a.Condition>=0&&a.Condition<=100&&a.Construction>=0&&a.Speed>=.5&&a.Speed<=2);Need(a.Pending==""||Content.Recipe.ContainsKey(a.Pending));foreach(var kv in a.Stock)Need(Content.Item.ContainsKey(kv.Key)&&kv.Value>=0);Need(Content.Mass(a.Stock)<=Content.Building[a.Kind].Capacity);}
   foreach(var a in s.Assets){
    Need(a.Recipe==""||Content.Recipe.ContainsKey(a.Recipe));Need(a.StoredKWh==0||a.Kind=="batterybank");
    if(a.Pending!=""){var recipe=Content.Recipe[a.Pending];Need(recipe.Machine==a.Kind&&a.PendingOutputs!=null&&a.PendingOutputs.All(kv=>Content.Item.ContainsKey(kv.Key)&&kv.Value>=0));Need(Content.Mass(a.PendingOutputs)==Content.Mass(recipe.Output));}
    foreach(var kv in a.Stock)Need(Content.Item[kv.Key].Unit!="pc"||kv.Value==Math.Floor(kv.Value));
    Need(a.Site%10+Content.Building[a.Kind].Width<=10&&!s.Assets.Any(b=>b.Id!=a.Id&&b.Site/10==a.Site/10&&a.Site<b.Site+Content.Building[b.Kind].Width&&b.Site<a.Site+Content.Building[a.Kind].Width));
   }
   foreach(var w in s.Workers)Need(Content.Role.ContainsKey(w.Role)&&(w.Assignment==-1||s.Assets.Any(a=>a.Id==w.Assignment))&&w.Fatigue>=0&&w.Fatigue<=100&&w.Arrival>=0);
   foreach(var w in s.Workers)Need(w.Name!=null&&w.Name.Length<=80&&w.RecordedSince>=0&&w.RecordedSince<=s.Ticks&&w.JoinedTick>=0&&w.JoinedTick<=s.Ticks&&w.WorkedSeconds>=0&&!double.IsNaN(w.WorkedSeconds)&&!double.IsInfinity(w.WorkedSeconds)&&w.Commute>=0&&w.Commute<=w.CommuteTotal&&w.CommuteTotal<=300&&w.Batches>=0&&w.Repairs>=0&&w.TrainingCompleted>=0&&w.OriginSite>=0&&w.OriginSite<60);
   foreach(var slot in s.Rules.Pattern)Need(Content.Role.ContainsKey(slot.Role)&&s.Assets.Any(a=>a.Id==slot.AssetId));
   Need(s.Rules.Pattern.Select(x=>x.AssetId+":"+x.Role).Distinct().Count()==s.Rules.Pattern.Count);
   Need(s.Workers.Select(w=>w.Id).Distinct().Count()==s.Workers.Count);
   foreach(var sh in s.Shipments)Need(Content.Item.ContainsKey(sh.Item)&&sh.Amount>0&&sh.Remaining>=0&&s.Assets.Any(a=>a.Id==sh.To)&&(sh.From==-1||s.Assets.Any(a=>a.Id==sh.From)));
   var e=new CampaignEngine(s);foreach(var a in s.Assets)Need(e.Free(a)>=0&&a.StoredKWh>=0&&a.StoredKWh<=20);
   foreach(var p in s.Plans){Need(e.Find(p.AssetId)!=null&&p.AssetId!=0&&Content.Recipe.ContainsKey(p.Recipe)&&Content.Recipe[p.Recipe].Machine==e.Find(p.AssetId).Kind&&p.TargetBatches>=1&&p.TargetBatches<=10&&p.Budget>=0&&p.Budget<=100&&p.Spent>=0&&p.Window>=0&&p.Window<=s.Ticks/1200);}
   Need(s.Books.Balanced&&s.Books.Get("cash")==s.Cash&&s.Books.Get("debt")==-s.Debt&&s.Books.Get("investment")==s.Treasury&&s.Treasury>=0&&s.MaintenanceReserve>=0);
   Need(Math.Abs(s.Books.Get("inventory")-s.Books.InventoryCost.Values.Sum()-s.Assets.Sum(a=>a.PendingCost))<.000001m);
   foreach(var m in s.Maintenance)Need((m.Status=="done"||s.Assets.Any(a=>a.Id==m.AssetId))&&Content.Role.ContainsKey(m.Trade)&&Content.Item.ContainsKey(m.Part)&&m.Priority>=0&&m.Priority<=2);
  }
  public static decimal AccountedMass(CampaignState s)=>s.Assets.Sum(a=>Content.Mass(a.Stock)+(a.Pending==""?0:Content.Mass(a.PendingOutputs??Content.Recipe[a.Pending].Output)))+s.Shipments.Sum(x=>Content.Item[x.Item].Mass*x.Amount)+s.UsedMass+s.SoldMass;
  public static bool SameCampaign(CampaignState a,CampaignState b)=>a!=null&&b!=null&&a.RunId==b.RunId;
 }
}
