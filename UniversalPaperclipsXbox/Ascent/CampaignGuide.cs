using System;
using System.Linq;
using System.Collections.Generic;
namespace UniversalPaperclipsXbox.Ascent
{
 // Presentation progression follows completed work, not time spent waiting.
 // Older campaigns enter at their earned stage; their assets and economy are untouched.
 public static class CampaignGuide
 {
  public const decimal FirstClips=1250;
  static readonly int[] TabOrder={0,2,3,1,8,7,4,5,6,9};
  public static bool Simple(CampaignState s,bool full)=>s.Guided&&!full;
  public static int[] Tabs(CampaignState s,bool full=false)=>s.Tactile&&s.Tech<2&&!full?(s.Workers.Any(w=>!w.Retired&&s.Assets.Any(a=>a.Id==w.Assignment&&a.Kind=="workshop"))?new[]{0,1}:new[]{0}):Simple(s,full)?TabOrder.Take(s.GuideStage+1).ToArray():Enumerable.Range(0,s.Tech>=8?10:9).ToArray();
  public static int NewTab(CampaignState s)=>TabOrder[Math.Max(0,Math.Min(9,s.GuideStage))];
  public static int ExistingStage(CampaignState s)
  {
   var assets=s.Assets??new List<Asset>();var workers=s.Workers??new List<Worker>();
   if(s.Tech>=8)return 9;if(s.Tech>=3)return 8;if(s.Tech>=2)return 7;
   if(assets.Any(a=>a.Kind=="workshop"))return 6;if(s.Tech>=1)return 5;
   if(assets.Any(a=>a.Kind=="bench"&&a.RunSeconds>=72))return 4;
   if(workers.Any(w=>assets.Any(a=>a.Id==w.Assignment&&a.Kind=="bench")))return 3;
   if(assets.Any(a=>a.Kind=="bench"&&a.Construction==0))return 2;
   if(assets.Any(a=>a.Kind=="bench")||(s.Produced!=null&&CampaignEngine.Get(s.Produced,"clips")>=FirstClips&&s.Orders>0))return 1;
   return 0;
  }
  public static void Update(CampaignState s)
  {
   if(s.Tactile&&s.Tech<2)return;
   if(s.Tactile&&s.Tech>=2&&s.GuideStage<7){s.GuideStage=s.GuideSeen=7;}
   if(!s.Guided||s.GuideStage>=9||s.GuideSeen<s.GuideStage)return;
   bool ready=false;
   switch(s.GuideStage){
    case 0:ready=CampaignEngine.Get(s.Produced,"clips")>=FirstClips&&s.Orders>0;break;
    case 1:ready=s.Assets.Any(a=>a.Kind=="bench"&&a.Construction==0);break;
    case 2:ready=s.Workers.Any(w=>!w.Retired&&w.Arrival==0&&s.Assets.Any(a=>a.Kind=="bench"&&a.Id==w.Assignment));break;
    case 3:ready=s.Assets.Any(a=>a.Kind=="bench"&&a.RunSeconds>=72);break;
    case 4:ready=s.Tech>=1;break;
    case 5:ready=s.Assets.Any(a=>a.Kind=="workshop"&&a.Construction==0);break;
    case 6:ready=s.Tech>=2;break;
    case 7:ready=s.Tech>=3||s.Assets.Any(a=>a.Id!=0&&(a.Fault!=""||a.Condition<80));break;
    case 8:ready=s.Tech>=8;break;
   }
   if(ready)s.GuideStage++; // Discover/visit this feature before another is revealed.
  }
  public static void Visit(CampaignState s,int tab){if(tab==NewTab(s))s.GuideSeen=s.GuideStage;}
  public static string Name(int tab,bool fr)
  {
   string[] en={"Make & sell","Production","Build","People","Deliveries","Power","Repairs","Shop & money","Next invention","Automation"};
   string[] french={"Fabriquer et vendre","Production","Construire","Équipe","Livraisons","Électricité","Réparations","Achats et argent","Prochaine invention","Automatisation"};
   return (fr?french:en)[tab];
  }
  public static string Goal(CampaignEngine e,bool fr)
  {
   var s=e.State;
   if(s.Guided&&s.GuideSeen<s.GuideStage)return (fr?"NOUVEAU : ":"NEW: ")+Name(NewTab(s),fr);
   if(s.Guided)switch(s.GuideStage){
    case 0:return fr?"Vos 1 250 premiers trombones":"Your first 1,250 paperclips";
    case 1:return fr?"Construisez un établi":"Build a workbench";
    case 2:return fr?"Votre première embauche":"Hire your first helper";
    case 3:return fr?"Faites travailler l'équipe":"Let your helper take over";
    case 4:return fr?"Passez à l'atelier":"Unlock your workshop";
    case 5:return fr?"Un toit pour votre entreprise":"Build your first workshop";
    case 6:return fr?"Essayez les agrafes":"Try making staples";
   }
   if(s.Phase>=6)return fr?"L'usine poursuit son travail":"The factory carries on";
   if(s.Tech>=8)return fr?"L'avenir de votre usine":"The future of your factory";
   return fr?Content.Technologies[s.Tech].Fr:Content.Technologies[s.Tech].En;
  }
  public static string Help(CampaignEngine e,bool fr)
  {
   var s=e.State;
   if(s.Guided&&s.GuideSeen<s.GuideStage)return (fr?"Une nouvelle possibilité, gagnée grâce à votre travail. Ouvrez « ":"Your work has opened a new possibility. Open “")+Name(NewTab(s),fr)+(fr?" » avec LB / RB. Rien ne presse.":"” with LB / RB. Take your time.");
   if(s.Guided)switch(s.GuideStage){
    case 0:return fr?"Récupérez du fil et fabriquez. Pendant le travail, prévoyez la suite ou choisissez un client. Chaque vente finance votre futur établi.":"Collect wire and make clips. While working, plan the next job or choose a customer. Every sale helps fund your workbench.";
    case 1:return fr?"Construire → Établi. Il coûte 12 $ et 6 kg de métal récupéré. Continuez à récupérer et à vendre si besoin.":"Build → Workbench. It costs $12 and 6 kg of recovered metal. Keep collecting and selling if you need more.";
    case 2:return fr?"Équipe → Embaucher. À son arrivée, affectez l'aide à l'établi. Ses salaires sont payés pendant le travail.":"People → Hire a helper. When they arrive, send them to the workbench. Keep money aside for their wages.";
    case 3:return fr?"Production → Fabriquer 1 000 trombones. Récupérez du fil pendant le travail. Après le premier lot, enregistrez un plan pour réduire les commandes répétées.":"Production → Make 1,000 paperclips. Collect wire while your helper works. After their first batch, save a stock plan to reduce repeated orders.";
    case 4:return fr?"Prochaine invention → Débloquer l'atelier. Il faut 25 $. Vendez aussi les trombones fabriqués par votre aide.":"Next invention → Unlock workshop. You need $25. Sell the clips your helper has made, too.";
    case 5:return fr?"Achetez 15 kg de billettes dans Achats et argent. Puis construisez l'atelier pour 90 $.":"Buy 15 kg of metal stock in Shop & money. Then build the $90 workshop.";
    case 6:return fr?"Choisissez l'atelier en Production. Embauchez un opérateur, donnez-lui du fil et lancez les agrafes. Y explique chaque choix.":"Choose the workshop in Production. Hire an operator, supply wire and make staples. Y explains each choice.";
   }
   return fr?"Consultez Prochaine invention pour voir ce qu'il reste à faire. Y explique un choix; Menu met le jeu en pause.":"Open Next invention to see what you need next. Y explains a choice; Menu pauses the game.";
  }
  public static List<MenuEntry> Filter(CampaignEngine e,int tab,List<MenuEntry> rows,bool full)
  {
   var s=e.State;if(!Simple(s,full))return rows;
   if(!Tabs(s).Contains(tab))return new List<MenuEntry>();
   if(s.Tactile&&s.Tech<2&&tab==1)return rows.Where(r=>r.Command?.Kind==CommandKind.Queue||r.Command?.Kind==CommandKind.Stop||r.Action=="plans"||r.Action=="diagnosis").ToList();
   var visible=rows.Where(row=>{
    var c=row.Command;
    if(s.GuideStage<=4&&row.Action=="asset")return false;
    if(tab==0)return c==null?row.Action=="customers"||(s.GuideStage>=4&&row.Action=="exceptions")||row.Action.StartsWith("visit:")||(s.StrategicPause&&row.Action=="pausefactory"):c.Kind==CommandKind.Work&&(c.Key!="contract"||s.GuideStage>=3&&s.Cash<e.ProtectedCash);
    if(tab==1&&c!=null){if(s.GuideStage<=4&&c.Kind==CommandKind.Queue)return c.Key=="clips";return c.Kind==CommandKind.Queue||c.Kind==CommandKind.Stop||(c.Kind==CommandKind.InspectQuality&&s.Tech>=1)||s.Tech>=3;}
    if(tab==2&&row.Action.StartsWith("build:")){
     string kind=row.Action.Substring(6);if(s.GuideStage==1)return kind=="bench";
     if(s.Tech==0)return kind=="bench"||kind=="shelter";
     if(s.Tech==1)return new[]{"bench","shelter","workshop","warehouse","housing"}.Contains(kind);
    }
    if(tab==3&&c!=null){if(c.Kind==CommandKind.Overtime||c.Kind==CommandKind.Educate)return s.Tech>=2;
     if(c.Kind==CommandKind.Hire&&s.Tech<2)return new[]{"laborer","operator","engineer"}.Contains(c.Key);}
    if(tab==7&&c!=null){
     if(s.Tech<2&&c.Kind==CommandKind.Buy)return new[]{"wire","stock"}.Contains(c.Key);
     if(s.Tech<2&&new[]{CommandKind.Investor,CommandKind.Dividend,CommandKind.InvestTreasury,CommandKind.RedeemTreasury,CommandKind.Reserve,CommandKind.OwnerDraw,CommandKind.Demolish}.Contains(c.Kind))return false;
    }
    if(tab==7&&s.Tech<2&&(row.Action=="accounts"||row.Action=="period"||row.Action.StartsWith("order:")))return false;
    if(tab==8&&row.Action=="tree")return e.Has("lab");
    return true;
   }).ToList();
   // Put the first useful production action before stopping a machine.
   return tab==1&&s.Tech<3?visible.OrderBy(r=>r.Command?.Kind==CommandKind.Queue?0:r.Command?.Kind==CommandKind.Stop?2:1).ToList():visible;
  }
 }
}
