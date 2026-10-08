using System;
using System.Linq;
using System.Globalization;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Media;
using UniversalPaperclipsXbox.Ascent;
namespace UniversalPaperclipsXbox
{
 public sealed partial class CampaignPage
 {
  bool fullMenus,readable=true;int presentedGuide=-1;
  bool SimpleMenus=>engine!=null&&CampaignGuide.Simple(engine.State,fullMenus);
  FontFamily BodyFont=>new FontFamily(readable?"Segoe UI":"ms-appx:///Assets/VT323-Regular.ttf#VT323");
  string Count(decimal value)=>value.ToString("N0",CultureInfo.GetCultureInfo(french?"fr-CA":"en-US"));
  void RefreshDesktop()
  {
   var s=engine?.State;
   ClipsLabel.Text=T("PAPERCLIPS MADE","TROMBONES FABRIQUÉS");CashLabel.Text=T("MONEY","ARGENT");
   ClipsValue.Text=Count(s==null?0:CampaignEngine.Get(s.Produced,"clips"));CashValue.Text=Money(s?.Cash??0);
   StatsTitle.Text=title?T("START SMALL. BUILD SOMETHING.","COMMENCEZ PETIT. CONSTRUISEZ."):store.ReadOnly?T("PREVIEW — PROGRESS IS NOT SAVED","APERÇU — PROGRESSION NON SAUVEGARDÉE"):T("YOUR FACTORY","VOTRE USINE");
   bool showGoal=!options&&!confirming&&!details&&!tree;GoalWindow.Visibility=showGoal?Visibility.Visible:Visibility.Collapsed;
   GoalCaption.Text=T("NEXT STEP","PROCHAINE ÉTAPE");
   GoalTitle.Text=title?T("One clip. Then another.","Un trombone. Puis un autre."):SimpleMenus?CampaignGuide.Goal(engine,french):T("Your next invention","Votre prochaine invention");
   GoalBody.Text=title?T("Start with a little wire. Discover one new idea at a time. Your original factory is still here.","Commencez avec un peu de fil. Découvrez une idée à la fois. Votre usine d'origine est toujours là."):SimpleMenus?CampaignGuide.Help(engine,french):T("Next invention shows what to work toward. Y explains a choice. Menu pauses the game.","Prochaine invention indique votre objectif. Y explique un choix. Menu met le jeu en pause.");
   if(SimpleMenus&&s.GuideSeen<s.GuideStage)GoalCaption.Text=T("A NEW POSSIBILITY","UNE NOUVELLE POSSIBILITÉ");
   bool progress=!title&&SimpleMenus&&s.GuideStage==0;GoalProgress.Visibility=progress?Visibility.Visible:Visibility.Collapsed;
   if(progress){decimal made=CampaignEngine.Get(s.Produced,"clips");GoalProgressText.Text=Count(Math.Min(CampaignGuide.FirstClips,made))+" / "+Count(CampaignGuide.FirstClips)+T(" made"," fabriqués");GoalProgressFill.Width=500*(double)Math.Min(1,made/CampaignGuide.FirstClips);}
   DescriptionText.FontFamily=BodyFont;GoalBody.FontFamily=BodyFont;TreeHelp.FontFamily=BodyFont;
   MenuBacking.Visibility=tree?Visibility.Collapsed:Visibility.Visible;
   bool arrows=engine!=null&&!title&&!options&&!confirming&&!details&&CampaignGuide.Tabs(s,fullMenus).Length>1;
   PreviousTabButton.Visibility=NextTabButton.Visibility=arrows?Visibility.Visible:Visibility.Collapsed;
  }
  void ObserveGuide()
  {
   if(engine==null||title)return;
   int stage=engine.State.GuideStage;
   if(presentedGuide!=stage&&!options&&!confirming&&!details&&!tree){bool fresh=presentedGuide>=0;presentedGuide=stage;BuildMenu();if(fresh&&SimpleMenus){Sound("menu");pad.Reset();}}
  }
  void OpenTab(int value)
  {
   if(title||options||confirming||engine==null||!CampaignGuide.Tabs(engine.State,fullMenus).Contains(value))return;
   scrolls[tab]=MenuScroll.VerticalOffset;tab=value;
   if(SimpleMenus&&engine.State.GuideStage<=4&&(tab==1||tab==3))assetId=engine.State.Assets.FirstOrDefault(a=>a.Kind=="bench")?.Id??0;
   CampaignGuide.Visit(engine.State,tab);BuildMenu();MenuScroll.ChangeView(null,scrolls[tab],null,true);Sound("menu");
  }
  void RefreshSaleLabel()
  {
   if(engine==null)return;
   for(int i=0;i<entries.Count;i++)if(entries[i].Action=="sellclips"&&i<buttons.Count){decimal count=CampaignMenus.ClipsToSell(engine);string label=count>0?T("Sell ","Vendre ")+Count(count)+T(" clips · "," trombones · ")+Money(CampaignMenus.ClipSaleValue(engine)):T("Sell paperclips · none ready yet","Vendre les trombones · aucun prêt");if(buttons[i].Content is TextBlock text)text.Text=label;}
  }
  string WorkStatus()
  {
   var a=engine.Depot;
   if(a.Status=="building")return T("You are building. You can make clips again when the work is done.","Vous construisez. Vous pourrez fabriquer des trombones une fois le chantier terminé.");
   if(a.Status=="input")return T("You need more wire. Choose Collect wire, then make another order.","Il faut plus de fil. Choisissez Récupérer du fil, puis relancez la fabrication.");
   if(a.Pending!="")return T(a.Pending=="recover"?"Collecting wire":"Making paperclips",a.Pending=="recover"?"Récupération du fil":"Fabrication de trombones")+" · "+a.Queue+T(" small jobs left. You can sell finished clips now."," petites tâches restantes. Vous pouvez vendre les trombones prêts.");
   return T("Choose a job with X. It continues by itself. A repeats your last job.","Choisissez une tâche avec X. Elle se poursuit seule. A répète la dernière tâche.");
  }
  string ResearchChecklist()
  {
   if(engine.State.Tech>=UniversalPaperclipsXbox.Ascent.Content.Technologies.Length)return T("Every industrial era is open. Choose what to improve next.","Toutes les ères sont accessibles. Choisissez quoi améliorer.");
   var t=UniversalPaperclipsXbox.Ascent.Content.Technologies[engine.State.Tech];
   var product=UniversalPaperclipsXbox.Ascent.Content.Item[t.Product];var role=UniversalPaperclipsXbox.Ascent.Content.Role[t.Role];
   return (french?t.Fr:t.En)+" · "+Money(t.Cost)+"\n"+T("Make ","Fabriquer ")+Count(t.Quantity)+" "+(french?product.Fr:product.En)+T("; hire ","; embaucher : ")+(french?role.Fr:role.En)+".";
  }
  string SimpleDescription(Asset a)
  {
   if(tab==0)return WorkStatus();if(tab==8)return ResearchChecklist();
   if(tab==2)return T("Choose what to build. Review the price and materials before confirming.","Choisissez quoi construire. Vérifiez le prix et les matériaux avant de confirmer.");
   if(tab==3)return T("Hire someone, wait for their arrival, then give them a job. Everyone needs wages.","Embauchez, attendez l'arrivée, puis affectez la personne à une tâche. Gardez de quoi payer les salaires.");
   if(tab==7)return T("Buy supplies here. Deliveries take a little time. Keep some money for wages.","Achetez vos matériaux ici. Les livraisons prennent un peu de temps. Gardez de l'argent pour les salaires.");
   string name=french?UniversalPaperclipsXbox.Ascent.Content.Building[a.Kind].Fr:UniversalPaperclipsXbox.Ascent.Content.Building[a.Kind].En;
   switch(a.Status){
    case "staff":return name+T(" needs someone assigned to it. Open People to give someone this job."," attend une personne affectée à ce poste. Ouvrez Équipe pour lui donner cette tâche.");
    case "input":return name+T(" needs materials. Collect wire or buy supplies; deliveries are automatic."," manque de matériaux. Récupérez du fil ou achetez-en; les livraisons sont automatiques.");
    case "storage":return name+T(" is full. Sell or move finished goods to make room."," est plein. Vendez ou déplacez les produits pour libérer de la place.");
    case "running":return name+T(" is working. You can manage other things while this order finishes."," travaille. Vous pouvez faire autre chose pendant la fabrication.");
    case "failed":return name+(CampaignGuide.Tabs(engine.State,fullMenus).Contains(6)?T(" has broken down. Open Repairs for help."," est en panne. Ouvrez Réparations pour intervenir."):T(" has broken down. Personal work still works; the next invention opens repair skills."," est en panne. Le travail manuel reste possible; la prochaine invention débloque les métiers de réparation."));
    case "power":return name+T(" needs electricity. Open Power to check its connection and supply."," a besoin d'électricité. Vérifiez son raccordement dans Électricité.");
    case "stopped":return name+T(" is paused. Choose Resume work when you are ready."," est en pause. Choisissez Reprendre le travail quand vous le souhaitez.");
   }
   return name+T(" · Choose a product to start an order."," · Choisissez un produit pour lancer une commande.");
  }
 }
}
