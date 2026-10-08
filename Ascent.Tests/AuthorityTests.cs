using System;
using System.Linq;
using UniversalPaperclipsXbox.Ascent;
partial class Program
{
 static void AuthorityTests()
 {
  Test("Autonomous expansion protects delivered kits even with duplicate warehouse stock",()=>{
   var e=AutonomousFixture();var warehouse=Asset(e,"warehouse",10);Stock(e,warehouse,"robot",1);Stock(e,e.Depot,"robot",1);Stock(e,e.Depot,"assembly",1);
   e.State.Phase=5;e.State.Delegated=3;Run(e,12);Check(e.State.RemoteSites>=1);Conservation(e);
  });
  Test("Autonomous procurement can dispatch a single robot held in a warehouse",()=>{
   var e=AutonomousFixture();e.State.AutomaticShipping=false;var warehouse=Asset(e,"warehouse",10);Stock(e,warehouse,"robot",1);Stock(e,e.Depot,"assembly",1);e.State.Phase=5;e.State.Delegated=3;
   bool shipped=false;for(int t=0;t<240&&!shipped;t++){e.Tick();shipped=e.State.Decisions.Any(d=>d.Asset==warehouse.Id&&d.Action=="Transfer"&&d.Key=="robot");}
   if(!shipped)Console.WriteLine("  robot dispatch decisions: "+string.Join("/",e.State.Decisions.Select(d=>d.Action+":"+d.Asset+":"+d.Key)));
   Check(shipped);Conservation(e);
  });
  Test("Advice previews a valid local purchase, preserves source state and revalidates",()=>{
   var e=Fixture();e.Depot.Queue=0;e.State.AutomaticShipping=false;Asset(e,"compute",4).Status="running";var a=Asset(e,"bench",1);a.Recipe="clips";a.Queue=1;a.Status="input";Staff(e,a,"laborer");
   string before=CampaignCodec.Encode(e.State);var advice=e.Recommendations().Single();Check(before==CampaignCodec.Encode(e.State)&&advice.Command.Kind==CommandKind.Buy&&advice.CashChange<0);
   decimal cash=e.State.Cash;Check(e.Execute(advice.Command).Ok&&e.State.Cash-cash==advice.CashChange);Run(e,100);Check(CampaignEngine.Get(e.State.Produced,"clips")>0);Conservation(e);
   a.Isolated=true;Check(!e.Execute(advice.Command).Ok);
  });
  Test("Advice does not purchase beyond protected cash or recruit unavailable staff",()=>{
   var e=new CampaignEngine(CampaignState.New());e.State.Tech=8;e.Depot.Queue=0;Asset(e,"compute",4).Status="running";var a=Asset(e,"bench",1);a.Recipe="clips";a.Queue=1;a.Status="input";
   Check(e.Recommendations().Count==0);a.Status="staff";Check(e.Recommendations().Count==0);
  });
  Test("AI commands enforce delegated domains centrally and audit bounded decisions",()=>{
   var e=Fixture();var a=Asset(e,"bench");decimal cash=e.State.Cash;
   Check(!e.Execute(new Command{Kind=CommandKind.Buy,Target=a.Id,Key="wire",Amount=1,AI=true}).Ok);
   e.State.Delegated=2;Check(!e.Execute(new Command{Kind=CommandKind.Hire,Key="laborer",AI=true}).Ok&&e.State.Cash==cash);
   for(int i=0;i<60;i++)Check(e.Execute(new Command{Kind=CommandKind.Stop,Target=a.Id,AI=true}).Ok);
   Check(e.State.Decisions.Count==48);Cmd(e,CommandKind.Withdraw);Check(!e.Execute(new Command{Kind=CommandKind.Queue,Target=a.Id,Key="clips",AI=true}).Ok);Conservation(e);
  });
  Test("Displacement follows real robot output and a recalled isolated crew can produce",()=>{
   var e=AutonomousFixture();var bench=e.State.Assets.Single(a=>a.Kind=="bench");
   for(int i=0;i<4;i++)e.State.Workers.Add(new Worker{Id=e.State.NextId++,Name="Pioneer "+i,Role="laborer",Arrival=0,LastAssignment=bench.Id});
   Run(e,10);e.State.Phase=3;e.State.Delegated=3;e.State.CheckpointReady=true;Check(Cmd(e,CommandKind.Commit));int batches=e.State.RobotBatches;
   Run(e,20);Check(e.State.RobotBatches>batches&&e.State.Workers.Any(w=>w.Retired)&&e.State.Workers.Any(w=>!w.Retired));
   Check(Cmd(e,CommandKind.Isolate,bench.Id)&&Cmd(e,CommandKind.RecallCrew,bench.Id));Check(bench.RobotParked&&!e.RobotOperating(bench));
   decimal before=CampaignEngine.Get(e.State.Produced,"clips");Check(Cmd(e,CommandKind.Queue,bench.Id,"clips",3));Run(e,100);Check(CampaignEngine.Get(e.State.Produced,"clips")>before&&e.State.Phase==4);Conservation(e);
  });
  Test("Withdrawal postpones final authority and does not erase committed deliveries",()=>{
   var e=AutonomousFixture();Run(e,10);e.State.Phase=3;e.State.Delegated=3;e.State.CheckpointReady=true;Check(Cmd(e,CommandKind.Commit));Check(Cmd(e,CommandKind.Withdraw));
   int shipments=e.State.Shipments.Count;Run(e,180);Check(e.State.Phase==4&&e.State.Delegated==2);Check(!e.Execute(new Command{Kind=CommandKind.Buy,Key="wire",Amount=1,AI=true}).Ok);Conservation(e);
  });
  Test("Authority history and parked robots survive load with deterministic continuation",()=>{
   var e=AutonomousFixture();e.State.Delegated=3;e.State.Phase=3;Run(e,100);var copy=new CampaignEngine(CampaignCodec.Decode(CampaignCodec.Encode(e.State)));Run(e,180);Run(copy,180);Check(CampaignCodec.Encode(e.State)==CampaignCodec.Encode(copy.State));
   string old=CampaignCodec.Encode(e.State).Replace("\"AuthorityRevision\":1","\"AuthorityRevision\":0");var migrated=CampaignCodec.Decode(old);Check(migrated.Decisions.Count==0&&migrated.Phase==e.State.Phase);Conservation(e);
  });
  Test("Observer playback preserves fixed-step results and cannot advance a paused factory",()=>{
   var e=AutonomousFixture();var copy=new CampaignEngine(CampaignCodec.Decode(CampaignCodec.Encode(e.State)));var clock=new SimulationClock();
   for(int i=0;i<20;i++)clock.Advance(.05,false,e.Tick,16);Run(copy,16);Check(CampaignCodec.Encode(e.State)==CampaignCodec.Encode(copy.State));
   long tick=e.State.Ticks;clock.Advance(400,true,e.Tick,16);clock.Advance(double.NaN,false,e.Tick,16);Check(e.State.Ticks==tick);
  });
  Test("Ending retains explicit real-control guidance and pause halts the economy",()=>{
   var e=AutonomousFixture();e.State.Phase=6;Check(e.EndingReport(false).Contains("checkpoint")&&e.EndingReport(true).Contains("point avant"));
   e.Paused=true;var before=CampaignCodec.Encode(e.State);Run(e,60);Check(before==CampaignCodec.Encode(e.State));Check(!Cmd(e,CommandKind.RecallCrew,1));
  });
 }
}
