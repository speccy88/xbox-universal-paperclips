using System;
using System.Linq;
using System.Collections.Generic;
namespace UniversalPaperclipsXbox.Ascent
{
 public sealed class MenuEntry
 {
  public string En,Fr,DetailEn="",DetailFr="",Action="";public Command Command;
  public MenuEntry(string en,string fr,string action="",Command command=null){En=en;Fr=fr;Action=action;Command=command;}
 }
 public static class CampaignMenus
 {
  public static readonly string[] English={"Overview","Production","Construction","Workforce","Logistics","Utilities","Maintenance","Finance / Orders","Research","AI / Automation"};
  public static readonly string[] French={"Vue d'ensemble","Production","Construction","Personnel","Logistique","Services publics","Maintenance","Finances / Commandes","Recherche","IA / Automatisation"};
  static MenuEntry C(string en,string fr,CommandKind k,int target=0,string key="",decimal amount=1,int other=0)=>new MenuEntry(en,fr,"",new Command{Kind=k,Target=target,Key=key,Amount=amount,Other=other});
  public static List<MenuEntry> Rows(CampaignEngine e,int tab,int selected,bool full=false)
  {
   var rows=new List<MenuEntry>();var s=e.State;var a=e.Find(selected)??e.Depot;
   if(tab!=0&&tab!=2&&tab!=8&&tab!=9)rows.Add(new MenuEntry("Site: "+a.Site+" / "+Content.Building[a.Kind].En+" · choose next","Site : "+a.Site+" / "+Content.Building[a.Kind].Fr+" · suivant","asset"));
   switch(tab){
    case 0:
     rows.Add(new MenuEntry("Collect wire · 40 seconds","Récupérer du fil · 40 secondes",command:new Command{Kind=CommandKind.Work,Key="recover",Amount=5}){DetailEn="Find 2.5 kg of wire and 7.5 kg of reusable metal. This costs your time, not money. Let the work finish; you do not need to keep pressing A.",DetailFr="Trouvez 2,5 kg de fil et 7,5 kg de métal réutilisable. Cela prend du temps, mais ne coûte rien. Inutile d'appuyer sans arrêt sur A."});
     rows.Add(new MenuEntry("Make 250 paperclips","Fabriquer 250 trombones",command:new Command{Kind=CommandKind.Work,Key="handclips",Amount=5}){DetailEn="Use 0.5 kg of wire in five short jobs. The order takes about 50 seconds. Sell the finished clips to earn your first money.",DetailFr="Utilisez 0,5 kg de fil en cinq petites tâches, soit environ 50 secondes. Vendez les trombones terminés pour gagner de l'argent."});
     rows.Add(C("Subcontract labor · $2 / 20 s","Sous-traitance manuelle · 2 $ / 20 s",CommandKind.Work,key:"contract"));
     rows.Add(new MenuEntry("Sell finished paperclips","Vendre les trombones terminés","sellclips"){DetailEn="Sell clips currently in your yard, up to what customers want. The amount and price are shown before you choose. Sales never touch clips still being made.",DetailFr="Vendez les trombones présents dans votre cour, dans la limite de la demande. Quantité et prix sont affichés avant votre choix."});
     if(CampaignGuide.Simple(s,full)&&s.GuideSeen<s.GuideStage)rows.Add(new MenuEntry("NEW: "+CampaignGuide.Name(CampaignGuide.NewTab(s),false),"NOUVEAU : "+CampaignGuide.Name(CampaignGuide.NewTab(s),true),"visit:"+CampaignGuide.NewTab(s)));
     rows.Add(new MenuEntry("Strategic pause / resume","Pause stratégique / reprise","pausefactory"));
     rows.Add(new MenuEntry("Journey and reports","Parcours et rapports","journal"));break;
    case 1:
     if(s.InstalledTechnologies.Contains("plc"))rows.Add(C("PLC repeat orders: "+(a.RepeatOrders?"on":"off"),"Répétition par automate : "+(a.RepeatOrders?"oui":"non"),CommandKind.RepeatOrders,a.Id));
     rows.Add(C("Inspection: "+a.InspectQuality+" · +quality / slower","Inspection : "+(a.InspectQuality?"oui":"non")+" · +qualité / plus lent",CommandKind.InspectQuality,a.Id));
     rows.Add(C(a.Stopped?"Resume work":"Pause this machine",a.Stopped?"Reprendre le travail":"Mettre cette machine en pause",CommandKind.Stop,a.Id));
     foreach(var r in Content.Recipes.Where(r=>r.Machine==a.Kind&&r.Tech<=s.Tech))rows.Add(new MenuEntry(ProductLabel(r,false),ProductLabel(r,true),"",new Command{Kind=CommandKind.Queue,Target=a.Id,Key=r.Id,Amount=5}){DetailEn=RecipeText(r,false),DetailFr=RecipeText(r,true)});
     rows.Add(C("Adjust DC drive speed","Régler la vitesse CC",CommandKind.Speed,a.Id));rows.Add(C("Install delivered robot","Installer le robot livré",CommandKind.Automate,a.Id));break;
    case 2:
     foreach(var b in Content.Buildings.Where(b=>b.Id!="plot"&&b.Tech<=s.Tech&&(EnergyCatalog.Requirement(b.Id)==""||s.InstalledTechnologies.Contains(EnergyCatalog.Requirement(b.Id)))))rows.Add(new MenuEntry(b.En+" · $"+b.Cost,b.Fr+" · $"+b.Cost,"build:"+b.Id){DetailEn="Footprint "+b.Width+" plot(s), "+b.Material+" kg "+b.MaterialId+", storage "+b.Capacity+" kg. Construction uses personal labor.",DetailFr="Emprise "+b.Width+" terrain(s), "+b.Material+" kg "+b.MaterialId+", stockage "+b.Capacity+" kg. Travail personnel requis."});break;
    case 3:
     rows.Add(C("Toggle overtime · wage ×1.5","Heures supplémentaires · salaire ×1,5",CommandKind.Overtime));
     foreach(var w in s.Workers){var role=Content.Role[w.Role];rows.Add(C("Send "+(w.Role=="laborer"?"helper":role.En)+" #"+w.Id+" to "+Content.Building[a.Kind].En, "Affecter "+(w.Role=="laborer"?"l'aide":role.Fr)+" #"+w.Id+" : "+Content.Building[a.Kind].Fr,CommandKind.Assign,a.Id,other:w.Id));rows.Add(C("#"+w.Id+" release / rest","#"+w.Id+" libérer / repos",CommandKind.Assign,-1,other:w.Id));rows.Add(C("#"+w.Id+" further education (level "+w.Education+")","#"+w.Id+" études (niveau "+w.Education+")",CommandKind.Educate,w.Id));}
     foreach(var role in Content.Roles.Where(w=>w.Tech<=s.Tech))rows.Add(new MenuEntry("Hire "+(role.Id=="laborer"?"a helper":role.En)+" · $"+role.Hire,"Embaucher : "+(role.Id=="laborer"?"aide":role.Fr)+" · "+role.Hire+" $",command:new Command{Kind=CommandKind.Hire,Key=role.Id}){DetailEn="Recruitment $"+role.Hire+". Wages $"+role.Wage+" per active hour. They arrive after 15 seconds. Assign them to a suitable building; one person can only do one job at a time.",DetailFr="Recrutement : "+role.Hire+" $. Salaire : "+role.Wage+" $ par heure active. Arrivée après 15 secondes. Affectez la personne à un bâtiment adapté; une seule tâche à la fois."});break;
    case 4:
     foreach(string waste in new[]{"tailings","slag"})if(CampaignEngine.Get(a.Stock,waste)>0)rows.Add(C("Dispose "+waste+" · $0.05/kg","Évacuer "+Content.Item[waste].Fr+" · 0,05 $/kg",CommandKind.DisposeWaste,a.Id,waste,Math.Min(30,CampaignEngine.Get(a.Stock,waste))));
     rows.Add(new MenuEntry("Automatic dispatch: "+s.AutomaticShipping,"Expédition automatique : "+(s.AutomaticShipping?"oui":"non"),"shipping"));rows.Add(C("Connect selected site · $8","Raccorder le site · 8 $",CommandKind.Connect,a.Id));
     foreach(var i in Content.Items.Where(i=>CampaignEngine.Get(e.Depot.Stock,i.Id)>0&&a.Id!=0)){decimal q=Math.Min(CampaignEngine.Get(e.Depot.Stock,i.Id),Math.Min(e.Free(a),s.Tech<2?8:30)/i.Mass);if(i.Unit=="pc")q=Math.Floor(q);if(q>0)rows.Add(C("Deliver "+q.ToString("0.##")+" "+i.En,"Livrer "+q.ToString("0.##")+" "+i.Fr,CommandKind.Transfer,0,i.Id,q,a.Id));}break;
    case 5:
     rows.Add(C("Connect / disconnect electrical load","Raccorder / isoler la charge électrique",CommandKind.Power,a.Id));rows.Add(C("Cycle load priority ("+a.Priority+")","Priorité de charge ("+a.Priority+")",CommandKind.Priority,a.Id));rows.Add(C("Buy fuel · 10 kg / $10","Acheter du combustible · 10 kg / 10 $",CommandKind.Buy,key:"fuel",amount:10));break;
    case 6:
     foreach(string mode in new[]{"inspect","corrective","preventive","improve"})rows.Add(C(mode+" maintenance · "+a.Fault,(mode=="inspect"?"Inspection":mode=="corrective"?"Correction":mode=="preventive"?"Prévention":"Amélioration")+" · "+a.Fault,CommandKind.Repair,a.Id,mode));
     rows.Add(new MenuEntry("Maintenance work orders","Ordres de maintenance","maintenance"));break;
    case 7:
     rows.Add(new MenuEntry("Financial statements / lifetime", "États financiers / cumul", "accounts"));rows.Add(new MenuEntry("Last five-minute statement", "Dernier état de cinq minutes", "period"));rows.Add(C("Maintenance reserve: $"+s.MaintenanceReserve+" · cycle 0–200", "Réserve de maintenance : "+s.MaintenanceReserve+" $ · régler",CommandKind.Reserve));
     foreach(var order in s.CustomerOrders)rows.Add(C("Deliver customer order: "+order.Id+" · quality ≥"+order.MinimumQuality,"Livrer la commande : "+order.Id+" · qualité ≥"+order.MinimumQuality,CommandKind.FulfillOrder,a.Id,key:order.Id));
     foreach(var offer in CommerceCatalog.Offers.Where(o=>o.Era<=s.Tech&&!s.AcceptedOffers.Contains(o.Id)))rows.Add(new MenuEntry(offer.En+" · "+offer.Quantity+" "+offer.Product,offer.Fr+" · "+offer.Quantity+" "+Content.Item[offer.Product].Fr,"order:"+offer.Id){DetailEn="5 active minutes; minimum quality "+offer.Quality+"; price ×"+offer.Premium+"; 5% cancellation charge.",DetailFr="5 minutes actives; qualité minimale "+offer.Quality+"; prix ×"+offer.Premium+"; frais d’annulation de 5 %."});
     foreach(var i in Content.Items.Where(i=>i.Sell>0&&CampaignEngine.Get(a.Stock,i.Id)>0)){decimal q=Math.Min(CampaignEngine.Get(a.Stock,i.Id),i.Unit=="pc"?50:10);rows.Add(C("Sell "+q+" "+i.En+" · $"+(Math.Round(q*i.Sell,2)),"Vendre "+q+" "+i.Fr+" · $"+(Math.Round(q*i.Sell,2)),CommandKind.Sell,a.Id,i.Id,q));}
     foreach(var i in Content.Items.Where(i=>i.Buy>0)){decimal q=i.Unit=="pc"?1:5;rows.Add(C("Buy "+q+" "+i.En+" · $"+(Math.Round(q*i.Buy,2)),"Acheter "+q+" "+i.Fr+" · $"+(Math.Round(q*i.Buy,2)),CommandKind.Buy,a.Id,key:i.Id,amount:q));}
     rows.Add(C("Borrow $300 · $6 fee + 1% / 5 min","Emprunter 300 $ · frais 6 $ + 1 % / 5 min",CommandKind.Investor));rows.Add(C("Repay loan (up to $50)","Rembourser l’emprunt (max. 50 $)",CommandKind.Dividend));rows.Add(C("Invest $50 cash · 0.25% / 5 min","Placer 50 $ · 0,25 % / 5 min",CommandKind.InvestTreasury,amount:50));rows.Add(C("Withdraw $50 treasury investment","Retirer 50 $ du placement",CommandKind.RedeemTreasury,amount:50));rows.Add(C("Owner distribution · $25 retained profit","Distribution au propriétaire · bénéfice conservé de 25 $",CommandKind.OwnerDraw));rows.Add(C("Resell empty asset · 40% value","Revendre l'équipement vide · 40 %",CommandKind.Demolish,a.Id));break;
    case 8:
     rows.Add(new MenuEntry(s.Tech==0?"Unlock workshop · $25":"Develop the next invention",s.Tech==0?"Débloquer l'atelier · 25 $":"Développer la prochaine invention","",new Command{Kind=CommandKind.Research}){DetailEn=e.ResearchNeeds(false),DetailFr=e.ResearchNeeds(true)});
     rows.Add(new MenuEntry("Open branching technology tree","Ouvrir l'arbre technologique","tree"));
     foreach(string id in s.Technologies.Where(x=>!s.InstalledTechnologies.Contains(x)&&TechnologyOperations.Implemented(x))){var n=TechnologyTree.ById[id];rows.Add(C("Commission: "+n.En+" · $"+n.Funding/2,"Mise en service : "+n.Fr+" · $"+n.Funding/2,CommandKind.InstallTechnology,key:id));}break;
    case 9:
     rows.Add(new MenuEntry("Review recommendations","Examiner les recommandations","recommend"));rows.Add(C("Delegate one domain ("+s.Delegated+"/3)","Déléguer un domaine ("+s.Delegated+"/3)",CommandKind.Delegate));rows.Add(C("Withdraw one delegated domain","Retirer une délégation",CommandKind.Withdraw));rows.Add(new MenuEntry("Select a site for isolation","Choisir un site à isoler","asset"));rows.Add(C("Isolate / reconnect site "+a.Site,"Isoler / raccorder le site "+a.Site,CommandKind.Isolate,a.Id));rows.Add(new MenuEntry("Ratify autonomous mandate — irreversible","Ratifier le mandat autonome — irréversible","commit"));break;
   }
   rows=CampaignGuide.Filter(e,tab,rows,full);
   if(s.Phase>=6)foreach(var row in rows.Where(x=>x.Command!=null||x.Action.StartsWith("build:")||x.Action.StartsWith("order:")||x.Action=="commit"||x.Action=="shipping"||x.Action=="sellclips")){
    row.En="[OBSERVER] "+row.En;row.Fr="[OBSERVATEUR] "+row.Fr;
    row.DetailEn="Managed by autonomous operations. Statistics, pause, Options, checkpoint and exit remain available.";
    row.DetailFr="Gestion autonome. Statistiques, pause, Options, point de contrôle et sortie restent accessibles.";
    row.Action="locked";row.Command=null;
   }
   return rows;
  }
  public static decimal ClipsToSell(CampaignEngine e)=>Math.Min(CampaignEngine.Get(e.Depot.Stock,"clips"),Math.Max(0,e.MarketDemand(Content.Item["clips"])-CampaignEngine.Get(e.State.MarketSold,"clips")));
  public static decimal ClipSaleValue(CampaignEngine e)=>Math.Round(ClipsToSell(e)*Content.Item["clips"].Sell*Math.Min(1,CampaignEngine.Quality(e.Depot,"clips")/80),2,MidpointRounding.AwayFromZero);
  static string ProductLabel(RecipeDef r,bool fr){var output=r.Output.First();var item=Content.Item[output.Key];return (fr?"Fabriquer ":"Make ")+(output.Value*5).ToString("N0",System.Globalization.CultureInfo.GetCultureInfo(fr?"fr-CA":"en-US"))+" "+(item.Unit=="kg"?"kg ":"")+(fr?item.Fr:item.En);}
  public static string RecipeText(RecipeDef r,bool fr)=>string.Join(" + ",r.Input.Select(x=>x.Value+" "+Content.Item[x.Key].Unit+" "+(fr?Content.Item[x.Key].Fr:Content.Item[x.Key].En)))+" → "+string.Join(" + ",r.Output.Select(x=>x.Value+" "+Content.Item[x.Key].Unit+" "+(fr?Content.Item[x.Key].Fr:Content.Item[x.Key].En)))+" · "+r.Seconds+" s · "+r.KW+" kW · "+(r.Role=="personal"?(fr?"travail personnel":"personal labor"):(fr?Content.Role[r.Role].Fr:Content.Role[r.Role].En));
  public static string Status(string code,bool fr){if(!fr)return code;switch(code){case "depleted":return "gisement épuisé";case "weather":return "météo défavorable";case "charging":return "en charge";case "discharging":return "en décharge";case "running":return "en marche";case "input":return "intrants manquants";case "staff":return "personnel absent";case "power":return "puissance insuffisante";case "storage":return "stockage plein";case "construction":return "en construction";case "setup":return "changement de série";case "failed":return "en panne";case "maintenance":return "maintenance";case "idle":return "sans commande";case "interlock":return "interverrouillage";case "building":return "construction manuelle";case "stopped":return "arrêté";default:return code;}}
 }
}
