using System;
using System.Linq;
using System.Collections.Generic;
namespace UniversalPaperclipsXbox.Ascent
{
 // Explicit commissioning support. Catalog-only experimental branches remain visible
 // but cannot charge the player for an implementation that does not exist yet.
 public static class TechnologyOperations
 {
  static readonly HashSet<string> Supported=new HashSet<string>(("craft balance quality mining drills excavators dc scrdc ac scrac igbt brushless relay plc supervisory robotics air liquid coal oil gas solar wind hydro battery medium highvoltage fission resistive induction education college university phd math statistics project leadership hr functional matrix lean operations sales marketing sixsigma leed controltheory").Split(' '));
  public static bool Implemented(string id)=>Supported.Contains(id);
  public static bool Has(CampaignState s,string id)=>s.InstalledTechnologies.Contains(id);
  public static double Speed(CampaignState s,RecipeDef r)
  {
   double result=1;
   if(r.KW==0&&Has(s,"craft"))result*=1.12;
   if(Has(s,"balance")&&r.Machine!="plot")result*=1.12;
   if(r.Id=="mine"){if(Has(s,"mining"))result*=1.15;if(Has(s,"drills"))result*=1.5;if(Has(s,"excavators"))result*=1.7;}
   return result;
  }
  public static double PowerFactor(CampaignState s,RecipeDef r)
  {
   double factor=1;if(Has(s,"dc"))factor*=.97;if(Has(s,"ac"))factor*=.92;if(Has(s,"igbt"))factor*=.88;else if(Has(s,"scrac"))factor*=.97;
   if(r.Id=="reduce"||r.Id=="steel"){if(Has(s,"resistive"))factor*=.9;if(Has(s,"induction"))factor*=.8;}
   return factor/(Has(s,"highvoltage")?.99:Has(s,"medium")?.97:.94);
  }
  public static double ExtraKW(CampaignState s,RecipeDef r)=>r.Id=="mine"?(Has(s,"excavators")?12:Has(s,"drills")?4:0):0;
  public static double WearFactor(CampaignState s)=> (Has(s,"brushless")?.82:1)*(Has(s,"air")?.94:1)*(Has(s,"liquid")?.9:1);
  public static double Quality(CampaignState s)=> (Has(s,"quality")?5:0)+(Has(s,"statistics")?2:0)+(Has(s,"sixsigma")?5:0);
  public static double FatigueFactor(CampaignState s)=> (Has(s,"leadership")?.9:1)*(Has(s,"hr")?.88:1);
  public static double ResearchFactor(CampaignState s)=>1+(Has(s,"math")?.15:0)+(Has(s,"matrix")?.15:0);
  public static string Detail(TechnologyNode n,bool fr)
  {
   if(!Implemented(n.Id))return fr?"Connaissance et prérequis disponibles. Installation opérationnelle pas encore implantée dans ce jalon; aucun achat de conversion proposé.":"Knowledge and prerequisites are available. Operational commissioning is not implemented in this milestone; no retrofit purchase is offered.";
   var descriptions=new Dictionary<string,string[]>{
    {"craft",new[]{"Manual line speed +12%.","Vitesse des lignes manuelles +12 %."}},
    {"balance",new[]{"Machine cycle speed +12%; buffers can become bottlenecks.","Vitesse des cycles +12 %; surveillez les buffers."}},
    {"quality",new[]{"Inspection quality +5 points; offcut recovery +20%.","Qualité +5 points; récupération de chutes +20 %."}},
    {"mining",new[]{"Mine output +15%; deposit depletion is unchanged per batch.","Débit minier +15 %; même épuisement par lot."}},
    {"drills",new[]{"Mining speed ×1.5; requires 4 kW at the mine.","Vitesse minière ×1,5; exige 4 kW à la mine."}},
    {"excavators",new[]{"Mining speed ×1.7; mine load rises to 12 kW.","Vitesse minière ×1,7; charge minière de 12 kW."}},
    {"dc",new[]{"Powered-load efficiency improves 3%.","Consommation des charges motorisées réduite de 3 %."}},
    {"ac",new[]{"Powered-load energy demand falls 8% after retrofit.","Demande électrique réduite de 8 % après conversion."}},
    {"scrdc",new[]{"Allows adjustable speed without individual drive deliveries; faster means more wear and lower quality.","Vitesse réglable sans livraison par machine; accélérer accroît l'usure et diminue la qualité."}},
    {"scrac",new[]{"Adjustable speed and 3% lower load energy.","Vitesse réglable et consommation réduite de 3 %."}},
    {"igbt",new[]{"Replaces SCR efficiency benefit with 12% lower load energy.","Remplace le gain SCR par une réduction de consommation de 12 %."}},
    {"brushless",new[]{"Operating wear falls 18%.","Usure d'exploitation réduite de 18 %."}},
    {"plc",new[]{"Enables repeat-order sequencing per line. Queues still obey local stock, staff, power and storage.","Permet la répétition des commandes par ligne, sous contraintes de stock, personnel, énergie et stockage."}},
    {"supervisory",new[]{"Requests preventive maintenance below 40% condition; parts and available trades remain necessary.","Demande une maintenance préventive sous 40 % d'état; pièces et métiers disponibles requis."}},
    {"robotics",new[]{"Robotic production overhead falls from 1.2 to 1.0 kW per machine.","Charge robotique réduite de 1,2 à 1,0 kW par machine."}},
    {"relay",new[]{"Condition interlocks protect badly worn equipment from running.","Interverrouillages empêchant l'exploitation d'équipements très usés."}},
    {"air",new[]{"Wear falls 6%; each operating machine needs 0.2 kW for fans.","Usure réduite de 6 %; ventilateurs : 0,2 kW par machine active."}},
    {"liquid",new[]{"Wear falls another 10%; pump demand replaces fans at 0.4 kW per machine.","Usure réduite encore de 10 %; pompes de 0,4 kW par machine."}},
    {"battery",new[]{"Unlocks batteries: charge from actual surplus at 85% efficiency; 20 kWh capacity and 20 kW discharge limit.","Batteries : surplus réel, rendement de charge 85 %, capacité 20 kWh et décharge 20 kW."}},
    {"medium",new[]{"Distribution loss falls from 6% to 3%.","Pertes de distribution de 6 % à 3 %."}},
    {"highvoltage",new[]{"Distribution loss falls to 1%.","Pertes de distribution réduites à 1 %."}},
    {"math",new[]{"Research work +15% with the same paid staff.","Travail de recherche +15 %, même personnel rémunéré."}},
    {"matrix",new[]{"Research +15%; larger management wage burden.","Recherche +15 %; charge salariale de gestion accrue."}},
    {"project",new[]{"Construction work duration falls 15%; material hauling remains.","Durée des travaux réduite de 15 %; transport des matériaux conservé."}},
    {"lean",new[]{"Changeovers shorten 20%; recover 10% more offcut mass into useful product.","Changements de série réduits de 20 %; récupération de 10 % des chutes."}},
    {"operations",new[]{"One additional scheduled transport lane.","Une voie de transport planifiée supplémentaire."}},
    {"leadership",new[]{"Fatigue accumulation falls 10%.","Accumulation de fatigue réduite de 10 %."}},
    {"hr",new[]{"Fatigue falls another 12%; education is 15% faster.","Fatigue réduite de 12 % supplémentaires; études accélérées de 15 %."}},
    {"functional",new[]{"Maintenance orders complete 15% faster.","Ordres de maintenance exécutés 15 % plus vite."}},
    {"sales",new[]{"Regular customer demand +10%.","Demande régulière +10 %."}},
    {"marketing",new[]{"Demand +15% with an ongoing $4 per statement campaign expense.","Demande +15 %; campagne facturée 4 $ par état."}},
    {"statistics",new[]{"Process quality +2 points.","Qualité de procédé +2 points."}},
    {"sixsigma",new[]{"Quality +5 points and 10% offcut recovery.","Qualité +5 points et récupération de chutes +10 %."}},
    {"leed",new[]{"Service-related fatigue recovery improves; facilities still cost capital. No real certification is claimed.","Services améliorant la récupération; investissement requis. Aucune certification réelle revendiquée."}},
    {"controltheory",new[]{"High-speed operation loses less product quality.","Moins de perte de qualité à grande vitesse."}}
   };
   if(descriptions.TryGetValue(n.Id,out var d))return d[fr?1:0];
   if(n.Branch=="Energy")return fr?"Débloque une installation de production électrique, avec combustible, personnel, maintenance et limite de puissance propres.":"Unlocks a generating installation with its own fuel, staffing, maintenance and output constraints.";
   if(n.Branch=="Education")return fr?"Réduit la durée des études de 10 % par palier acquis; frais et salaires conservés.":"Reduces education duration 10% per commissioned tier; tuition and wages remain.";
   return fr?"Réduit la demande du chauffage électrique; la puissance reste nécessaire.":"Reduces electrical furnace demand; power remains necessary.";
  }
 }
}
