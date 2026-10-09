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
  bool fullMenus,readable=true,customers;int presentedGuide=-1;
  bool SimpleMenus=>engine!=null&&CampaignGuide.Simple(engine.State,fullMenus);
  readonly FontFamily readableFont=new FontFamily("Segoe UI"),pixelFont=new FontFamily("ms-appx:///Assets/VT323-Regular.ttf#VT323");
  FontFamily BodyFont=>readable?readableFont:pixelFont;
  string Count(decimal value)=>value.ToString("N0",CultureInfo.GetCultureInfo(french?"fr-CA":"en-US"));
  void RefreshDesktop()
  {
   var s=engine?.State;
   ProductionLabel.Text=T("CLIPS / MIN","TROMBONES / MIN");ClipsLabel.Text=T("STOCK · CLIPS","STOCK · TROMBONES");CashLabel.Text=T("CASH","ARGENT");FlowLabel.Text=T("CASH FLOW / MIN","FLUX / MIN");
   SetMetric(ProductionValue,Compact(engine?.ClipsLastMinute??0));SetMetric(ClipsValue,Compact(engine?.ReadyClips??0));SetMetric(CashValue,CompactMoney(s?.Cash??0));SetMetric(FlowValue,(engine?.CashLastMinute>0?"+":"")+CompactMoney(engine?.CashLastMinute??0));
   StatsTitle.Text=title?T("START SMALL. BUILD SOMETHING.","COMMENCEZ PETIT. CONSTRUISEZ."):store.ReadOnly?T("PREVIEW — PROGRESS IS NOT SAVED","APERÇU — PROGRESSION NON SAUVEGARDÉE"):T("YOUR FACTORY","VOTRE USINE");
   bool showGoal=!options&&!confirming&&!details&&!tree;GoalWindow.Visibility=showGoal?Visibility.Visible:Visibility.Collapsed;
   GoalTitle.Text=title?T("One clip. Then another.","Un trombone. Puis un autre."):SimpleMenus?CampaignGuide.Goal(engine,french):T("Your next invention","Votre prochaine invention");
   GoalBody.Text=title?T("Start with a little wire. Discover one new idea at a time. Your original factory is still here.","Commencez avec un peu de fil. Découvrez une idée à la fois. Votre usine d'origine est toujours là."):SimpleMenus&&s.GuideStage==0?OpeningAdvice():SimpleMenus?CampaignGuide.Help(engine,french):T("Next invention shows what to work toward. Y explains a choice. Menu pauses the game.","Prochaine invention indique votre objectif. Y explique un choix. Menu met le jeu en pause.");
   if(!title&&s?.Phase>=4){GoalTitle.Text=T("The city is changing","La ville se transforme");GoalBody.Text=T("Human posts remaining: ","Postes humains restants : ")+s.Workers.Count(w=>!w.Retired)+" / "+s.Workers.Count+"\n"+T("Automation: authority, decisions and your city’s journey.","Automatisation : autorité, décisions et parcours de votre ville.");}
   if(!title&&s?.Phase>=6)GoalBody.Text=T("Industry continues without your decisions. Menu opens your journey, the preserved checkpoint, Options and exit.","L'industrie poursuit son travail sans vos décisions. Menu ouvre le parcours, le point préservé, les options et la sortie.");
   bool progress=!title&&SimpleMenus&&s.GuideStage==0;GoalProgress.Visibility=progress?Visibility.Visible:Visibility.Collapsed;
   if(progress){decimal made=CampaignEngine.Get(s.Produced,"clips");GoalProgressText.Text=Count(Math.Min(CampaignGuide.FirstClips,made))+" / "+Count(CampaignGuide.FirstClips)+T(" made"," fabriqués");GoalProgressFill.Width=352*(double)Math.Min(1,made/CampaignGuide.FirstClips);}
   DescriptionText.FontFamily=BodyFont;GoalBody.FontFamily=BodyFont;TreeHelp.FontFamily=BodyFont;
   LayoutDesktop();RefreshDirectCards();
   bool arrows=engine!=null&&!title&&!options&&!confirming&&!details&&CampaignGuide.Tabs(s,fullMenus).Length>1;
   PreviousTabButton.Visibility=NextTabButton.Visibility=arrows?Visibility.Visible:Visibility.Collapsed;
  }
  // Replace the complete glyph run only when a metric changes. Important values
  // must not depend on retention of an unchanged prefix between Xbox UI frames.
  void SetMetric(TextBlock target,string value)
  {
   if((string)target.Tag==value)return;
   target.Tag=value;target.Inlines.Clear();target.Inlines.Add(new Windows.UI.Xaml.Documents.Run{Text=value});
  }
  string Compact(decimal value)=>Math.Abs(value)<100000?Count(value):(value/(Math.Abs(value)>=1000000?1000000:1000)).ToString("0.#",CultureInfo.GetCultureInfo(french?"fr-CA":"en-US"))+(Math.Abs(value)>=1000000?"M":"k");
  string CompactMoney(decimal value)=>Math.Abs(value)<1000?Money(value):(french?Compact(value)+" $":"$"+Compact(value));
  string OpeningAdvice()
  {
   var order=engine.State.CustomerOrders.FirstOrDefault(x=>x.Product=="clips");
   if(order!=null)return CustomerMenu.Advice(engine,french);
   if(engine.ReadyClips>=50)return T("You have clips to sell. Take cash now, or keep some for a better-paying customer. X opens Sell / customers.","Vous avez des trombones à vendre. Prenez l'argent maintenant ou gardez-en pour un client mieux payant. X ouvre Vendre / clients.");
   if(engine.State.PlannedPersonal==""&&engine.Depot.Pending=="recover")return T("Plan Make paperclips now. Your current trip will finish first, then production starts. You can already look for a customer.","Prévoyez Fabriquer des trombones. Le voyage en cours se terminera, puis la fabrication commencera. Vous pouvez déjà chercher un client.");
   if(CampaignEngine.Get(engine.Depot.Stock,"wire")<.1m&&engine.Depot.Pending!="recover"&&engine.State.PlannedPersonal!="recover")return T("Wire is running low. Plan a collecting trip now so you can keep making clips.","Le fil manque. Prévoyez un voyage de récupération pour continuer à fabriquer.");
   return CampaignGuide.Help(engine,french);
  }
  void ObserveGuide()
  {
   if(engine==null||title)return;
   int stage=engine.State.GuideStage;
   if(presentedGuide<0){presentedGuide=stage;return;}
   if(presentedGuide!=stage&&!options&&!confirming&&!details&&!tree){bool fresh=presentedGuide>=0;presentedGuide=stage;BuildMenu();if(fresh&&SimpleMenus){goalNoticeUntil=clock.Elapsed.TotalSeconds+12;Sound("menu");pad.Reset();}}
  }
  void OpenTab(int value)
  {
   if(title||options||confirming||engine==null||!CampaignGuide.Tabs(engine.State,fullMenus).Contains(value))return;
   SetDocked(false);scrolls[tab]=MenuScroll.VerticalOffset;tab=value;
   if(SimpleMenus&&engine.State.GuideStage<=4&&(tab==1||tab==3))assetId=engine.State.Assets.FirstOrDefault(a=>a.Kind==(engine.State.Tactile?"workshop":"bench"))?.Id??0;
   CampaignGuide.Visit(engine.State,tab);BuildMenu();MenuScroll.ChangeView(null,scrolls[tab],null,true);Sound("menu");
  }
  void RefreshSaleLabel()
  {
   if(engine==null)return;
   if(customers)RefreshCustomers();
   for(int i=0;i<entries.Count&&i<buttons.Count;i++)if(buttons[i].Content is TextBlock text){
    if(entries[i].Action=="customers")text.Text=T("Sell / customers · ","Vendre / clients · ")+Count(engine.ReadyClips)+T(" ready"," prêts");
    else if(entries[i].Action=="sellclips"||entries[i].Command?.Kind==CommandKind.FulfillOrder)text.Text=CustomerMenu.RowLabel(engine,entries[i],french);
   }
  }
  string EntryKey(MenuEntry entry)=>entry.Action+"/"+entry.Command?.Kind+"/"+entry.Command?.Key;
  void ShowCustomers(){customers=true;details=true;tree=false;report=false;MenuTitle.Text=T("SALES / B BACK","VENTES / B RETOUR");TechnologyWindow.Visibility=Visibility.Collapsed;MenuWindow.Visibility=Visibility.Visible;entries=CustomerMenu.Rows(engine);selected=0;PresentRows();RefreshDesktop();RefreshSaleLabel();HintText.Text=T("X / Enter · Choose   B · Back   Y / F1 · Help   Menu / Esc · Pause","X / Entrée · Choisir   B · Retour   Y / F1 · Aide   Menu / Échap · Pause");}
  void RefreshCustomers()
  {
   var fresh=CustomerMenu.Rows(engine);
   if(!fresh.Select(EntryKey).SequenceEqual(entries.Select(EntryKey))){string key=selected>=0&&selected<entries.Count?EntryKey(entries[selected]):"";entries=fresh;selected=Math.Max(0,entries.FindIndex(x=>EntryKey(x)==key));PresentRows();}
   DescriptionText.Text=CustomerMenu.Advice(engine,french);
  }
  string WorkStatus()
  {
   if(engine.State.Phase>=6)return T("Factory controls are now observer displays. Y explains a control; Menu always opens real pause and Options.","Les commandes de l'usine sont devenues des affichages. Y les explique; Menu ouvre toujours la vraie pause et les options.");
   var a=engine.Depot;
   if(a.Status=="building")return T("You are building. Plan your next job or sell finished stock while construction continues.","Vous construisez. Prévoyez la suite ou vendez du stock pendant le chantier.");
   if(a.Status=="input")return T("You need more wire. Choose Collect wire, then make another order.","Il faut plus de fil. Choisissez Récupérer du fil, puis relancez la fabrication.");
   if(a.Pending!="")return T(a.Pending=="recover"?"Collecting wire":"Making paperclips",a.Pending=="recover"?"Récupération du fil":"Fabrication de trombones")+" · "+Math.Ceiling(engine.PersonalSecondsLeft)+T(" s to next batch."," s avant le prochain lot.")+"\n"+(engine.State.PlannedPersonal!=""?T("Next: ","Ensuite : ")+TaskName(engine.State.PlannedPersonal):T("X plans the next job. Sell / customers stays available.","X prévoit la suite. Vendre / clients reste disponible."));
   return T("X starts a job or changes the next plan. Find a customer while you work. A repeats the last plan.","X lance une tâche ou change la suite. Trouvez un client pendant le travail. A répète le dernier plan.");
  }
  string TaskName(string id)=>id=="recover"?T("collect wire","récupérer du fil"):id=="handclips"?T("make paperclips","fabriquer des trombones"):T("subcontract labor","sous-traitance");
  string ResearchChecklist()
  {
   if(engine.State.Tech>=UniversalPaperclipsXbox.Ascent.Content.Technologies.Length)return T("Every industrial era is open. Choose what to improve next.","Toutes les ères sont accessibles. Choisissez quoi améliorer.");
   var t=UniversalPaperclipsXbox.Ascent.Content.Technologies[engine.State.Tech];
   var product=UniversalPaperclipsXbox.Ascent.Content.Item[t.Product];var role=UniversalPaperclipsXbox.Ascent.Content.Role[t.Role];
   return (french?t.Fr:t.En)+" · "+Money(t.Cost)+"\n"+T("Make ","Fabriquer ")+Count(t.Quantity)+" "+(french?product.Fr:product.En)+T("; hire ","; embaucher : ")+(french?role.Fr:role.En)+".";
  }
  string SimpleDescription(Asset a)
  {
   if(tab==0)return WorkStatus();if(tab==8)return engine.State.Tech==2?engine.ResearchNeeds(french):ResearchChecklist();if(tab==1){var why=engine.Diagnose(a,fullMenus);return french?why.Fr:why.En;}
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
