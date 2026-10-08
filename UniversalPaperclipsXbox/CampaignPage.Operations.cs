using System;
using System.Collections.Generic;
using System.Linq;
using UniversalPaperclipsXbox.Ascent;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
namespace UniversalPaperclipsXbox
{
 public sealed partial class CampaignPage
 {
  bool planning;
  void OperationsPanel(string en,string fr,string body,List<MenuEntry> choices)
  {
   customers=false;tree=false;details=true;report=false;TechnologyWindow.Visibility=Visibility.Collapsed;MenuWindow.Visibility=Visibility.Visible;
   MenuTitle.Text=T(en,fr);DescriptionText.Text=T("Work continues. Y explains a choice; B returns.","Le travail continue. Y explique un choix; B revient.");
   entries=choices;entries.Add(new MenuEntry("Back","Retour","back"));selected=0;PresentRows();
   ActionsPanel.Children.Insert(0,new TextBlock{Text=body,TextWrapping=TextWrapping.Wrap,FontSize=30,FontFamily=BodyFont,Margin=new Thickness(0,8,0,16)});MenuScroll.ChangeView(null,0,null,true);RefreshDesktop();
  }
  void ShowDiagnosis()
  {
   planning=false;var a=engine.Find(assetId)??engine.Depot;var d=engine.Diagnose(a,fullMenus);
   OperationsPanel("WHAT IS HOLDING UP WORK?","QU'EST-CE QUI BLOQUE?",french?d.Fr:d.En,d.Choices);
  }
  void ShowPlans()
  {
   var a=engine.Find(assetId)??engine.Depot;var p=engine.PlanFor(a.Id);var rows=new List<MenuEntry>();
   if(a.Id!=0&&Ascent.Content.Recipe.ContainsKey(a.Recipe)){
    int target=p?.TargetBatches??5;
    foreach(int mode in Enumerable.Range(0,engine.State.Tech>=1?3:2))rows.Add(new MenuEntry(mode==0?"Use existing materials":mode==1?"Also buy missing inputs":"Also sell unpromised output",mode==0?"Utiliser les matériaux disponibles":mode==1?"Acheter aussi les intrants manquants":"Vendre aussi les produits non promis",command:new Command{Kind=CommandKind.Plan,Target=a.Id,Key=a.Recipe,Amount=target,Other=mode}){DetailEn="Orders one batch at a time up to the factory-wide target. Purchases have a shared per-site cap across setting changes; cash for five minutes of wages and the maintenance reserve stays protected. Automatic sales respect market limits and customer promises. Manual product orders suspend this plan.",DetailFr="Commande un lot à la fois jusqu'à la cible de toute l'usine. Les achats respectent un plafond par site, même si les réglages changent. Cinq minutes de salaires et la réserve de maintenance sont protégées. Les ventes respectent quotas et promesses. Une commande manuelle suspend le plan."});
    if(p!=null){rows.Add(new MenuEntry("Target: "+target+" batches · change","Cible : "+target+" lots · modifier",command:new Command{Kind=CommandKind.Plan,Target=a.Id,Key=a.Recipe,Amount=target==2?5:target==5?10:2,Other=p.Sell?2:p.Purchase?1:0}));rows.Add(new MenuEntry("Purchase cap: $"+p.Budget+" / 5 min · change","Plafond d'achat : "+p.Budget+" $ / 5 min · modifier",command:new Command{Kind=CommandKind.PlanBudget,Target=a.Id}));rows.Add(new MenuEntry("Suspend plan","Suspendre le plan",command:new Command{Kind=CommandKind.Plan,Target=a.Id,Key="off"}));}
   }
   OperationsPanel("PRODUCTION PLAN","PLAN DE PRODUCTION",engine.PlanSummary(p,french),rows);planning=true;
  }
  void ShowBusinessChoices()
  {
   planning=false;OperationsPanel("WHAT SHOULD WE MAKE?","QUE FABRIQUER?",T("You can combine these routes. Compare customer demand before building capacity. Changing a product keeps its reserved batch and requires a tooling setup.","Vous pouvez combiner ces voies. Comparez la demande avant d'agrandir. Un changement conserve le lot réservé et exige un réglage d'outillage."),CampaignMenus.StrategyRows(engine));
  }
 }
}
