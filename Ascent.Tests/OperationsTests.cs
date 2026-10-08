using System;
using System.Linq;
using UniversalPaperclipsXbox.Ascent;
partial class Program
{
 static void OperationsTests()
 {
  Test("Recovered wire cannot masquerade as powered commissioning",()=>{
   var e=Fixture();e.State.Tech=2;var g=Asset(e,"generator");g.RunSeconds=100;Staff(e,g,"electrician");e.State.Orders=20;e.State.Produced["wire"]=100;
   Check(!e.CanResearch);e.State.CommissioningBatches["wire"]=3;Check(e.CanResearch);var copy=CampaignCodec.Decode(CampaignCodec.Encode(e.State));Check(copy.CommissioningBatches["wire"]==3);
  });
  Test("Stock plan consumes local inputs, respects target and survives partial save",()=>{
   var e=Fixture();e.State.AutomaticShipping=false;e.Depot.Queue=0;var a=Asset(e,"bench");Staff(e,a,"laborer");Stock(e,a,"wire",3);
   Check(Cmd(e,CommandKind.Queue,a.Id,"clips",1));Check(Cmd(e,CommandKind.Plan,a.Id,"clips",2));Run(e,20);
   var copy=new CampaignEngine(CampaignCodec.Decode(CampaignCodec.Encode(e.State)));Run(e,120);Run(copy,120);
   Check(CampaignEngine.Get(e.State.Produced,"clips")==400&&a.Queue==0&&CampaignCodec.Encode(e.State)==CampaignCodec.Encode(copy.State));Conservation(e);
  });
  Test("Plans purchase queued work, enforce spend caps and do not refresh cap on override",()=>{
   var e=Fixture();e.State.Tech=0;e.Depot.Queue=0;e.State.AutomaticShipping=false;var a=Asset(e,"bench");Staff(e,a,"laborer");Cmd(e,CommandKind.Queue,a.Id,"clips",5);Check(Cmd(e,CommandKind.Plan,a.Id,"clips",5,1));var p=e.PlanFor(a.Id);p.Budget=.5m;
   Run(e,4);Check(p.Spent==0&&p.Notice=="budget");p.Budget=20;Run(e,2);Check(p.Spent>0&&e.State.Shipments.Count(x=>x.To==a.Id)==1);
   decimal spent=p.Spent;Check(Cmd(e,CommandKind.Plan,a.Id,"clips",2,1));Check(p.Spent==spent);Run(e,260);Check(CampaignEngine.Get(e.State.Produced,"clips")==1000&&p.Spent<=20);Conservation(e);
  });
  Test("Plans reserve cash, honor pause, stop and manual product overrides",()=>{
   var e=Fixture();e.State.AutomaticShipping=false;var a=Asset(e,"bench");Staff(e,a,"laborer");Cmd(e,CommandKind.Queue,a.Id,"clips",1);Cmd(e,CommandKind.Plan,a.Id,"clips",5,1);e.State.MaintenanceReserve=e.State.Cash;
   Run(e,4);Check(e.PlanFor(a.Id).Spent==0);e.State.MaintenanceReserve=0;e.Paused=true;string before=CampaignCodec.Encode(e.State);Run(e,100);Check(CampaignCodec.Encode(e.State)==before);e.Paused=false;
   Cmd(e,CommandKind.Stop,a.Id);Run(e,20);Check(e.PlanFor(a.Id).Spent==0);Cmd(e,CommandKind.Stop,a.Id);Cmd(e,CommandKind.Queue,a.Id,"hooks",1);Check(!e.PlanFor(a.Id).Enabled);Conservation(e);
  });
  Test("Plan sales protect promises, preserve market bounds and cannot bypass authority",()=>{
   var e=Fixture();e.State.AutomaticShipping=false;var a=Asset(e,"bench");Staff(e,a,"laborer");Stock(e,a,"clips",1000);Cmd(e,CommandKind.Queue,a.Id,"clips",1);Cmd(e,CommandKind.AcceptOrder,key:"stationery");Cmd(e,CommandKind.Plan,a.Id,"clips",2,2);Run(e,2);
   Check(CampaignEngine.Get(a.Stock,"clips")==500&&CampaignEngine.Get(e.State.MarketSold,"clips")==500);
   e.State.Phase=4;decimal cash=e.State.Cash;Run(e,2);Check(e.PlanFor(a.Id).Notice=="authority"&&e.State.Cash<=cash&&!Cmd(e,CommandKind.Plan,a.Id,"clips",1,2));
   Cmd(e,CommandKind.Isolate,a.Id);Check(!Cmd(e,CommandKind.Sell,a.Id,"clips",1));e.State.Phase=6;Check(!Cmd(e,CommandKind.Plan,a.Id,"off"));Conservation(e);
  });
  Test("Old saves gain disabled plans without inventing delivery history",()=>{
   var e=Fixture();Stock(e,e.Depot,"wire",1);var old=CampaignCodec.Encode(e.State).Replace("\"PlayRevision\":2","\"PlayRevision\":0");var restored=CampaignCodec.Decode(old);
   Check(restored.Plans.Count==0&&restored.PlayRevision==2&&restored.DeliveredOrders==0&&restored.RunId==e.State.RunId&&restored.Cash==e.State.Cash&&restored.Assets[0].Stock["wire"]==1);
   restored.Plans.Add(new OperatingPlan{AssetId=999,Recipe="clips"});bool rejected=false;try{CampaignCodec.Encode(restored);}catch{rejected=true;}Check(rejected);
  });
  Test("Dispatch preserves another working line's input buffer",()=>{
   var e=Fixture();e.Depot.Queue=0;var a=Asset(e,"bench");var b=Asset(e,"workshop",2);Stock(e,a,"wire",.84m);Cmd(e,CommandKind.Queue,a.Id,"clips",5);Cmd(e,CommandKind.Queue,b.Id,"staples",5);Run(e,4);
   Check(CampaignEngine.Get(a.Stock,"wire")==.84m&&!e.State.Shipments.Any(x=>x.From==a.Id&&x.Item=="wire"));Conservation(e);
  });
  Test("Diagnosis separates missing input, inbound delivery and transport congestion",()=>{
   var e=Fixture();e.State.AutomaticShipping=false;e.Depot.Queue=0;var a=Asset(e,"bench");Staff(e,a,"laborer");Cmd(e,CommandKind.Queue,a.Id,"clips",1);e.State.Tech=0;Run(e,16);Check(e.Diagnose(a,true).Code=="supply");
   Stock(e,e.Depot,"wire",1);Check(e.Diagnose(a,true).Code=="dispatch");e.State.AutomaticShipping=true;Stock(e,e.Depot,"scrap",1);var b=Asset(e,"warehouse",3);Check(Cmd(e,CommandKind.Transfer,0,"scrap",1,b.Id));
   Check(e.Diagnose(a,true).Code=="transport");e.State.AutomaticShipping=false;Run(e,30);Check(Cmd(e,CommandKind.Transfer,0,"wire",.42m,a.Id));Check(e.Diagnose(a,true).Code=="delivery");Conservation(e);
  });
  Test("Diagnosis never sends a beginner to a hidden management tab",()=>{
   var e=new CampaignEngine(CampaignState.New());var a=Asset(e,"bench");a.Recipe="clips";a.Queue=1;a.Status="staff";
   Check(e.Diagnose(a).Choices.Count==0);e.State.GuideStage=3;e.State.GuideSeen=3;Check(e.Diagnose(a).Choices.Single().Action=="route:3:"+a.Id);
  });
  Test("Customer quality and deadline outcomes change bounded future business",()=>{
   var e=Fixture();var item=Content.Item["clips"];decimal initial=e.MarketDemand(item);Stock(e,e.Depot,"clips",500);Check(Cmd(e,CommandKind.AcceptOrder,key:"stationery"));decimal agreed=e.State.CustomerOrders[0].Premium;
   Check(Cmd(e,CommandKind.FulfillOrder,key:"stationery"));Check(e.State.DeliveredOrders==1&&e.MarketDemand(item)>initial);Cmd(e,CommandKind.AcceptOrder,key:"localshop");Run(e,60);Check(e.State.MissedOrders==1&&e.State.Reputation==57&&e.MarketDemand(item)<initial);
   e.State.Reputation=100;Check(e.MarketDemand(item)==item.Demand*1.2m);Conservation(e);
  });
  Test("Precision route rewards slower inspection and rejects ordinary finish",()=>{
   var e=Fixture();e.State.AutomaticShipping=false;e.Depot.Queue=0;var a=Asset(e,"bench");Staff(e,a,"laborer");Stock(e,a,"wire",6);Cmd(e,CommandKind.Queue,a.Id,"hooks",5);Run(e,146);
   Cmd(e,CommandKind.AcceptOrder,key:"toolshop");Check(!Cmd(e,CommandKind.FulfillOrder,a.Id,"toolshop"));Check(Cmd(e,CommandKind.Sell,a.Id,"hooks",200));Cmd(e,CommandKind.InspectQuality,a.Id);Cmd(e,CommandKind.Queue,a.Id,"hooks",5);Stock(e,a,"wire",4.25m);Run(e,155);
   Check(CampaignEngine.Quality(a,"hooks")>=94&&Cmd(e,CommandKind.FulfillOrder,a.Id,"toolshop"));Conservation(e);
  });
 }
}
