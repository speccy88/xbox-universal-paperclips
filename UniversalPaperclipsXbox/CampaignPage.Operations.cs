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
  bool planning,advising;string policyView="";
  void ShowAdvice()
  {
   planning=false;policyView="";advising=true;
   var choices=engine.Recommendations().Select(a=>new MenuEntry("#"+engine.Find(a.AssetId).Site+" · "+a.En,"#"+engine.Find(a.AssetId).Site+" · "+a.Fr,command:a.Command){DetailEn=a.ReasonEn+"\nImmediate cash change: "+Money(a.CashChange)+". This addresses one blocker, not a profit forecast. Other constraints still apply. Revalidated when accepted.",DetailFr=a.ReasonFr+"\nVariation immédiate de trésorerie : "+Money(a.CashChange)+". Ceci traite un blocage, sans prévoir de bénéfice. Les autres contraintes restent. Validation à l'acceptation."}).ToList();
   choices.Add(new MenuEntry("Inspect authority and recent decisions","Examiner l'autorité et les décisions récentes","authorityhistory"));
   OperationsPanel("ASSISTANCE — YOUR DECISION","ASSISTANCE — VOTRE DÉCISION",T("X accepts one proposal. Y explains cause and cash. B declines. No applicable proposal means no change is recommended.","X accepte une proposition. Y explique cause et coût. B refuse. Sans proposition applicable, aucun changement conseillé."),choices);
  }
  void ShowExceptions()
  {
   advising=false;planning=false;policyView="";
   var rows=new List<MenuEntry>();
   foreach(var a in engine.State.Assets.Where(a=>a.Id!=0&&a.Construction==0&&a.Status!="running"&&a.Status!="idle").OrderByDescending(a=>a.Fault!="").ThenByDescending(a=>a.Priority).ThenBy(a=>a.Id).Take(12)){
    var d=engine.Diagnose(a,fullMenus);rows.Add(new MenuEntry("#"+a.Site+" · "+CampaignMenus.Status(a.Status,false),"#"+a.Site+" · "+CampaignMenus.Status(a.Status,true),"diagnose:"+a.Id){DetailEn=d.En,DetailFr=d.Fr});
   }
   OperationsPanel("WHAT NEEDS ATTENTION?","QUE FAUT-IL SURVEILLER?",T("Live stop causes, highest priority first. X explains a site and opens its available solutions.","Causes d'arrêt actuelles, priorité haute d'abord. X explique le site et ouvre ses solutions disponibles."),rows);
  }
  void OperationsPanel(string en,string fr,string body,List<MenuEntry> choices)
  {
   customers=false;tree=false;details=true;report=false;TechnologyWindow.Visibility=Visibility.Collapsed;MenuWindow.Visibility=Visibility.Visible;
   MenuTitle.Text=T(en,fr);DescriptionText.Text=T("Work continues. Y explains a choice; B returns.","Le travail continue. Y explique un choix; B revient.");
   entries=choices;entries.Add(new MenuEntry("Back","Retour","back"));selected=0;PresentRows();
   ActionsPanel.Children.Insert(0,new TextBlock{Text=body,TextWrapping=TextWrapping.Wrap,FontSize=30,FontFamily=BodyFont,Margin=new Thickness(0,8,0,16)});MenuScroll.ChangeView(null,0,null,true);RefreshDesktop();
  }
  void ShowDiagnosis()
  {
   advising=false;planning=false;var a=engine.Find(assetId)??engine.Depot;var d=engine.Diagnose(a,fullMenus);
   OperationsPanel("WHAT IS HOLDING UP WORK?","QU'EST-CE QUI BLOQUE?",french?d.Fr:d.En,d.Choices);
  }
  void ShowPlans()
  {
   bool retain=planning;int oldChoice=selected;policyView="";
   var a=engine.Find(assetId)??engine.Depot;var p=engine.PlanFor(a.Id);var rows=new List<MenuEntry>();
   if(a.Id!=0&&Ascent.Content.Recipe.ContainsKey(a.Recipe)){
    int target=p?.TargetBatches??5;
    foreach(int mode in Enumerable.Range(0,engine.State.Tech>=1?3:2))rows.Add(new MenuEntry(mode==0?"Use existing materials":mode==1?"Also buy missing inputs":"Also sell unpromised output",mode==0?"Utiliser les matériaux disponibles":mode==1?"Acheter aussi les intrants manquants":"Vendre aussi les produits non promis",command:new Command{Kind=CommandKind.Plan,Target=a.Id,Key=a.Recipe,Amount=target,Other=mode}){DetailEn="Orders one batch at a time up to the factory-wide target. Purchases have a shared per-site cap across setting changes; cash for five minutes of wages and the maintenance reserve stays protected. Automatic sales respect market limits and customer promises. Manual product orders suspend this plan.",DetailFr="Commande un lot à la fois jusqu'à la cible de toute l'usine. Les achats respectent un plafond par site, même si les réglages changent. Cinq minutes de salaires et la réserve de maintenance sont protégées. Les ventes respectent quotas et promesses. Une commande manuelle suspend le plan."});
    if(p!=null){rows.Add(new MenuEntry("Target: "+target+" batches · change","Cible : "+target+" lots · modifier",command:new Command{Kind=CommandKind.Plan,Target=a.Id,Key=a.Recipe,Amount=target==2?5:target==5?10:2,Other=p.Sell?2:p.Purchase?1:0}));rows.Add(new MenuEntry("Purchase cap: $"+p.Budget+" / 5 min · change","Plafond d'achat : "+p.Budget+" $ / 5 min · modifier",command:new Command{Kind=CommandKind.PlanBudget,Target=a.Id}));rows.Add(new MenuEntry("Suspend plan","Suspendre le plan",command:new Command{Kind=CommandKind.Plan,Target=a.Id,Key="off"}));}
   }
   string summary=engine.PlanSummary(p,french);foreach(var row in rows){row.DetailEn=engine.PlanSummary(p,false)+"\n"+row.DetailEn;row.DetailFr=engine.PlanSummary(p,true)+"\n"+row.DetailFr;}
   OperationsPanel("PRODUCTION PLAN","PLAN DE PRODUCTION",summary.Split('\n')[0]+"\n"+T("Y: stock target, cash protection and spending.","Y : cible de stock, réserve et dépenses."),rows);planning=true;if(retain){selected=Math.Min(oldChoice,entries.Count-1);Focus();}
  }
  void ShowBusinessChoices()
  {
   planning=false;OperationsPanel("WHAT SHOULD WE MAKE?","QUE FABRIQUER?",T("You can combine these routes. Compare customer demand before building capacity. Changing a product keeps its reserved batch and requires a tooling setup.","Vous pouvez combiner ces voies. Comparez la demande avant d'agrandir. Un changement conserve le lot réservé et exige un réglage d'outillage."),CampaignMenus.StrategyRows(engine));
  }
  void ShowPolicy(string kind)
  {
   bool retain=policyView==kind;int oldChoice=selected;planning=false;policyView=kind;var rules=engine.State.Rules;var rows=new List<MenuEntry>();string body;
   if(kind=="staff"){
    body=T("Save the roles in your current shift. Rested, unassigned people cover those roles as workers tire. No one is hired automatically. Wages continue during travel and rest. A manual assignment suspends coverage.","Enregistrez les postes de l'équipe actuelle. Des personnes libres et reposées prennent le relais. Aucun recrutement automatique. Salaires maintenus pendant déplacement et repos. Une affectation manuelle suspend la couverture.")+"\n"+T("Coverage: ","Couverture : ")+(rules.Staffing?T("on","active"):T("off","inactive"))+" · "+rules.Pattern.Count+T(" saved roles"," postes enregistrés");
    rows.Add(new MenuEntry("Save current shift and enable coverage","Enregistrer l'équipe et activer la couverture",command:new Command{Kind=CommandKind.StaffPattern,Key="save"}));
    if(rules.Pattern.Count>0)rows.Add(new MenuEntry(rules.Staffing?"Suspend coverage":"Resume saved coverage",rules.Staffing?"Suspendre la couverture":"Reprendre la couverture",command:new Command{Kind=CommandKind.StaffPattern,Key=rules.Staffing?"off":"on"}));
   }else{
    string[] en={"Manual","Failures only","Balanced: below 35% condition","Preventive: below 65% condition"},fr={"Manuelle","Pannes seulement","Équilibrée : état sous 35 %","Préventive : état sous 65 %"};
    body=T("Earlier repairs use more parts and planned downtime; later repairs risk breakdowns. Skilled, free staff and local parts are always required. Automatic parts purchases preserve your cash reserve and wage allowance.","Réparer tôt consomme des pièces et du temps planifié; réparer tard risque la panne. Personnel qualifié libre et pièces locales toujours requis. Les achats protègent réserve et provision salariale.")+"\n"+T("Parts spent this 5-minute window: ","Pièces payées dans ces 5 minutes : ")+Money(rules.RepairSpent)+" / "+Money(rules.RepairBudget);
    rows.Add(new MenuEntry("Policy: "+en[rules.Maintenance]+" · change","Règle : "+fr[rules.Maintenance]+" · modifier",command:new Command{Kind=CommandKind.MaintenancePolicy,Key="mode"}));
    rows.Add(new MenuEntry("Parts cap: "+Money(rules.RepairBudget)+" / 5 min · change","Plafond pièces : "+Money(rules.RepairBudget)+" / 5 min · modifier",command:new Command{Kind=CommandKind.MaintenancePolicy,Key="budget"}));
    foreach(var m in engine.State.Maintenance.Where(m=>m.Status=="queued").OrderByDescending(m=>m.Priority).ThenBy(m=>m.Id).Take(20))rows.Add(new MenuEntry("Site "+engine.Find(m.AssetId)?.Site+" · "+m.Trade+" · priority "+m.Priority,"Site "+engine.Find(m.AssetId)?.Site+" · "+Ascent.Content.Role[m.Trade].Fr+" · priorité "+m.Priority,command:new Command{Kind=CommandKind.RepairPriority,Target=m.Id}){DetailEn="X cycles priority 0–2. Highest priority starts first when matching staff and parts are available. A repair already in progress is not interrupted.",DetailFr="X règle la priorité de 0 à 2. La plus haute commence d'abord si personnel et pièces sont disponibles. Une réparation en cours n'est pas interrompue."});
   }
   foreach(var row in rows){row.DetailEn=body+"\n"+row.DetailEn;row.DetailFr=body+"\n"+row.DetailFr;}
   string compact=kind=="staff"?T("Coverage: ","Couverture : ")+(rules.Staffing?T("on","active"):T("off","inactive"))+" · "+rules.Pattern.Count+T(" saved roles. No automatic hiring."," postes. Aucun recrutement automatique."):T("Parts spent: ","Pièces payées : ")+Money(rules.RepairSpent)+" / "+Money(rules.RepairBudget)+T(" in 5 active minutes."," en 5 minutes actives.");
   OperationsPanel(kind=="staff"?"SHIFT COVERAGE":"MAINTENANCE POLICY",kind=="staff"?"COUVERTURE DES POSTES":"RÈGLE DE MAINTENANCE",compact+"\n"+T("Y explains costs and exceptions.","Y explique coûts et exceptions."),rows);if(retain){selected=Math.Min(oldChoice,entries.Count-1);Focus();}
  }
 }
}
