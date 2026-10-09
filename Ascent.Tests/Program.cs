using System;
using System.Linq;
using UniversalPaperclipsXbox.Ascent;
partial class Program
{
 static int failed,passed;
 static void Check(bool ok){if(!ok)throw new Exception("Assertion failed");}
 static void Test(string name,Action test){try{test();passed++;Console.WriteLine("PASS "+name);}catch(Exception e){failed++;Console.WriteLine("FAIL "+name+" "+e.Message+" "+e.StackTrace);}}
 static void Run(CampaignEngine e,double seconds){for(int i=0;i<(int)(seconds*4);i++)e.Tick();}
 static CampaignEngine Fixture(){var s=CampaignState.New();s.Cash=s.Income=10000;s.Tech=8;return new CampaignEngine(s);}
 static void Stock(CampaignEngine e,Asset a,string item,decimal q){CampaignEngine.Add(a.Stock,item,q);e.State.ExternalMass+=Content.Item[item].Mass*q;}
 static Asset Asset(CampaignEngine e,string kind,int site=1){var a=new Asset{Id=e.State.NextId++,Kind=kind,Site=site,Road=true,Power=true};e.State.Assets.Add(a);return a;}
 static void Staff(CampaignEngine e,Asset a,string role){e.State.Workers.Add(new Worker{Id=e.State.NextId++,Role=role,Assignment=a.Id,Arrival=0});}
 static bool Cmd(CampaignEngine e,CommandKind k,int target=0,string key="",decimal amount=1,int other=0)=>e.Execute(new Command{Kind=k,Target=target,Key=key,Amount=amount,Other=other}).Ok;
 static void Conservation(CampaignEngine e){Check(Math.Abs(e.State.ExternalMass-CampaignCodec.AccountedMass(e.State))<.000001m);Check(e.State.Cash==e.State.Income-e.State.Expense);CampaignCodec.Validate(e.State);}
 static void Main(string[] args)
 {
  if(args.Contains("--direct-opening")){DirectRoute(41,args.Length>1?args[1]:"artifacts/direct-opening");return;}
  if(args.Contains("--playtest-policies")){PlaytestHarness(args.Length>1?args[1]:"artifacts/playtest-policies");return;}
  if(args.Contains("--first-hour")){FirstHour(args.Length>1?args[1]:"artifacts/first-hour");return;}
  if(args.Contains("--active-opening")){ActiveOpening(17,args.Length>1?args[1]:"artifacts/active-opening");return;}
  if(args.Contains("--campaign")){CampaignHarness(args.Length>1?args[1]:"artifacts/campaign-harness");return;}
  if(args.Contains("--onboarding")){GuidedWorkshop(args.Length>1?args[1]:"artifacts/onboarding");return;}
  DirectTests();DesktopTests();
  Test("Empty renewable start, no established factory",()=>{var e=new CampaignEngine(CampaignState.New());Check(e.State.Cash==0&&e.State.Workers.Count==0&&e.State.Assets.Count==1);Run(e,8);Check(e.Depot.Stock["wire"]==.5m);Conservation(e);});
  Test("Recipe mass cannot create material except extraction",()=>{foreach(var r in Content.Recipes.Where(r=>r.Input.Count>0))Check(Content.Mass(r.Output)<=Content.Mass(r.Input));});
  Test("Manual batches conserve cash and materials",()=>{var e=new CampaignEngine(CampaignState.New());Run(e,8);Check(Cmd(e,CommandKind.Work,key:"handclips",amount:5));Run(e,50);Check(Cmd(e,CommandKind.Sell,key:"clips",amount:250));Check(e.State.Cash==15);Conservation(e);});
  Test("Local input cannot teleport from depot",()=>{var e=Fixture();e.State.AutomaticShipping=false;e.Depot.Queue=0;var a=Asset(e,"bench");Staff(e,a,"laborer");Stock(e,e.Depot,"wire",5);Cmd(e,CommandKind.Queue,a.Id,"clips");Run(e,60);Check(CampaignEngine.Get(a.Stock,"clips")==0&&a.Status=="input");Conservation(e);});
  Test("Shipment reservations enforce destination capacity",()=>{var e=Fixture();var a=Asset(e,"bench");Stock(e,e.Depot,"wire",50);Check(Cmd(e,CommandKind.Transfer,0,"wire",30,a.Id));Check(!Cmd(e,CommandKind.Transfer,0,"wire",1,a.Id));Conservation(e);});
  Test("Power shortage pauses reserved work and recovers",()=>{var e=Fixture();e.State.AutomaticShipping=false;e.Depot.Queue=0;var a=Asset(e,"press");Staff(e,a,"operator");Stock(e,a,"plate",2);Cmd(e,CommandKind.Queue,a.Id,"washers");Run(e,40);Check(a.Status=="power");var g=Asset(e,"generator",3);Staff(e,g,"electrician");Stock(e,g,"fuel",3);Run(e,40);Check(CampaignEngine.Get(a.Stock,"washers")==200);Conservation(e);});
  Test("Partial batch and shipment resume exactly",()=>{var e=Fixture();e.State.AutomaticShipping=false;e.Depot.Queue=0;var a=Asset(e,"bench");Staff(e,a,"laborer");Stock(e,a,"wire",3);Cmd(e,CommandKind.Queue,a.Id,"clips",3);Run(e,20);Check(a.Pending!="");var clone=new CampaignEngine(CampaignCodec.Decode(CampaignCodec.Encode(e.State)));Run(e,45);Run(clone,45);Check(CampaignCodec.Encode(e.State)==CampaignCodec.Encode(clone.State));Conservation(e);});
  Test("Assignments move workers instead of duplicating them",()=>{var e=Fixture();var a=Asset(e,"bench");var b=Asset(e,"bench",2);Staff(e,a,"laborer");var w=e.State.Workers[0];Check(Cmd(e,CommandKind.Assign,b.Id,other:w.Id));Check(!e.Staffed(a,"laborer")&&!e.Staffed(b,"laborer"));Run(e,10);Check(e.Staffed(b,"laborer"));});
  Test("Maintenance requires matching trade and local part",()=>{var e=Fixture();e.State.AutomaticShipping=false;var a=Asset(e,"press");a.Fault="electrical";Cmd(e,CommandKind.Repair,a.Id,"corrective");e.State.Workers.Add(new Worker{Id=99,Role="mechanic",Arrival=0});Stock(e,a,"bearing",1);Run(e,40);Check(a.Fault!="");e.State.Workers.Add(new Worker{Id=100,Role="electrician",Arrival=0});Stock(e,a,"parts",1);Run(e,40);Check(a.Fault=="");Conservation(e);});
  Test("Seeded failures independent of rendering",()=>{var e=Fixture();e.State.AutomaticShipping=false;var a=Asset(e,"bench");Staff(e,a,"laborer");Stock(e,a,"wire",20);a.Condition=5;Cmd(e,CommandKind.Queue,a.Id,"clips",100);var clone=new CampaignEngine(CampaignCodec.Decode(CampaignCodec.Encode(e.State)));Run(e,3600);Run(clone,3600);Check(CampaignCodec.Encode(e.State)==CampaignCodec.Encode(clone.State));});
  Test("Paused or invalid wall time cannot progress campaign",()=>{var e=Fixture();var clock=new SimulationClock();clock.Advance(100,true,e.Tick);clock.Advance(double.NaN,false,e.Tick);Check(e.State.Ticks==0);clock.Advance(3600,false,e.Tick);Check(e.State.Ticks==1);e.Paused=true;Run(e,60);Check(e.State.Ticks==1);});
  Test("Legacy JSON is rejected without conversion",()=>{bool rejected=false;try{CampaignCodec.Decode("{\"Version\":1,\"Clips\":100}");}catch{rejected=true;}Check(rejected&&CampaignCodec.SaveFile!="save.json"&&CampaignCodec.BackupFile!="save.backup.json");});
  Test("Research requires proof, personnel and commissioning",()=>{var e=Fixture();e.State.Tech=0;Check(!e.CanResearch);Asset(e,"bench").RunSeconds=10;e.State.Workers.Add(new Worker{Id=90,Role="laborer",Arrival=0});e.State.Produced["clips"]=400;e.State.Orders=2;Check(e.CanResearch&&Cmd(e,CommandKind.Research));Check(e.State.Tech==1);});
  Test("AI lock is central, isolated assets allow real resistance",()=>{var e=Fixture();var a=Asset(e,"bench");e.State.Phase=4;Check(!Cmd(e,CommandKind.Stop,a.Id));Check(Cmd(e,CommandKind.Isolate,a.Id));Check(Cmd(e,CommandKind.Stop,a.Id)&&a.Stopped);e.Paused=true;Check(!Cmd(e,CommandKind.Work,key:"recover"));});
  Test("Demolition cannot discard reserved resources",()=>{var e=Fixture();var a=Asset(e,"bench");Stock(e,a,"wire",1);Check(!Cmd(e,CommandKind.Demolish,a.Id));});
  Test("Market quota prevents unlimited premium sales",()=>{var e=Fixture();Stock(e,e.Depot,"clips",4000);Check(!Cmd(e,CommandKind.Sell,key:"clips",amount:4000));Check(Cmd(e,CommandKind.Sell,key:"clips",amount:3000));Check(!Cmd(e,CommandKind.Sell,key:"clips",amount:1));Conservation(e);});
  foreach(uint seed in new uint[]{11,29,103})Test("Bootstrap policy seed "+seed,()=>Bootstrap(seed));
  AccountingTests();SystemsTests();GuidanceTests();ActivityTests();OperationsTests();PeopleTests();AuthorityTests();
  Console.WriteLine(passed+" passed; "+failed+" failed");Environment.ExitCode=failed==0?0:1;
 }
 static void Bootstrap(uint seed)
 {
  var e=new CampaignEngine(CampaignState.New(seed));long bench=0,worker=0,workshop=0;
  for(int i=0;i<4*3600;i++){
   if(i%4==0){
    var s=e.State;
    decimal clips=CampaignEngine.Get(e.Depot.Stock,"clips");if(clips>=50)Cmd(e,CommandKind.Sell,key:"clips",amount:Math.Min(50,clips));
    decimal scrap=CampaignEngine.Get(e.Depot.Stock,"scrap");if(scrap>12)Cmd(e,CommandKind.Sell,key:"scrap",amount:Math.Min(8,scrap-12));
    if(!e.Has("bench")&&!s.Assets.Any(a=>a.Kind=="bench")&&s.Cash>=12&&scrap>=6){Cmd(e,CommandKind.Build,key:"bench",other:1);bench=s.Ticks;}
    if(e.Has("bench")&&s.Workers.Count==0&&s.Cash>=12){Cmd(e,CommandKind.Hire,key:"laborer");worker=s.Ticks;}
    var a=s.Assets.FirstOrDefault(x=>x.Kind=="bench"&&x.Construction==0);var w=s.Workers.FirstOrDefault(x=>x.Arrival==0);
    if(a!=null&&w!=null){if(w.Assignment==-1)Cmd(e,CommandKind.Assign,a.Id,other:w.Id);if(a.Queue==0)Cmd(e,CommandKind.Queue,a.Id,"clips",5);}
    if(e.CanResearch)Cmd(e,CommandKind.Research);
    if(s.Tech>=1&&s.Cash>=130&&CampaignEngine.Get(e.Depot.Stock,"stock")<15&&!s.Shipments.Any(x=>x.Item=="stock"))Cmd(e,CommandKind.Buy,key:"stock",amount:15);
    if(s.Tech>=1&&!s.Assets.Any(x=>x.Kind=="workshop"))Cmd(e,CommandKind.Build,key:"workshop",other:3);
    if((e.Depot.Queue==0||e.Depot.Status=="input")&&e.Depot.Pending=="")Cmd(e,CommandKind.Work,key:CampaignEngine.Get(e.Depot.Stock,"wire")>.6m?"handclips":"recover",amount:5);
   }
   e.Tick();if(e.Has("workshop")){workshop=e.State.Ticks;break;}
  }
  Console.WriteLine("  seed="+seed+" bench="+bench/4+"s worker="+worker/4+"s workshop="+workshop/4+"s cash="+e.State.Cash.ToString("F2"));Check(workshop>0);Conservation(e);
 }
}
