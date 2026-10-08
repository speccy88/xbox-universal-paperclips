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
  public static List<MenuEntry> Rows(CampaignEngine e,int tab,int selected)
  {
   var rows=new List<MenuEntry>();var s=e.State;var a=e.Find(selected)??e.Depot;
   if(tab!=0&&tab!=2&&tab!=8&&tab!=9)rows.Add(new MenuEntry("Site: "+a.Site+" / "+Content.Building[a.Kind].En+" · choose next","Site : "+a.Site+" / "+Content.Building[a.Kind].Fr+" · suivant","asset"));
   switch(tab){
    case 0:
     rows.Add(C("Recover scrap · 5 batches","Récupérer des rebuts · 5 lots",CommandKind.Work,key:"recover",amount:5));
     rows.Add(C("Hand-form clips · 5 batches","Former des trombones · 5 lots",CommandKind.Work,key:"handclips",amount:5));
     rows.Add(C("Subcontract labor · $2 / 20 s","Sous-traitance manuelle · 2 $ / 20 s",CommandKind.Work,key:"contract"));
     rows.Add(C("Sell 50 clips · $3","Vendre 50 trombones · 3 $",CommandKind.Sell,key:"clips",amount:50));
     rows.Add(new MenuEntry("Strategic pause / resume","Pause stratégique / reprise","pausefactory"));
     rows.Add(new MenuEntry("Journey and reports","Parcours et rapports","journal"));break;
    case 1:
     rows.Add(C(a.Stopped?"Resume asset":"Stop asset",a.Stopped?"Redémarrer":"Arrêter",CommandKind.Stop,a.Id));
     foreach(var r in Content.Recipes.Where(r=>r.Machine==a.Kind&&r.Tech<=s.Tech))rows.Add(new MenuEntry(r.En+" · queue 5",r.Fr+" · 5 lots","",new Command{Kind=CommandKind.Queue,Target=a.Id,Key=r.Id,Amount=5}){DetailEn=RecipeText(r,false),DetailFr=RecipeText(r,true)});
     rows.Add(C("Adjust DC drive speed","Régler la vitesse CC",CommandKind.Speed,a.Id));rows.Add(C("Install delivered robot","Installer le robot livré",CommandKind.Automate,a.Id));break;
    case 2:
     foreach(var b in Content.Buildings.Where(b=>b.Id!="plot"&&b.Tech<=s.Tech))rows.Add(new MenuEntry(b.En+" · $"+b.Cost,b.Fr+" · $"+b.Cost,"build:"+b.Id){DetailEn="Footprint "+b.Width+" plot(s), "+b.Material+" kg "+b.MaterialId+", storage "+b.Capacity+" kg. Construction uses personal labor.",DetailFr="Emprise "+b.Width+" terrain(s), "+b.Material+" kg "+b.MaterialId+", stockage "+b.Capacity+" kg. Travail personnel requis."});break;
    case 3:
     rows.Add(C("Toggle overtime · wage ×1.5","Heures supplémentaires · salaire ×1,5",CommandKind.Overtime));
     foreach(var w in s.Workers){var role=Content.Role[w.Role];rows.Add(C("#"+w.Id+" "+role.En+" → selected asset", "#"+w.Id+" "+role.Fr+" → équipement choisi",CommandKind.Assign,a.Id,other:w.Id));rows.Add(C("#"+w.Id+" release / rest","#"+w.Id+" libérer / repos",CommandKind.Assign,-1,other:w.Id));rows.Add(C("#"+w.Id+" further education (level "+w.Education+")","#"+w.Id+" études (niveau "+w.Education+")",CommandKind.Educate,w.Id));}
     foreach(var role in Content.Roles.Where(w=>w.Tech<=s.Tech))rows.Add(C("Recruit "+role.En+" · $"+role.Hire+" + $"+role.Wage+"/h","Recruter : "+role.Fr+" · $"+role.Hire+" + $"+role.Wage+"/h",CommandKind.Hire,key:role.Id));break;
    case 4:
     rows.Add(new MenuEntry("Automatic dispatch: "+s.AutomaticShipping,"Expédition automatique : "+s.AutomaticShipping,"shipping"));rows.Add(C("Connect selected site · $8","Raccorder le site · 8 $",CommandKind.Connect,a.Id));
     foreach(var i in Content.Items.Where(i=>CampaignEngine.Get(e.Depot.Stock,i.Id)>0&&a.Id!=0)){decimal q=Math.Min(CampaignEngine.Get(e.Depot.Stock,i.Id),Math.Min(e.Free(a),s.Tech<2?8:30)/i.Mass);if(q>0)rows.Add(C("Deliver "+q.ToString("0.##")+" "+i.En,"Livrer "+q.ToString("0.##")+" "+i.Fr,CommandKind.Transfer,0,i.Id,q,a.Id));}break;
    case 5:
     rows.Add(C("Connect / disconnect electrical load","Raccorder / isoler la charge électrique",CommandKind.Power,a.Id));rows.Add(C("Cycle load priority ("+a.Priority+")","Priorité de charge ("+a.Priority+")",CommandKind.Priority,a.Id));rows.Add(C("Buy fuel · 10 kg / $10","Acheter du combustible · 10 kg / 10 $",CommandKind.Buy,key:"fuel",amount:10));break;
    case 6:
     foreach(string mode in new[]{"inspect","corrective","preventive","improve"})rows.Add(C(mode+" maintenance · "+a.Fault,(mode=="inspect"?"Inspection":mode=="corrective"?"Correction":mode=="preventive"?"Prévention":"Amélioration")+" · "+a.Fault,CommandKind.Repair,a.Id,mode));
     rows.Add(new MenuEntry("Maintenance work orders","Ordres de maintenance","maintenance"));break;
    case 7:
     rows.Add(new MenuEntry("Financial statements / lifetime", "États financiers / cumul", "accounts"));rows.Add(new MenuEntry("Last five-minute statement", "Dernier état de cinq minutes", "period"));rows.Add(C("Maintenance reserve: $"+s.MaintenanceReserve+" · cycle 0–200", "Réserve de maintenance : "+s.MaintenanceReserve+" $ · régler",CommandKind.Reserve));
     foreach(var i in Content.Items.Where(i=>i.Sell>0&&CampaignEngine.Get(a.Stock,i.Id)>0)){decimal q=Math.Min(CampaignEngine.Get(a.Stock,i.Id),i.Unit=="pc"?50:10);rows.Add(C("Sell "+q+" "+i.En+" · $"+(q*i.Sell),"Vendre "+q+" "+i.Fr+" · $"+(q*i.Sell),CommandKind.Sell,a.Id,i.Id,q));}
     foreach(var i in Content.Items.Where(i=>i.Buy>0)){decimal q=i.Unit=="pc"?1:5;rows.Add(C("Buy "+q+" "+i.En+" · $"+(q*i.Buy),"Acheter "+q+" "+i.Fr+" · $"+(q*i.Buy),CommandKind.Buy,a.Id,key:i.Id,amount:q));}
     rows.Add(C("Borrow $300 · $6 fee + 1% / 5 min","Emprunter 300 $ · frais 6 $ + 1 % / 5 min",CommandKind.Investor));rows.Add(C("Repay loan (up to $50)","Rembourser l’emprunt (max. 50 $)",CommandKind.Dividend));rows.Add(C("Invest $50 cash · 0.25% / 5 min","Placer 50 $ · 0,25 % / 5 min",CommandKind.InvestTreasury,amount:50));rows.Add(C("Withdraw $50 treasury investment","Retirer 50 $ du placement",CommandKind.RedeemTreasury,amount:50));rows.Add(C("Owner distribution · $25 retained profit","Distribution au propriétaire · bénéfice conservé de 25 $",CommandKind.OwnerDraw));rows.Add(C("Resell empty asset · 40% value","Revendre l'équipement vide · 40 %",CommandKind.Demolish,a.Id));break;
    case 8:
     rows.Add(new MenuEntry("Commission next industrial capability","Valider la capacité industrielle suivante","",new Command{Kind=CommandKind.Research}){DetailEn=e.ResearchNeeds(false),DetailFr=e.ResearchNeeds(true)});
     rows.Add(new MenuEntry("Open branching technology tree","Ouvrir l'arbre technologique","tree"));
     foreach(string id in s.Technologies.Where(x=>!s.InstalledTechnologies.Contains(x))){var n=TechnologyTree.ById[id];rows.Add(C("Commission: "+n.En+" · $"+n.Funding/2,"Mise en service : "+n.Fr+" · $"+n.Funding/2,CommandKind.InstallTechnology,key:id));}break;
    case 9:
     rows.Add(new MenuEntry("Review recommendations","Examiner les recommandations","recommend"));rows.Add(C("Delegate one domain ("+s.Delegated+"/3)","Déléguer un domaine ("+s.Delegated+"/3)",CommandKind.Delegate));rows.Add(C("Withdraw one delegated domain","Retirer une délégation",CommandKind.Withdraw));rows.Add(new MenuEntry("Select a site for isolation","Choisir un site à isoler","asset"));rows.Add(C("Isolate / reconnect site "+a.Site,"Isoler / raccorder le site "+a.Site,CommandKind.Isolate,a.Id));rows.Add(new MenuEntry("Ratify autonomous mandate — irreversible","Ratifier le mandat autonome — irréversible","commit"));break;
   }
   return rows;
  }
  public static string RecipeText(RecipeDef r,bool fr)=>string.Join(" + ",r.Input.Select(x=>x.Value+" "+Content.Item[x.Key].Unit+" "+(fr?Content.Item[x.Key].Fr:Content.Item[x.Key].En)))+" → "+string.Join(" + ",r.Output.Select(x=>x.Value+" "+Content.Item[x.Key].Unit+" "+(fr?Content.Item[x.Key].Fr:Content.Item[x.Key].En)))+" · "+r.Seconds+" s · "+r.KW+" kW · "+r.Role;
  public static string Status(string code,bool fr){if(!fr)return code;switch(code){case "running":return "en marche";case "input":return "intrants manquants";case "staff":return "personnel absent";case "power":return "puissance insuffisante";case "storage":return "stockage plein";case "construction":return "en construction";case "setup":return "changement de série";case "failed":return "en panne";case "maintenance":return "maintenance";case "idle":return "sans commande";case "interlock":return "interverrouillage";case "building":return "construction manuelle";case "stopped":return "arrêté";default:return code;}}
 }
}
