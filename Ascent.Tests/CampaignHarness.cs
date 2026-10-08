using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using UniversalPaperclipsXbox.Ascent;
partial class Program
{
 static void CampaignHarness(string folder)
 {
  Directory.CreateDirectory(folder);var report=new List<string>{"seed,policy,active_seconds,era,phase,assets,cash,accepted_commands,cash_crisis_seconds,chapter_seconds,stopped_reasons"};
  var losses=new List<string>{"seed,policy,status,configured_asset_seconds"};
  foreach(var spec in new[]{(11u,"import"),(29u,"integrated"),(103u,"conservative")}){
   var policy=new FactoryPolicy(spec.Item1,spec.Item2);var watch=Stopwatch.StartNew();int crisis=0;bool small=false,medium=false;
   var durations=new Dictionary<string,decimal>();
   for(int i=0;i<12*3600*4;i++){
    if(i%4==0){policy.Decide();if(policy.E.State.Cash<1)crisis++;}
    policy.E.Tick();
    // Sum time for constructed assets with configured recipes, not service buildings
    // or founder activity. Multiple lines can lose time simultaneously. These are
    // asset-seconds and must never be presented as player waiting time or OEE.
    foreach(var a in policy.E.State.Assets.Where(a=>a.Id!=0&&a.Construction==0&&a.Recipe!=""))
     CampaignEngine.Add(durations,a.Status,.25m);
    if(spec.Item2=="integrated"&&!small&&policy.E.State.Tech==1){File.WriteAllText(Path.Combine(folder,"scene-small.json"),CampaignCodec.Encode(policy.E.State));small=true;}
    if(spec.Item2=="integrated"&&!medium&&policy.E.State.Tech==5){File.WriteAllText(Path.Combine(folder,"scene-medium.json"),CampaignCodec.Encode(policy.E.State));medium=true;}
    if(i%2400==0)Conservation(policy.E);
    if(policy.E.State.Phase==6)break;
   }
   if(policy.Checkpoint!=null)File.WriteAllText(Path.Combine(folder,spec.Item2+"-pre-takeover.json"),policy.Checkpoint);
   var s=policy.E.State;Conservation(policy.E);File.WriteAllText(Path.Combine(folder,spec.Item2+"-campaign.json"),CampaignCodec.Encode(s));
   string times=string.Join("/",s.ChapterTicks.Select(t=>(t/4).ToString()));string stopped=string.Join("/",s.Assets.GroupBy(a=>a.Status).Select(g=>g.Key+":"+g.Count()));
   report.Add(string.Join(",",spec.Item1,spec.Item2,s.Ticks/4,s.Tech,s.Phase,s.Assets.Count,s.Cash,policy.Actions,crisis,times,stopped));
   foreach(var duration in durations.OrderBy(x=>x.Key))losses.Add(spec.Item1+","+spec.Item2+","+duration.Key+","+duration.Value.ToString(System.Globalization.CultureInfo.InvariantCulture));
   Console.WriteLine("CAMPAIGN seed="+spec.Item1+" policy="+spec.Item2+" time="+TimeSpan.FromSeconds(s.Ticks/4)+" era="+s.Tech+" phase="+s.Phase+" cash="+s.Cash+" chapters="+times+" wall="+watch.Elapsed);
   Console.WriteLine("  "+stopped+"; next="+policy.E.ResearchNeeds(false));
   Check(s.Phase==6); // Reaching the twelve-hour limit is a failed/deadlocked policy.
   if(s.Phase==6){decimal clips=CampaignEngine.Get(s.Produced,"clips");for(int n=0;n<3600*4;n++)policy.E.Tick();Conservation(policy.E);Console.WriteLine("  continuation: people="+s.Workers.Count(w=>!w.Retired)+" clip delta="+(CampaignEngine.Get(s.Produced,"clips")-clips)+" ready="+policy.E.AutonomousReady+" cash="+s.Cash);Check(s.Workers.All(w=>w.Retired));Check(CampaignEngine.Get(s.Produced,"clips")>clips);Check(policy.E.AutonomousReady);Console.WriteLine("  one hour after ending: clips="+(CampaignEngine.Get(s.Produced,"clips")-clips)+" cash="+s.Cash+" live robotic repair="+policy.E.AutonomousReady);}
  }
  File.WriteAllLines(Path.Combine(folder,"campaign-runs.csv"),report);
  File.WriteAllLines(Path.Combine(folder,"campaign-losses.csv"),losses);
 }
 sealed class FactoryPolicy
 {
  public readonly CampaignEngine E;readonly string policy;public int Actions;public string Checkpoint;public bool UsePlans;public int EraLimit=8;
  public FactoryPolicy(uint seed,string policy){E=new CampaignEngine(CampaignState.New(seed));this.policy=policy;}
  public FactoryPolicy(CampaignState start,string policy){E=new CampaignEngine(start);this.policy=policy;}
  CampaignState S=>E.State;
  bool C(CommandKind kind,int target=0,string key="",decimal amount=1,int other=0){var result=E.Execute(new Command{Kind=kind,Target=target,Key=key,Amount=amount,Other=other});if(result.Ok)Actions++;return result.Ok;}
  Asset Find(string kind)=>S.Assets.FirstOrDefault(a=>a.Kind==kind);
  bool Ready(Asset a)=>a!=null&&a.Construction==0;
  decimal Inbound(Asset a,string id)=>S.Shipments.Where(s=>s.To==a.Id&&s.Item==id).Sum(s=>s.Amount);
  void Supply(Asset a,string id,decimal target,decimal reserve=15)
  {
   decimal q=Math.Max(0,target-CampaignEngine.Get(a.Stock,id)-Inbound(a,id));var item=Content.Item[id];
   q=Math.Min(q,Math.Max(0,E.Free(a))/item.Mass);if(item.Unit=="pc")q=Math.Floor(q);
   if(q>=Math.Min(target/2,1)&&item.Buy>0&&S.Cash-q*item.Buy>=reserve)C(CommandKind.Buy,a.Id,id,q);
  }
  int Plot(int width){for(int i=1;i<60;i++)if(i%10+width<=10&&!S.Assets.Any(a=>a.Site/10==i/10&&a.Site<i+width&&a.Site+Content.Building[a.Kind].Width>i))return i;return -1;}
  Asset Build(string kind,bool extra=false)
  {
   var existing=Find(kind);if(existing!=null&&!extra)return existing;var b=Content.Building[kind];if(S.Tech<b.Tech||S.Assets.Any(a=>a.Construction>0))return null;
   int plot=Plot(b.Width);if(plot<0)return null;
   var stores=S.Assets.Where(a=>(a.Kind=="plot"||a.Kind=="warehouse")&&Ready(a)&&a.Road).OrderByDescending(a=>Content.Building[a.Kind].Capacity).ToArray();
   var store=stores.FirstOrDefault(a=>Content.Building[a.Kind].Capacity>=b.Material+10);
   if(store==null){if(kind!="warehouse")Build("warehouse");return null;}
   decimal missing=Math.Max(0,b.Material-CampaignEngine.Get(store.Stock,b.MaterialId)-Inbound(store,b.MaterialId));
   if(CampaignEngine.Get(store.Stock,b.MaterialId)<b.Material){if(S.Cash>=b.Cost+missing*Content.Item[b.MaterialId].Buy+15&&b.MaterialId!="scrap")Supply(store,b.MaterialId,b.Material,b.Cost+15);return null;}
   if(S.Cash<b.Cost+8)return null;
   if(C(CommandKind.Build,key:kind,other:plot))return S.Assets.Last();return null;
  }
  void Recruit(string role,Asset at=null)
  {
   if(Content.Role[role].Tech>S.Tech)return;
   if(at!=null&&E.Staffed(at,role))return;
   if(at!=null&&S.Workers.Any(w=>w.Role==role&&w.Assignment==at.Id&&!w.Retired&&w.Commute>0&&w.Fatigue<80))return;
   var free=S.Workers.FirstOrDefault(w=>w.Role==role&&w.Assignment==-1&&w.Arrival==0&&!w.Retired&&w.Fatigue<50&&!S.Maintenance.Any(m=>m.Worker==w.Id&&m.Status=="working"));
   if(free!=null){if(at!=null)C(CommandKind.Assign,at.Id,other:free.Id);return;}
   if(S.Workers.Any(w=>w.Role==role&&(w.Arrival>0||(w.Assignment==-1&&w.Fatigue>=50))))return;
   if(at==null&&S.Workers.Any(w=>w.Role==role&&!w.Retired))return;
   if(S.Workers.Count>=E.Housing){Build(S.Tech==0?"shelter":"housing",true);return;}
   if(S.Cash>=Content.Role[role].Hire+12)C(CommandKind.Hire,key:role);
  }
  void Operate(Asset a,string recipe)
  {
   if(!Ready(a))return;var r=Content.Recipe[recipe];Recruit(r.Role,a);if(r.KW>0&&!a.Power)C(CommandKind.Power,a.Id);
   if(UsePlans){
    if(a.Pending!=""&&a.Recipe!=recipe)return;
    if(a.Recipe!=recipe)C(CommandKind.Queue,a.Id,recipe,1);
    bool retain=policy=="precision"&&(recipe=="hooks"||recipe=="screws")||policy=="integrated"&&new[]{"mine","prepare","reduce","steel","cast","rod","wire"}.Contains(recipe);
    if(E.PlanFor(a.Id)?.Enabled!=true||E.PlanFor(a.Id)?.Recipe!=recipe)C(CommandKind.Plan,a.Id,recipe,5,retain?1:2);
    if(E.PlanFor(a.Id).Budget<Math.Min(100,r.Input.Sum(x=>Content.Item[x.Key].Buy*x.Value)*2))C(CommandKind.PlanBudget,a.Id);
    return;
   }
   foreach(var input in r.Input)Supply(a,input.Key,input.Value*4);
   if(a.Pending==""&&(a.Queue==0||a.Recipe!=recipe))C(CommandKind.Queue,a.Id,recipe,1);
  }
  public void Decide()
  {
   if(S.Phase>=4)return;
   if(UsePlans){
    CampaignGuide.Visit(S,CampaignGuide.NewTab(S));
    foreach(var offer in CommerceCatalog.Offers.Where(E.OfferAvailable)){
     var store=S.Assets.FirstOrDefault(a=>a.Road&&!a.Isolated&&CampaignEngine.Get(a.Stock,offer.Product)>=offer.Quantity&&CampaignEngine.Quality(a,offer.Product)>=offer.Quality);
     if(store!=null&&C(CommandKind.AcceptOrder,key:offer.Id))C(CommandKind.FulfillOrder,store.Id,offer.Id);
    }
   }
   foreach(var a in S.Assets.ToArray()){
    if(!a.Road)C(CommandKind.Connect,a.Id);
    foreach(string waste in new[]{"tailings","slag"})if(CampaignEngine.Get(a.Stock,waste)>20)C(CommandKind.DisposeWaste,a.Id,waste,20);
    foreach(var item in Content.Items.Where(i=>i.Sell>0&&new[]{"clips","staples","nails","hooks","washers","screws","girder","cabinet","assembly","robot"}.Contains(i.Id))){decimal qty=Math.Min(CampaignEngine.Get(a.Stock,item.Id),Math.Max(0,E.MarketDemand(item)-CampaignEngine.Get(S.MarketSold,item.Id)));if(S.Tech==8&&(item.Id=="robot"||item.Id=="assembly"))continue;if(UsePlans&&(S.Plans.Any(p=>p.Enabled&&p.Sell&&Content.Recipe[p.Recipe].Output.ContainsKey(item.Id))||policy=="precision"&&(item.Id=="hooks"||item.Id=="screws")))continue;if(qty>0)C(CommandKind.Sell,a.Id,item.Id,Math.Min(500,qty));}
    if(a.Id==0||a.Kind=="warehouse")foreach(string raw in new[]{"ore","concentrate","iron","rod"}){decimal excess=CampaignEngine.Get(a.Stock,raw)-60;if(excess>0)C(CommandKind.Sell,a.Id,raw,Math.Min(20,excess));}
    decimal scrap=CampaignEngine.Get(a.Stock,"scrap");if(scrap>(S.Tech==0?12:UsePlans?5:0))C(CommandKind.Sell,a.Id,"scrap",Math.Min(20,scrap-(S.Tech==0?12:0)));
    if(Ready(a)&&(a.Fault!=""||a.Condition<55)&&S.Tech>=2&&!S.Maintenance.Any(m=>m.AssetId==a.Id&&m.Status!="done"))C(CommandKind.Repair,a.Id,a.Fault!=""?"corrective":"preventive");
   }
   foreach(var m in S.Maintenance.Where(m=>m.Status=="queued").ToArray()){Recruit(m.Trade);Supply(E.Find(m.AssetId),m.Part,1,0);}
   foreach(var w in S.Workers.Where(w=>w.Assignment>=0&&w.Fatigue>80).ToArray())C(CommandKind.Assign,-1,other:w.Id);
   if(E.Depot.Pending==""&&(E.Depot.Queue==0||E.Depot.Status=="input"))C(CommandKind.Work,key:CampaignEngine.Get(E.Depot.Stock,"wire")>.6m&&S.Tech==0?"handclips":S.Tech>=1?"contract":"recover",amount:5);
   var bench=Build("bench");if(Ready(bench)) { if(UsePlans&&policy=="precision"&&S.Tech>=1){if(!bench.InspectQuality)C(CommandKind.InspectQuality,bench.Id);Operate(bench,"hooks");}else Operate(bench,"clips"); }
   if(S.Tech==0){if(E.CanResearch)C(CommandKind.Research);return;}
   Build("warehouse");
   var shop=Build("workshop");if(Ready(shop))Operate(shop,CampaignEngine.Get(S.MarketSold,"staples")<E.MarketDemand(Content.Item["staples"])-500?"staples":"nails");
   if(policy=="import"&&S.Tech>=2&&S.Debt==0&&S.Cash<200&&S.Income<1500)C(CommandKind.Investor);
   if(S.Tech>=2){var generator=Build("generator");if(Ready(generator)){Recruit("electrician",generator);Supply(generator,"fuel",8);}if(UsePlans)Build("maintenance");if(policy=="integrated")Upstream();}
   double designLoad=S.Assets.Where(a=>a.Recipe!=""&&Content.Recipe.ContainsKey(a.Recipe)).Sum(a=>Content.Recipe[a.Recipe].KW);
   if(S.Tech>=3&&S.Assets.Count(a=>a.Kind=="generator")<Math.Max(S.Tech>=5?2:1,(int)Math.Ceiling(designLoad/32))){var g=Build("generator",true);if(Ready(g)){Recruit("electrician",g);Supply(g,"fuel",8);}}
   foreach(var g in S.Assets.Where(a=>a.Kind=="generator"&&Ready(a)).ToArray()){Recruit("electrician",g);Supply(g,"fuel",8);}
   if(S.Tech<EraLimit){var goal=Content.Technologies[S.Tech];var installation=Build(goal.Installation);Recruit(goal.Role);string recipe=goal.Product=="wire"?"wire":goal.Product;var r=Content.Recipes.FirstOrDefault(r=>r.Id==recipe&&r.Machine!="plot");if(r!=null){var machine=Build(r.Machine);if((CampaignEngine.Get(S.Produced,goal.Product)<goal.Quantity||S.Tech==2&&E.WireCommissioning<3)&&Ready(machine)){if(machine.Priority!=2)C(CommandKind.Priority,machine.Id);Operate(machine,r.Id);}}if(E.CanResearch)C(CommandKind.Research);}
   // Commissioning and customer work share a lathe. Finish the parts proof
   // before resuming screws, instead of cancelling its setup every second.
   bool partsProof=S.Tech<EraLimit&&Content.Technologies[S.Tech].Product=="parts"&&CampaignEngine.Get(S.Produced,"parts")<Content.Technologies[S.Tech].Quantity;
   if(UsePlans&&policy=="precision"&&S.Tech>=3&&!partsProof){var lathe=Build("lathe");if(Ready(lathe)){if(!lathe.InspectQuality)C(CommandKind.InspectQuality,lathe.Id);Operate(lathe,"screws");}}
   if(S.Tech>=8)PrepareAutonomy();
  }
  void Upstream()
  {
   if(S.Tech<3)return;
   foreach(var pair in new[]{("mine","mine"),("crusher","prepare"),("smelter","reduce"),("steelworks","steel"),("caster","cast"),("mill","rod"),("drawing","wire")}){var a=Build(pair.Item1);if(Ready(a)){var recipe=Content.Recipe[pair.Item2];string product=recipe.Output.First().Key;decimal stock=S.Assets.Sum(x=>CampaignEngine.Get(x.Stock,product));decimal limit=product=="stock"?150:product=="wire"?20:45;bool stop=stock>=limit;if(a.Stopped!=stop)C(CommandKind.Stop,a.Id);if(!stop)Operate(a,pair.Item2);}else break;}
  }
  void PrepareAutonomy()
  {
   var center=Build("compute");var maintenance=Build("maintenance");if(!Ready(center)||!Ready(maintenance))return;
   if(S.Assets.Count(a=>a.Kind=="generator")<2){Build("generator",true);return;}
   var required=S.Assets.Where(a=>a.Kind=="generator").Take(2).Concat(new[]{Find("bench"),center,maintenance}).ToArray();
   foreach(var a in required){
    if(!a.Power)C(CommandKind.Power,a.Id);
    if(!a.Robotic){Supply(a,"robot",1);if(CampaignEngine.Get(a.Stock,"robot")>=1)C(CommandKind.Automate,a.Id);}
   }
   Supply(E.Depot,"fuel",12);Supply(E.Depot,"parts",6);Supply(E.Depot,"bearing",3);
   // Complete the paid commissioning work before handing purchasing to the scheduler.
   // Delegating an unstaffed, uncommissioned city used to spend the conversion budget
   // filling idle lines and prevent the policy from buying its first robot.
   if(required.All(a=>a.Robotic)&&S.Delegated<3)C(CommandKind.Delegate);
   if(S.Phase>=3&&E.AutonomousReady){Checkpoint=CampaignCodec.Encode(S);S.CheckpointReady=true;C(CommandKind.Commit);}
  }
 }
}
