using System;
using System.Linq;
using System.IO;
using UniversalPaperclipsXbox.Ascent;
partial class Program
{
 static bool Direct(CampaignEngine e,string key)=>Cmd(e,CommandKind.Tactile,key:key);
 static CampaignEngine DirectStart()=>new CampaignEngine(CampaignState.NewDirect(41));
 static void DirectTests()
 {
  Test("Every manual press produces immediately, with no elapsed time",()=>{
   var e=DirectStart();for(int n=0;n<1000;n++)Check(Direct(e,"clip"));
   Check(e.State.Ticks==0&&e.ReadyClips==1000&&e.WireClips==0&&e.Depot.Pending==""&&!Direct(e,"clip"));Conservation(e);
  });
  Test("Retail sales and wire purchase exchange actual stock and cash immediately",()=>{
   var e=DirectStart();for(int n=0;n<100;n++)Direct(e,"clip");Run(e,13);
   Check(e.ReadyClips==0&&e.State.Cash==6);Check(Direct(e,"spool"));Check(e.State.Cash==2&&e.WireClips==1900&&e.State.Shipments.Count==0);Check(!Direct(e,"spool"));Conservation(e);
  });
  Test("Counter machines consume local wire, stop when empty, and retain partial cycles",()=>{
   var e=DirectStart();for(int n=0;n<100;n++)Direct(e,"clip");Run(e,13);Check(Direct(e,"clipper"));e.State.AutoRetail=false;
   Run(e,.75);Check(e.ReadyClips==0);var copy=new CampaignEngine(CampaignCodec.Decode(CampaignCodec.Encode(e.State)));
   Run(e,1.25);Run(copy,1.25);Check(e.ReadyClips==2&&CampaignCodec.Encode(e.State)==CampaignCodec.Encode(copy.State));
   e.Paused=true;string paused=CampaignCodec.Encode(e.State);Run(e,60);Check(!Direct(e,"clip")&&paused==CampaignCodec.Encode(e.State));e.Paused=false;
   while(e.WireClips>0)Direct(e,"clip");decimal made=e.ReadyClips;Run(e,60);Check(e.ReadyClips==made&&e.Depot.Status=="input");Conservation(e);
  });
  Test("Wire storage reservations and bounded retail demand still apply",()=>{
   var e=DirectStart();for(int n=0;n<1000;n++)Direct(e,"clip");Run(e,125);
   while(Direct(e,"spool")){}Conservation(e);Check(e.State.Cash>=0);
   e.State.AutoRetail=false;for(int n=0;n<4000;n++)Direct(e,"clip");e.State.AutoRetail=true;Run(e,299-e.State.Ticks/4);Check(CampaignEngine.Get(e.State.MarketSold,"clips")<=3000);Conservation(e);
  });
  Test("Emergency wire credit is explicit, bounded, repayable and cannot create a refund profit",()=>{
   var e=DirectStart();Check(!Direct(e,"credit-wire"));for(int n=0;n<1000;n++)Direct(e,"clip");Run(e,125);
   // A deliberately poor capital decision can use up cash, but not strand the player.
   Check(Cmd(e,CommandKind.InvestTreasury,amount:e.State.Cash));Check(e.WireCredit&&Direct(e,"credit-wire"));Check(e.State.Debt==4&&e.WireClips==1000&&!Direct(e,"credit-wire"));
   for(int n=0;n<100;n++)Direct(e,"clip");Run(e,13);Check(Direct(e,"repay")&&e.State.Debt==0);Conservation(e);
  });
  Test("Old campaigns keep their original work and economy, direct flags are opt-in",()=>{
   var old=CampaignState.New();string json=CampaignCodec.Encode(old);var restored=CampaignCodec.Decode(json);Check(!restored.Tactile&&!restored.AutoRetail&&restored.Clippers==0);
   var e=new CampaignEngine(restored);Check(!Direct(e,"clip")&&!Direct(e,"spool"));Run(e,8);Check(e.WireClips==250);Conservation(e);
  });
  Test("Replacing an operator preserves the existing plan and reserved recipe",()=>{
   var e=DirectRoute(17);var shop=e.FirstWorkshop;Asset(e,"housing",5);
   var old=e.State.Workers.First(w=>w.Assignment==shop.Id);Check(Cmd(e,CommandKind.Assign,-1,other:old.Id));
   var plan=e.PlanFor(shop.Id);plan.Enabled=false;string recipe=shop.Recipe;int queued=shop.Queue;
   // Earn enough from existing appliances without creating cash.
   Run(e,100);Check(Direct(e,"operator"));Check(e.State.Plans.Count==1&&ReferenceEquals(plan,e.PlanFor(shop.Id))&&!plan.Enabled&&shop.Recipe==recipe&&shop.Queue==queued);Conservation(e);
  });
  foreach(uint seed in new uint[]{11,29,103})Test("Direct route reaches workshop, assigned paid operator and electrification: "+seed,()=>DirectRoute(seed));
 }
 static CampaignEngine DirectRoute(uint seed,string output=null)
 {
  var e=new CampaignEngine(CampaignState.NewDirect(seed));int clicks=0;long autoAt=0,shopAt=0,hireAt=0;
  if(output!=null){Directory.CreateDirectory(output);File.WriteAllText(Path.Combine(output,"direct-start.json"),CampaignCodec.Encode(e.State));}
  for(int i=0;i<4*2400&&e.State.Tech<2;i++){
   if(i%2==0&&i<240){if(Direct(e,"clip"))clicks++;} // Personal work only during the first minute.
   if(i%4==0){
    if(e.WireClips<100&&e.State.Cash>=4)Direct(e,"spool");
    if(e.State.Clippers<4&&e.State.Cash>=e.ClipperPrice+(e.WireClips<100?4:0)){Check(Direct(e,"clipper"));if(autoAt==0){autoAt=e.State.Ticks;if(output!=null)File.WriteAllText(Path.Combine(output,"direct-auto.json"),CampaignCodec.Encode(e.State));}}
    if(e.WorkshopDiscovered&&e.FirstWorkshop==null&&e.State.Cash>=CampaignEngine.WorkshopKitPrice+24){Check(Direct(e,"workshop"));shopAt=e.State.Ticks;}
    if(e.FirstWorkshop?.Construction==0&&e.State.Workers.Count==0&&e.State.Cash>=24){Check(Direct(e,"operator"));hireAt=e.State.Ticks;Check(e.State.Workers.Single().Assignment==e.FirstWorkshop.Id);Check(!Direct(e,"operator"));Check(CampaignGuide.Tabs(e.State).Contains(1));Check(CampaignMenus.Rows(e,1,e.FirstWorkshop.Id).Any(r=>r.Command?.Kind==CommandKind.Stop));}
    if(e.FirstWorkshop?.RunSeconds>0&&!e.State.Workers.Any(w=>w.Role=="engineer")&&e.State.Cash>=44)Check(Direct(e,"engineer"));
    if(e.State.Tech==1&&e.CanResearch&&e.State.Cash>=104)Check(Direct(e,"power"));
   }
   e.Tick();if(i%120==0)Conservation(e);
  }
  Console.WriteLine("DIRECT route tech="+e.State.Tech+" time="+e.State.Ticks/4+" cash="+e.State.Cash+" clips="+CampaignEngine.Get(e.State.Produced,"clips")+" staples="+CampaignEngine.Get(e.State.Produced,"staples")+" wages="+e.State.Books.Get("wages")+" status="+e.FirstWorkshop?.Status+" worked="+e.State.Workers.FirstOrDefault()?.WorkedSeconds);
  Check(e.State.Tech==2&&CampaignEngine.Get(e.State.Produced,"staples")>=500&&e.State.Workers.First().WorkedSeconds>0&&e.State.Books.Get("wages")>0);
  Check(e.State.Plans.Single().Enabled&&e.State.GuideStage>=7);Conservation(e);
  if(output!=null){File.WriteAllText(Path.Combine(output,"direct-workshop.json"),CampaignCodec.Encode(e.State));File.WriteAllText(Path.Combine(output,"route.txt"),"Seed "+seed+"; personal presses "+clicks+"; autoclipper "+autoAt/4+"s; workshop "+shopAt/4+"s; operator "+hireAt/4+"s; electricity "+e.State.Ticks/4+"s. Scripted policy, not human pacing evidence.\n");}
  return e;
 }
}
