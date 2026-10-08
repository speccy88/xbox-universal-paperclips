using System;
using System.Linq;
using UniversalPaperclipsXbox.Ascent;
partial class Program
{
 static void PeopleTests()
 {
  Test("Named workers record actual work, batches, skill and training wages",()=>{
   var e=Fixture();e.State.AutomaticShipping=false;e.Depot.Queue=0;var a=Asset(e,"bench");Check(Cmd(e,CommandKind.Hire,key:"laborer"));Run(e,15);var w=e.State.Workers.Single();Check(w.JoinedKnown&&w.Name!=""&&w.WorkedSeconds==0);
   Check(Cmd(e,CommandKind.Assign,a.Id,other:w.Id));Stock(e,a,"wire",1);Cmd(e,CommandKind.Queue,a.Id,"clips",1);Run(e,40);Check(w.Batches==1&&w.WorkedSeconds==18);double work=w.WorkedSeconds;Run(e,10);Check(w.WorkedSeconds==work);
   w.WorkedSeconds=1800;Check(CampaignEngine.Skill(w)==1);w.Education=2;Check(CampaignEngine.Skill(w)==2&&CampaignEngine.HourlyWage(w)==12.48m);Conservation(e);
  });
  Test("Shift coverage rests tired operators and waits for travel without double booking",()=>{
   var e=Fixture();e.Depot.Queue=0;var a=Asset(e,"bench");var b=Asset(e,"bench",2);Staff(e,a,"laborer");Staff(e,b,"laborer");var w=e.State.Workers.First();w.Fatigue=90;e.State.Workers.Add(new Worker{Id=e.State.NextId++,Role="laborer",Arrival=0});
   Check(Cmd(e,CommandKind.StaffPattern,key:"save"));Run(e,10);Check(w.Assignment==-1&&e.State.Rules.Staffing);Check(e.State.Workers.Last().Assignment==a.Id&&e.State.Workers.Last().Commute>0);Run(e,10);Check(e.Staffed(a,"laborer")&&e.Staffed(b,"laborer"));Conservation(e);
   Check(Cmd(e,CommandKind.Assign,-1,other:e.State.Workers.Last().Id));Check(!e.State.Rules.Staffing);
  });
  Test("Saving an empty shift rejects without destroying the existing preset",()=>{
   var e=Fixture();var a=Asset(e,"bench");Staff(e,a,"laborer");Cmd(e,CommandKind.StaffPattern,key:"save");Cmd(e,CommandKind.Assign,-1,other:e.State.Workers[0].Id);Check(!Cmd(e,CommandKind.StaffPattern,key:"save")&&e.State.Rules.Pattern.Count==1);
  });
  Test("Maintenance priorities reserve one trade for one job and consume real parts",()=>{
   var e=Fixture();e.State.AutomaticShipping=false;e.Depot.Queue=0;var a=Asset(e,"bench");var b=Asset(e,"bench",2);a.Fault=b.Fault="bearing";Stock(e,a,"bearing",1);Stock(e,b,"bearing",1);e.State.Workers.Add(new Worker{Id=e.State.NextId++,Role="mechanic",Arrival=0});
   Cmd(e,CommandKind.Repair,a.Id,"corrective");Cmd(e,CommandKind.Repair,b.Id,"corrective");var second=e.State.Maintenance.Last();Check(Cmd(e,CommandKind.RepairPriority,second.Id));Run(e,.25);Check(second.Status=="working"&&e.State.Maintenance.First().Status=="queued");Run(e,61);
   Check(a.Fault==""&&b.Fault==""&&e.State.Workers.Single().Repairs==2&&CampaignEngine.Get(a.Stock,"bearing")==0&&CampaignEngine.Get(b.Stock,"bearing")==0);Conservation(e);
  });
  Test("Preventive policy spends within its saved cap and does not invent mechanics",()=>{
   var e=Fixture();e.State.AutomaticShipping=false;e.Depot.Queue=0;var a=Asset(e,"bench");a.Condition=30;e.State.Rules.Maintenance=2;e.State.Rules.RepairBudget=0;Run(e,10);Check(e.State.Maintenance.Count==1&&e.State.Rules.RepairSpent==0);
   Cmd(e,CommandKind.MaintenancePolicy,key:"budget");Run(e,10);Check(e.State.Rules.RepairSpent==4&&e.State.Shipments.Any(s=>s.Item=="bearing"));Run(e,70);Check(a.Condition==30&&e.State.Maintenance[0].Status=="queued");
   e.State.Workers.Add(new Worker{Id=e.State.NextId++,Role="mechanic",Arrival=0});Run(e,35);Check(a.Condition==100&&e.State.Workers[0].Repairs==1);Conservation(e);
  });
  Test("Travel, policies and worker histories persist exactly with pause and resume",()=>{
   var e=Fixture();e.Depot.Queue=0;var a=Asset(e,"bench");Staff(e,a,"laborer");var b=Asset(e,"bench",5);Cmd(e,CommandKind.Assign,b.Id,other:e.State.Workers[0].Id);Cmd(e,CommandKind.StaffPattern,key:"save");Run(e,1);
   var copy=new CampaignEngine(CampaignCodec.Decode(CampaignCodec.Encode(e.State)));e.Paused=true;double commute=e.State.Workers[0].Commute;Run(e,100);Check(e.State.Workers[0].Commute==commute);e.Paused=false;Run(e,60);Run(copy,60);Check(CampaignCodec.Encode(e.State)==CampaignCodec.Encode(copy.State));Conservation(e);
  });
  Test("Old workforce gets a new record without fabricated tenure or labor",()=>{
   var e=Fixture();var a=Asset(e,"bench");Staff(e,a,"laborer");Run(e,40);string json=CampaignCodec.Encode(e.State).Replace("\"PeopleRevision\":1","\"PeopleRevision\":0");var copy=CampaignCodec.Decode(json);var w=copy.Workers.Single();
   Check(w.Name!=""&&!w.JoinedKnown&&w.RecordedSince==copy.Ticks&&w.WorkedSeconds==0&&copy.Rules.Pattern.Count==0&&!copy.Rules.Staffing);Conservation(new CampaignEngine(copy));
  });
  Test("Setback opens paid personal recovery and investment estimate cannot alter state",()=>{
   var e=new CampaignEngine(CampaignState.New());e.State.GuideStage=e.State.GuideSeen=3;Check(CampaignMenus.Rows(e,0,0).Any(r=>r.Command?.Kind==CommandKind.Work&&r.Command.Key=="contract"));
   string before=CampaignCodec.Encode(e.State);string quote=e.InvestmentPreview(Content.Building["workshop"],false);Check(quote.Contains("127.50")&&before==CampaignCodec.Encode(e.State));Cmd(e,CommandKind.Work,key:"contract");Run(e,28);Check(e.State.Cash>=2);Conservation(e);
  });
  Test("Operating policies lose fictional authority while real simulation pause remains",()=>{
   var e=Fixture();e.State.Phase=4;Check(!Cmd(e,CommandKind.StaffPattern,key:"save")&&!Cmd(e,CommandKind.MaintenancePolicy,key:"mode"));e.State.StrategicPause=true;long t=e.State.Ticks;Run(e,40);Check(t==e.State.Ticks);e.State.StrategicPause=false;
   e.State.Phase=6;e.Paused=true;Run(e,40);Check(t==e.State.Ticks);e.Paused=false;Run(e,1);Check(e.State.Ticks==t+4);
  });
 }
}
