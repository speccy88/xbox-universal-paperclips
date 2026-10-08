using System;
using System.Collections.Generic;
using System.Linq;
namespace UniversalPaperclipsXbox.Ascent
{
 public sealed class TechnologyNode
 {
  public string Id,En,Fr,Branch,Effect,Tradeoff,TradeoffFr;public string[] Parents;public int Era,Education;public decimal Funding;public double Work;
 }
 public static partial class TechnologyTree
 {
  // Research work is person-seconds in an operating lab, not a mandatory real-world clock.
  static TechnologyNode N(string id,string en,string fr,string branch,int era,string parents,string effect,string trade,string tradeFr,int education=1)=>new TechnologyNode{Id=id,En=en,Fr=fr,Branch=branch,Era=era,Parents=parents==""?new string[0]:parents.Split(','),Effect=effect,Tradeoff=trade,TradeoffFr=tradeFr,Education=education,Funding=80+era*era*65,Work=120+era*100};
  public static readonly TechnologyNode[] Nodes=new[]{
   N("craft","Toolmaking & skilled work","Outillage et métiers","Production",1,"","labor","Training costs time and wages; improves manual lines.","Formation et salaires; améliore les lignes manuelles."),
   N("balance","Balanced assembly stations","Équilibrage des postes","Production",1,"craft","throughput","More throughput increases material and logistics demand.","Le débit accru augmente les besoins logistiques."),
   N("quality","Metrology & waste recovery","Métrologie et récupération","Production",2,"craft","quality","Slower inspection reduces scrap and rework.","Inspection plus lente, moins de rebut."),
   N("mining","Mining survey & cart systems","Prospection et chariots","Extraction",2,"","mine","Larger extraction competes with maintenance and transport.","Extraction accrue : plus de transport et maintenance."),
   N("drills","Powered drills and loaders","Foreuses et chargeuses","Extraction",3,"mining,dc","mine","Powered extraction adds electrical load and wear.","Extraction motorisée : charge et usure accrues."),
   N("excavators","Excavators & haul trucks","Excavatrices et camions","Extraction",4,"drills,ac","mine","Capital-intensive; high output needs handling capacity.","Capital élevé; débit nécessitant de la manutention."),
   N("dc","DC motors & low voltage","Moteurs CC et basse tension","Motors",2,"","motor","Brush maintenance; economical for small installations.","Entretien des balais; adapté aux petites installations."),
   N("scrdc","SCR DC speed control","Commande CC à thyristors","Motors",3,"dc,transistors","drive","Adjustable speed increases wear at high settings.","Vitesse réglable; usure accrue à forte vitesse."),
   N("ac","AC induction motors","Moteurs asynchrones CA","Motors",3,"dc","motor","Retrofit and power-network upgrades cost capital.","Conversion et réseau demandent du capital."),
   N("scrac","SCR AC converters","Convertisseurs CA à thyristors","Motors",4,"ac,scrdc","drive","High-power control with harmonics and cooling demand.","Commande de puissance : harmoniques et refroidissement."),
   N("igbt","IGBT variable-frequency drives","Variateurs IGBT","Motors",5,"scrac,ic","drive","Efficient control needs trained electronics maintenance.","Commande efficace; entretien électronique qualifié."),
   N("brushless","Brushless excitation","Excitation sans balais","Motors",5,"ac,igbt","reliability","Higher retrofit cost; fewer brush-related stoppages.","Conversion coûteuse; moins d'arrêts liés aux balais."),
   N("relay","Relay logic & interlocks","Relais et interverrouillages","Electronics",2,"dc","reliability","Hardwired sequencing requires longer changeovers.","Séquences câblées : changements plus longs."),
   N("plc","Programmable logic controllers","Automates programmables","Electronics",5,"relay,pcb,c","sequencing","Repeat orders reduce administration but can fill buffers; a line still needs staff, power and materials.","La répétition réduit l'administration, mais peut saturer les buffers; personnel, énergie et matières requis."),
   N("supervisory","Supervisory condition monitoring","Supervision et suivi d'état","Electronics",6,"plc,ethernet","maintenance","Automatically requests preventive work at 40% condition; repairs still need trades, parts and downtime.","Demande une prévention à 40 % d'état; métiers, pièces et arrêts restent nécessaires."),
   N("robotics","Efficient robotic handling","Manutention robotique efficace","Production",7,"supervisory,igbt","robotics","Reduces each robotic production load from 1.2 to 1.0 kW; conversion hardware is still purchased or manufactured.","Charge robotique réduite de 1,2 à 1,0 kW par ligne; robots à acheter ou fabriquer."),
   N("tubes","Vacuum-tube electronics","Électronique à tubes","Electronics",2,"","compute","Bulky and power hungry; foundation for computation.","Encombrant et énergivore; bases du calcul."),
   N("transistors","Transistor electronics","Électronique à transistors","Electronics",3,"tubes","compute","More compact, but requires skilled diagnosis.","Plus compact; diagnostic spécialisé."),
   N("wirewrap","Wire-wrapped control prototypes","Prototypes à fils enroulés","Electronics",3,"transistors","quality","Flexible prototyping; labor-intensive assembly.","Prototypes flexibles; assemblage manuel coûteux."),
   N("pcb","Printed circuit boards","Circuits imprimés","Electronics",4,"transistors,wirewrap","quality","Setup and purchased chemicals replace manual wiring.","Préparation et intrants remplacent le câblage manuel."),
   N("ic","Integrated circuits","Circuits intégrés","Electronics",5,"pcb","compute","Chips remain purchased; no fictional free semiconductor fab.","Puces achetées; aucune fabrique gratuite de semi-conducteurs."),
   N("air","Forced-air cooling","Refroidissement à air","Thermal",2,"dc","cooling","Fan power and dust maintenance.","Ventilateurs énergivores et dépoussiérage."),
   N("liquid","Liquid cooling loops","Boucles de refroidissement liquide","Thermal",5,"air,pcb","cooling","Pumps and leak inspections replace fan-heavy cooling.","Pompes et inspections de fuite remplacent les ventilateurs."),
   N("assemblycode","Assembly language","Langage assembleur","Software",3,"transistors","software","Tight control; expensive programming labor.","Commande précise; programmation coûteuse."),
   N("c","C and reusable firmware","C et micrologiciels réutilisables","Software",4,"assemblycode","software","Faster development; rigorous testing still required.","Développement accéléré; tests rigoureux requis."),
   N("cpp","C++ and object-oriented systems","C++ et systèmes orientés objet","Software",5,"c,ic","software","More complex diagnostics and larger software budgets.","Diagnostics complexes et budget logiciel accru."),
   N("interpreted","Interpreted control tools","Outils interprétés","Software",5,"c","software","Rapid customization trades execution efficiency.","Personnalisation rapide contre efficacité d'exécution."),
   N("highlevel","High-level abstractions","Abstractions de haut niveau","Software",6,"cpp,interpreted","software","Less manual administration, greater platform dependence.","Moins d'administration, plus de dépendance technique."),
   N("smalllm","Small local language models","Petits modèles locaux","AI",7,"highlevel,ic","research","Local inference consumes compute and specialist time.","Calcul local et temps de spécialistes nécessaires.",2),
   N("largelm","Large language models","Grands modèles de langage","AI",8,"smalllm,liquid","research","High compute demand; no online model or paid API.","Calcul intensif; aucun modèle en ligne ni API payante.",3),
   N("agents","Autonomous agents","Agents autonomes","AI",8,"largelm","automation","Delegation increases dependence and authority risk.","La délégation accroît la dépendance et le risque d'autorité.",3),
   N("quantum","Quantum computing research","Recherche en calcul quantique","AI",8,"largelm,superconductors","research","Specialized research, not a universal factory speed bonus.","Recherche spécialisée, pas un bonus universel de production.",3),
   N("coal","Coal boilers & steam turbines","Charbon et turbines à vapeur","Energy",2,"","generation","Cheap fuel, pollution and boiler maintenance.","Combustible bon marché, pollution et entretien."),
   N("oil","Oil boilers","Chaudières au mazout","Energy",3,"coal","generation","Flexible fuel supply with operating cost exposure.","Approvisionnement flexible, coûts d'exploitation variables."),
   N("gas","Gas turbines","Turbines à gaz","Energy",4,"oil,ac","generation","Dispatchable output; expensive fuel and hot-section wear.","Production pilotable; carburant et usure thermique coûteux."),
   N("sco2","Supercritical CO2 turbines","Turbines CO2 supercritique","Energy",7,"gas,liquid","generation","Compact high-speed plant; demanding seals and materials.","Installation compacte; joints et matériaux exigeants.",3),
   N("solar","Photovoltaic solar","Solaire photovoltaïque","Energy",3,"transistors","renewable","No fuel; variable output needs reserve capacity.","Sans carburant; production variable exigeant des réserves."),
   N("wind","Wind turbines","Éoliennes","Energy",3,"ac","renewable","No fuel; variable output and remote mechanical maintenance.","Sans carburant; variabilité et maintenance éloignée."),
   N("hydro","Hydroelectric systems","Hydroélectricité","Energy",4,"ac","renewable","Stable generation needs a suitable district and civil works.","Production stable; secteur adapté et travaux civils requis."),
   N("battery","Industrial batteries","Batteries industrielles","Grid",3,"dc","storage","Stored energy is charged from the network with losses.","Énergie chargée depuis le réseau, avec pertes."),
   N("medium","Medium-voltage distribution","Distribution moyenne tension","Grid",4,"ac","grid","Lower losses; qualified switching and higher capital cost.","Pertes réduites; manœuvres qualifiées et capital accru."),
   N("highvoltage","High-voltage transmission","Transport haute tension","Grid",6,"medium","grid","Regional scale; more expensive protection systems.","Échelle régionale; protections coûteuses."),
   N("nuclearfuel","Nuclear fuel cycle (traded)","Cycle nucléaire (intrants achetés)","Energy",6,"highvoltage,liquid","research","Fuel fabrication remains external; costly specialist staffing.","Combustible externe; personnel spécialisé coûteux.",3),
   N("fission","Fission power engineering","Ingénierie de la fission","Energy",7,"nuclearfuel","generation","High capital and dedicated maintenance, low fuel volume.","Capital et entretien élevés, faible volume de combustible.",3),
   N("superconductors","Superconducting materials","Matériaux supraconducteurs","Thermal",7,"liquid,ic","research","Cryogenic services add substantial parasitic demand.","La cryogénie impose une forte consommation auxiliaire.",3),
   N("fusion","Fusion demonstrator","Démonstrateur de fusion","Energy",8,"fission,superconductors","research","Experimental research path; not free commercial power.","Voie expérimentale; aucune énergie commerciale gratuite.",3),
   N("resistive","Resistance furnaces","Fours à résistance","Thermal",3,"dc","heat","Reliable electric heat competes with other plant loads.","Chauffage fiable, en concurrence avec les autres charges."),
   N("induction","Induction furnaces","Fours à induction","Thermal",5,"resistive,igbt","heat","Efficient targeted heat requires power electronics skills.","Chauffage ciblé efficace; électronique de puissance requise."),
   N("education","Secondary technical education","Enseignement technique secondaire","Education",1,"","education","Tuition and teaching wages reduce today's expansion budget.","Frais et salaires réduisent le budget d'expansion."),
   N("college","Technical colleges","Collèges techniques","Education",2,"education","education","Skilled workforce needs sustained institutional funding.","Le personnel qualifié nécessite un financement continu."),
   N("university","Engineering universities","Universités d'ingénierie","Education",4,"college","education","Research talent is costly to train and retain.","Formation et rétention des chercheurs coûteuses.",2),
   N("phd","Doctoral research programs","Programmes de doctorat","Education",6,"university","education","Long training competes with paid industrial work.","Formation longue en concurrence avec le travail industriel.",2)
  }.Concat(AdditionalNodes()).ToArray();
  public static readonly Dictionary<string,TechnologyNode> ById=Nodes.ToDictionary(n=>n.Id);
  public static bool Eligible(CampaignState s,TechnologyNode n)=>s.Tech>=n.Era&&n.Parents.All(p=>s.Technologies.Contains(p))&&!s.Technologies.Contains(n.Id);
  public static int Effect(CampaignState s,string effect)=>s.InstalledTechnologies.Count(id=>ById[id].Effect==effect);
 }
}
