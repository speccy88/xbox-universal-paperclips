using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UniversalPaperclipsXbox.Ascent;
partial class Program
{
 static void GuidanceTests()
 {
  Test("New campaign presents three actions and one menu",()=>{var e=new CampaignEngine(CampaignState.New());Check(CampaignGuide.Tabs(e.State).SequenceEqual(new[]{0}));var rows=CampaignMenus.Rows(e,0,0);Check(rows.Count==3&&rows.Count(r=>r.Command?.Kind==CommandKind.Work)==2&&rows.Any(r=>r.Action=="customers"));Check(CampaignMenus.Rows(e,7,0).Count==0);});
  Test("Waiting and sales alone cannot unlock a feature",()=>{var e=new CampaignEngine(CampaignState.New());e.State.Orders=50;Run(e,1800);Check(e.State.GuideStage==0&&CampaignGuide.Tabs(e.State).Length==1);e.State.Produced["clips"]=1249;CampaignGuide.Update(e.State);Check(e.State.GuideStage==0);e.State.Produced["clips"]=1250;CampaignGuide.Update(e.State);Check(e.State.GuideStage==1&&CampaignGuide.Tabs(e.State).SequenceEqual(new[]{0,2}));});
  Test("Discover one earned feature before the next, including after load",()=>{var e=new CampaignEngine(CampaignState.New());e.State.Orders=1;e.State.Produced["clips"]=1250;var bench=Asset(e,"bench");Staff(e,bench,"laborer");CampaignGuide.Update(e.State);Check(e.State.GuideStage==1);CampaignGuide.Update(e.State);Check(e.State.GuideStage==1);var saved=CampaignCodec.Decode(CampaignCodec.Encode(e.State));CampaignGuide.Visit(saved,0);CampaignGuide.Update(saved);Check(saved.GuideStage==1);CampaignGuide.Visit(saved,2);CampaignGuide.Update(saved);Check(saved.GuideStage==2&&saved.GuideSeen==1);CampaignGuide.Update(saved);Check(saved.GuideStage==2);});
  Test("Existing saves adopt earned menus without changing the factory",()=>{
   var e=new CampaignEngine(CampaignState.New());
   Func<CampaignState,CampaignState> oldSave=s=>CampaignCodec.Decode(Regex.Replace(CampaignCodec.Encode(s),"\"(Guided|GuideRevision|GuideStage|GuideSeen)\":(true|false|[0-9]+),",""));
   var early=oldSave(e.State);Check(early.Guided&&early.GuideRevision==1&&early.GuideStage==0&&CampaignGuide.Tabs(early).Length==1);
   e.State.Tech=2;Asset(e,"workshop");Stock(e,e.Depot,"wire",12);
   var progressed=oldSave(e.State);Check(progressed.GuideStage==7&&progressed.GuideSeen==7);
   Check(progressed.Cash==e.State.Cash&&progressed.Assets.Count==e.State.Assets.Count&&progressed.RunId==e.State.RunId&&CampaignEngine.Get(progressed.Assets[0].Stock,"wire")==12);
   Check(CampaignGuide.Tabs(early,true).Length==9&&early.GuideStage==0&&CampaignGuide.Tabs(early).Length==1);
  });
  Test("Simple menus keep pause recovery and defer finance and drive controls",()=>{var e=new CampaignEngine(CampaignState.New());e.State.GuideStage=e.State.GuideSeen=5;e.State.Tech=1;var bench=Asset(e,"bench");Check(CampaignMenus.Rows(e,1,bench.Id).All(r=>r.Command?.Kind!=CommandKind.Speed&&r.Command?.Kind!=CommandKind.Automate));Check(CampaignMenus.Rows(e,7,0).All(r=>r.Action!="accounts"&&r.Command?.Kind!=CommandKind.Investor));e.State.StrategicPause=true;Check(CampaignMenus.Rows(e,0,0).Any(r=>r.Action=="pausefactory"));});
  Test("First production lesson selects clips before introducing other products",()=>{var e=new CampaignEngine(CampaignState.New());var bench=Asset(e,"bench");e.State.GuideStage=e.State.GuideSeen=3;var rows=CampaignMenus.Rows(e,1,bench.Id);Check(rows.Count==2&&rows[0].Command.Kind==CommandKind.Queue&&rows[0].Command.Key=="clips"&&rows[1].Command.Kind==CommandKind.Stop);});
  Test("Sell-ready amount respects stock and finite customer demand",()=>{var e=new CampaignEngine(CampaignState.New());Stock(e,e.Depot,"clips",3000);e.State.MarketSold["clips"]=2980;Check(CampaignMenus.ClipsToSell(e)==20);Check(Cmd(e,CommandKind.Sell,key:"clips",amount:CampaignMenus.ClipsToSell(e)));Check(CampaignMenus.ClipsToSell(e)==0);Conservation(e);});
  Test("Visible sale quote matches actual money even for low quality clips",()=>{var e=new CampaignEngine(CampaignState.New());Stock(e,e.Depot,"clips",275);e.Depot.QualityTotals["clips"]=275*63;decimal quote=CampaignMenus.ClipSaleValue(e);Check(Cmd(e,CommandKind.Sell,key:"clips",amount:CampaignMenus.ClipsToSell(e)));Check(e.State.Cash==quote&&quote<275*.06m);Conservation(e);});
  Test("Guided UI path reaches a workshop without hidden commands or gifts",()=>GuidedWorkshop(null));
 }
 static CampaignState GuidedWorkshop(string folder,uint seed=17)
 {
  var e=new CampaignEngine(CampaignState.New(seed));long first=-1;int actions=0;
  if(folder!=null){Directory.CreateDirectory(folder);File.WriteAllText(Path.Combine(folder,"opening.json"),CampaignCodec.Encode(e.State));}
  Func<int,int,CommandKind,string,bool> offered=(tab,at,kind,key)=>CampaignGuide.Tabs(e.State).Contains(tab)&&CampaignMenus.Rows(e,tab,at).Any(r=>r.Command?.Kind==kind&&(key==""||r.Command.Key==key));
  for(int i=0;i<1200*4;i++){
   var s=e.State;var bench=s.Assets.FirstOrDefault(a=>a.Kind=="bench");
   if(s.GuideSeen<s.GuideStage){
    if(first<0){first=s.Ticks;if(folder!=null)File.WriteAllText(Path.Combine(folder,"workbench.json"),CampaignCodec.Encode(s));}
    CampaignGuide.Visit(s,CampaignGuide.NewTab(s));
   }
   decimal sale=CampaignMenus.ClipsToSell(e);
   if(sale>=250){Check(CampaignMenus.Rows(e,0,0).Any(r=>r.Action=="customers"));Check(Cmd(e,CommandKind.Sell,key:"clips",amount:sale));actions++;}
   if(bench==null&&s.GuideStage>=1&&s.Cash>=12&&CampaignEngine.Get(e.Depot.Stock,"scrap")>=6){Check(CampaignMenus.Rows(e,2,0).Any(r=>r.Action=="build:bench"));Check(Cmd(e,CommandKind.Build,key:"bench",other:1));actions++;}
   if(bench!=null&&s.Workers.Count==0&&offered(3,bench.Id,CommandKind.Hire,"laborer")&&s.Cash>=12){Check(Cmd(e,CommandKind.Hire,key:"laborer"));actions++;}
   var helper=s.Workers.FirstOrDefault(w=>w.Arrival==0);
   if(helper!=null&&helper.Assignment<0&&offered(3,bench.Id,CommandKind.Assign,"")){Check(Cmd(e,CommandKind.Assign,bench.Id,other:helper.Id));actions++;}
   if(bench!=null&&bench.Queue==0&&offered(1,bench.Id,CommandKind.Queue,"clips")){Check(Cmd(e,CommandKind.Queue,bench.Id,"clips",5));actions++;}
   if(s.Tech==0&&e.CanResearch&&offered(8,0,CommandKind.Research,"")){Check(Cmd(e,CommandKind.Research));actions++;}
   decimal metal=CampaignEngine.Get(e.Depot.Stock,"stock")+s.Shipments.Where(x=>x.Item=="stock").Sum(x=>x.Amount);
   if(s.Tech==1&&metal<15&&s.Cash>=15&&offered(7,0,CommandKind.Buy,"stock")){Check(Cmd(e,CommandKind.Buy,key:"stock",amount:5));actions++;}
   if(s.Tech==1&&!s.Assets.Any(a=>a.Kind=="workshop")&&s.Cash>=90&&CampaignEngine.Get(e.Depot.Stock,"stock")>=15){Check(CampaignMenus.Rows(e,2,0).Any(r=>r.Action=="build:workshop"));Check(Cmd(e,CommandKind.Build,key:"workshop",other:3));actions++;}
   if(e.Depot.Pending==""&&(e.Depot.Queue==0||e.Depot.Status=="input")&&!s.Assets.Any(a=>a.Construction>0)){
    string task=CampaignEngine.Get(e.Depot.Stock,"wire")>=(s.GuideStage<3?.5m:2m)?"handclips":"recover";
    Check(offered(0,0,CommandKind.Work,task));Check(Cmd(e,CommandKind.Work,key:task,amount:5));actions++;
   }
   e.Tick();if(i%240==0)Conservation(e);
   if(e.Has("workshop")){Check(first>=270*4&&first<=330*4);Check(s.GuideStage==6);Conservation(e);Console.WriteLine("  guided start: first feature="+first/4+"s, workshop="+s.Ticks/4+"s, choices="+actions+", cash="+s.Cash);if(folder!=null)File.WriteAllText(Path.Combine(folder,"guided-workshop.json"),CampaignCodec.Encode(s));return s;}
  }
  throw new Exception("Guided menu route did not reach workshop within twenty active minutes");
 }
}
