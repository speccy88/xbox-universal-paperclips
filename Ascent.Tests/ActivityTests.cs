using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UniversalPaperclipsXbox.Ascent;
partial class Program
{
 static void ActivityTests()
 {
  Test("Replan replaces unstarted work and preserves reserved batch, money and materials",()=>{
   var e=new CampaignEngine(CampaignState.New());Run(e,8);Cmd(e,CommandKind.Work,key:"handclips",amount:5);Run(e,3);
   var before=e.Depot.PendingOutputs["clips"];decimal mass=CampaignCodec.AccountedMass(e.State);
   Check(Cmd(e,CommandKind.Work,key:"recover",amount:5));Check(Cmd(e,CommandKind.Work,key:"recover",amount:5));
   Check(e.Depot.Pending=="handclips"&&e.Depot.Progress==3&&e.Depot.Queue==1&&e.Depot.PendingOutputs["clips"]==before&&CampaignCodec.AccountedMass(e.State)==mass);
   var restored=new CampaignEngine(CampaignCodec.Decode(CampaignCodec.Encode(e.State)));Run(e,7);Run(restored,7);
   Check(e.ReadyClips==50&&e.Depot.Recipe=="recover"&&e.Depot.Queue==5&&e.State.PlannedPersonal=="");Run(e,40);Run(restored,40);
   Check(e.ReadyClips==50&&CampaignEngine.Get(e.Depot.Stock,"wire")==2.9m&&CampaignCodec.Encode(e.State)==CampaignCodec.Encode(restored.State));Conservation(e);
  });
  Test("Subcontract switches only after earned labor time, including both directions",()=>{
   var e=new CampaignEngine(CampaignState.New());Run(e,4);Cmd(e,CommandKind.Work,key:"contract");Run(e,4);Check(e.State.Cash==0&&e.Depot.Pending==""&&e.Depot.Progress==0);
   Run(e,5);Cmd(e,CommandKind.Work,key:"handclips",amount:1);Run(e,14.75);Check(e.State.Cash==0&&e.ReadyClips==0);Run(e,.25);Check(e.State.Cash==2&&e.Depot.Recipe=="handclips");Run(e,10);Check(e.ReadyClips==50&&e.State.Cash==2);Conservation(e);
  });
  Test("Planning during construction never creates a second personal worker",()=>{
   var e=Fixture();Stock(e,e.Depot,"scrap",6);Check(Cmd(e,CommandKind.Build,key:"bench",other:1));Check(Cmd(e,CommandKind.Work,key:"recover",amount:1));Run(e,5);Check(e.Depot.Status=="building"&&CampaignEngine.Get(e.State.Produced,"wire")==0);Conservation(e);
  });
  Test("Dashboard uses completed output, shippable yard stock and actual net cash",()=>{
   var e=new CampaignEngine(CampaignState.New());Run(e,8);Cmd(e,CommandKind.Work,key:"handclips",amount:5);Run(e,9);Check(e.ClipsLastMinute==0&&e.ReadyClips==0);Run(e,1);Check(e.ClipsLastMinute==50&&e.ReadyClips==50);
   Check(Cmd(e,CommandKind.Sell,key:"clips",amount:50));Check(e.ReadyClips==0&&e.ClipsLastMinute==50&&e.CashLastMinute==3);
   Check(Cmd(e,CommandKind.Buy,key:"wire",amount:1));Check(e.State.Cash==1&&e.CashLastMinute==1);Conservation(e);
  });
  Test("Rolling figures expire exactly after 60 active seconds and survive pause and load",()=>{
   var e=new CampaignEngine(CampaignState.New());Run(e,8);Cmd(e,CommandKind.Work,key:"handclips",amount:1);Run(e,10);Cmd(e,CommandKind.Sell,key:"clips",amount:50);
   e.Paused=true;Run(e,10000);Check(e.ClipsLastMinute==50&&e.CashLastMinute==3);e.Paused=false;
   var copy=new CampaignEngine(CampaignCodec.Decode(CampaignCodec.Encode(e.State)));Run(e,59.75);Run(copy,59.75);Check(e.ClipsLastMinute==50&&e.CashLastMinute==3);Run(e,.25);Run(copy,.25);
   Check(e.ClipsLastMinute==0&&e.CashLastMinute==0&&CampaignCodec.Encode(e.State)==CampaignCodec.Encode(copy.State));Conservation(e);
  });
  Test("Cash flow includes capex and financing without calling loans profit",()=>{
   var e=new CampaignEngine(CampaignState.New());Check(Cmd(e,CommandKind.Investor));Check(e.CashLastMinute==294&&e.State.Books.Profit==-6);Stock(e,e.Depot,"scrap",6);Check(Cmd(e,CommandKind.Build,key:"bench",other:1));
   Check(e.CashLastMinute==282&&e.State.Activity.Sum(x=>x.Financing)==294&&e.State.Activity.Sum(x=>x.Investing)==-12);Conservation(e);
  });
  Test("Activity buffer is bounded under wages, sales and long idle periods",()=>{
   var e=Fixture();var bench=Asset(e,"bench");Staff(e,bench,"laborer");Run(e,1800);Check(e.State.Activity.Count<=240);e.State.Workers.Clear();Run(e,60);Check(e.State.Activity.Count==0);Conservation(e);
  });
  Test("Old campaign upgrade starts honest empty metrics without resetting any factory",()=>{
   var e=new CampaignEngine(CampaignState.New());Run(e,8);Cmd(e,CommandKind.Work,key:"handclips",amount:1);Run(e,3);
   string old=CampaignCodec.Encode(e.State).Replace("\"ActivityRevision\":1","\"ActivityRevision\":0");var restored=CampaignCodec.Decode(old);
   Check(restored.ActivityRevision==1&&restored.Activity.Count==0&&restored.Assets[0].Pending=="handclips"&&restored.Assets[0].Progress==3&&restored.RunId==e.State.RunId&&restored.Cash==e.State.Cash);
   var resumed=new CampaignEngine(restored);Run(resumed,7);Check(resumed.ReadyClips==50);Conservation(resumed);
  });
  Test("Invalid activity history and impossible next work are rejected",()=>{
   var e=new CampaignEngine(CampaignState.New());e.State.Activity.Add(new ActivitySample{Tick=1,Received=10,Operating=10});bool rejected=false;try{CampaignCodec.Encode(e.State);}catch{rejected=true;}Check(rejected);
   e.State.Activity.Clear();e.State.PlannedPersonal="handclips";e.State.PlannedBatches=0;rejected=false;try{CampaignCodec.Encode(e.State);}catch{rejected=true;}Check(rejected);
  });
  Test("Starter orders are finite, selectable while working and protect promised stock",()=>{
   var e=new CampaignEngine(CampaignState.New());Run(e,4);var offers=CustomerMenu.Rows(e);Check(offers.Any(x=>x.Action=="order:localshop")&&offers.Any(x=>x.Action=="order:stationery"));
   Check(Cmd(e,CommandKind.AcceptOrder,key:"localshop"));Check(!Cmd(e,CommandKind.AcceptOrder,key:"localshop")&&!Cmd(e,CommandKind.AcceptOrder,key:"stationery"));Check(e.State.Cash==0&&e.Depot.Progress==4);
   Cmd(e,CommandKind.Work,key:"handclips",amount:3);Run(e,34);Check(e.ReadyClips==150&&CampaignMenus.ClipsToSell(e)==50);
   Check(Cmd(e,CommandKind.Sell,key:"clips",amount:CampaignMenus.ClipsToSell(e)));Check(Cmd(e,CommandKind.FulfillOrder,key:"localshop"));Check(e.State.Cash==9.48m&&!Cmd(e,CommandKind.FulfillOrder,key:"localshop"));
   Check(!Cmd(e,CommandKind.AcceptOrder,key:"localshop"));var clone=new CampaignEngine(CampaignCodec.Decode(CampaignCodec.Encode(e.State)));Run(e,26);Run(clone,26);Check(Cmd(e,CommandKind.AcceptOrder,key:"localshop")&&Cmd(clone,CommandKind.AcceptOrder,key:"localshop"));Check(CampaignCodec.Encode(e.State)==CampaignCodec.Encode(clone.State));Conservation(e);
  });
  Test("Starter missed deadline is bounded and pause and authority rules still apply",()=>{
   var e=new CampaignEngine(CampaignState.New());Check(Cmd(e,CommandKind.AcceptOrder,key:"localshop"));e.Paused=true;Run(e,90);Check(e.State.CustomerOrders.Count==1&&!Cmd(e,CommandKind.Work,key:"recover"));e.Paused=false;Run(e,60);Check(e.State.CustomerOrders.Count==0&&e.State.Cash==0&&e.State.Reputation==52);
   e.State.Phase=6;Check(!Cmd(e,CommandKind.AcceptOrder,key:"localshop")&&!Cmd(e,CommandKind.Work,key:"recover"));Check(CampaignMenus.Rows(e,0,0).All(x=>x.Action!="customers"));Conservation(e);
  });
  foreach(uint seed in new uint[]{17,29,103})Test("Active opening policy has useful choices without waiting for full orders, seed "+seed,()=>ActiveOpening(seed,null));
 }
 static void ActiveOpening(uint seed,string folder)
 {
  var e=new CampaignEngine(CampaignState.New(seed));int decisions=0;long last=0,maxGap=0;int before=0;
  Action<CommandKind,string,decimal> act=(kind,key,n)=>{Check(Cmd(e,kind,key:key,amount:n));maxGap=Math.Max(maxGap,e.State.Ticks-last);last=e.State.Ticks;decisions++;};
  for(int i=0;i<4*600;i++){
   var s=e.State;var order=s.CustomerOrders.FirstOrDefault(x=>x.Product=="clips");
   if(order!=null&&e.ReadyClips>=order.Quantity)act(CommandKind.FulfillOrder,order.Id,1);
   var shop=CommerceCatalog.Offers.First(x=>x.Id=="localshop");
   if(s.CustomerOrders.Count==0&&e.ReadyClips>=50&&e.OfferAvailable(shop))act(CommandKind.AcceptOrder,"localshop",1);
   decimal sell=CampaignMenus.ClipsToSell(e);if(sell>=50)act(CommandKind.Sell,"clips",sell);
   // One reserved batch at a time. Replan only when that decision changes the work.
   if(s.PlannedPersonal==""&&e.Depot.Pending=="recover")act(CommandKind.Work,"handclips",5);
   if(s.PlannedPersonal==""&&e.Depot.Pending=="handclips"&&CampaignEngine.Get(e.Depot.Stock,"wire")<.1m)act(CommandKind.Work,"recover",5);
   if(e.Depot.Queue==0&&e.Depot.Pending=="")act(CommandKind.Work,CampaignEngine.Get(e.Depot.Stock,"wire")>=.1m?"handclips":"recover",5);
   if(folder!=null&&s.Ticks>=4*90&&before==0){Directory.CreateDirectory(folder);File.WriteAllText(Path.Combine(folder,"active-work.json"),CampaignCodec.Encode(s));before++;}
   e.Tick();
   if(s.GuideStage==1){Check(s.Ticks>=270*4&&s.Ticks<=330*4);Check(maxGap<=20*4);Check(decisions<75);Conservation(e);Console.WriteLine("  active opening seed="+seed+": unlock="+s.Ticks/4.0+"s, useful choices="+decisions+", longest decision gap="+maxGap/4.0+"s, cash="+s.Cash+", sold mass="+s.SoldMass);return;}
  }
  throw new Exception("Active policy could not reach workbench discovery");
 }
}
