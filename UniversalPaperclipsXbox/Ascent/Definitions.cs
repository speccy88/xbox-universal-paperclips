using System;
using System.Collections.Generic;
using System.Linq;
namespace UniversalPaperclipsXbox.Ascent
{
 // Content is declarative and shared unchanged by the UWP app and headless harness.
 public sealed class ItemDef { public string Id,En,Fr,Unit; public decimal Mass,Buy,Sell; public int Demand; }
 public sealed class RecipeDef { public string Id,En,Fr,Machine,Role; public int Tech; public double Seconds,KW; public Dictionary<string,decimal> Input,Output; }
 public sealed class BuildingDef { public string Id,En,Fr,Role; public decimal Cost,Material,Capacity;public string MaterialId;public int Tech,Width;public double Seconds,KW; }
 public sealed class RoleDef { public string Id,En,Fr;public decimal Hire,Wage;public int Tech; }
 public sealed class TechDef { public string Id,En,Fr,Installation,Product,Role;public decimal Cost,Quantity;public int Orders; }
 public static class Content
 {
  public static Dictionary<string,decimal> Stock(params object[] values){var d=new Dictionary<string,decimal>();for(int i=0;i<values.Length;i+=2)d.Add((string)values[i],Convert.ToDecimal(values[i+1]));return d;}
  static ItemDef I(string id,string en,string fr,decimal mass,decimal buy,decimal sell,int demand=500,string unit="kg")=>new ItemDef{Id=id,En=en,Fr=fr,Mass=mass,Buy=buy,Sell=sell,Demand=demand,Unit=unit};
  public static readonly ItemDef[] Items={
   I("scrap","Recovered metal","Métal récupéré",1,.5m,.25m), I("wire","Wire","Fil",1,2,.5m),I("ore","Iron ore","Minerai de fer",1,.3m,.1m),I("concentrate","Prepared ore","Minerai préparé",1,.7m,.3m),
   I("nuclearfuel","Purchased reactor fuel","Combustible nucléaire acheté",1,5000,0),I("tailings","Mine tailings","Résidus miniers",1,0,0),I("slag","Slag","Laitier",1,0,0),I("fuel","Fuel / reductant","Combustible / réducteur",1,1,0),I("water","Process water","Eau industrielle",1,.02m,0),I("iron","Pig iron","Fonte brute",1,1.2m,.7m),I("steel","Liquid steel stock","Acier à couler",1,2,1),I("stock","Cast billets","Billettes coulées",1,2.5m,1.5m),
   I("rod","Wire rod","Fil machine",1,3,2),I("bar","Flat bar","Barre plate",1,3,2.1m),I("plate","Steel plate","Tôle d'acier",1,3.2m,2.4m),I("section","Rolled sections","Profilés laminés",1,3.5m,2.8m),
   I("clips","Paperclips","Trombones",.002m,.12m,.06m,3000,"pc"),I("staples","Staples","Agrafes",.001m,.1m,.035m,3000,"pc"),I("nails","Nails","Clous",.01m,.3m,.15m,2000,"pc"),I("hooks","Hooks","Crochets",.02m,.6m,.3m,500,"pc"),
   I("brackets","Brackets","Équerres",.1m,2,1,500,"pc"),I("screws","Screws","Vis",.01m,.6m,.3m,2000,"pc"),I("bolts","Bolts","Boulons",.02m,.8m,.5m,1000,"pc"),I("nuts","Nuts","Écrous",.01m,.5m,.25m,1000,"pc"),I("washers","Washers","Rondelles",.005m,.2m,.1m,2000,"pc"),
   I("tube","Tubes","Tubes",1,5,4),I("parts","Machine parts","Pièces mécaniques",.5m,6,4,500,"pc"),I("beam","Rolled beams","Poutrelles",10,45,38,150,"pc"),I("girder","Fabricated girders","Poutres fabriquées",20,110,85,100,"pc"),I("frame","Machine frames","Bâtis",10,75,55,100,"pc"),I("assembly","Industrial assemblies","Ensembles industriels",12,120,95,100,"pc"),
   I("electronics","Purchased electronics","Électronique achetée",.1m,8,0,100,"pc"),I("bearing","Replacement bearings","Roulements de rechange",.1m,4,0,100,"pc"),I("motor","DC motors","Moteurs CC",2,40,30,100,"pc"),I("drive","DC drive modules","Variateurs CC",1,65,50,100,"pc"),I("sensor","Sensor assemblies","Capteurs",.2m,25,18,100,"pc"),I("cabinet","Control cabinets","Armoires de commande",5,140,110,100,"pc"),I("robot","Robotic assemblies","Ensembles robotiques",15,400,320,50,"pc")
  };
  static RecipeDef R(string id,string en,string fr,string machine,string role,int tech,double seconds,double kw,Dictionary<string,decimal> input,Dictionary<string,decimal> output)=>new RecipeDef{Id=id,En=en,Fr=fr,Machine=machine,Role=role,Tech=tech,Seconds=seconds,KW=kw,Input=input,Output=output};
  public static readonly RecipeDef[] Recipes={
   R("recover","Recover roadside scrap","Récupérer des rebuts","plot","personal",0,8,0,Stock(),Stock("scrap",1.5m,"wire",.5m)),
   R("handclips","Hand-form 50 clips","Former 50 trombones","plot","personal",0,10,0,Stock("wire",.1m),Stock("clips",50)),
   R("clips","Form 200 clips","Former 200 trombones","bench","laborer",0,18,0,Stock("wire",.42m),Stock("clips",200,"scrap",.02m)),
   R("staples","Stamp 500 staples","Former 500 agrafes","workshop","operator",1,24,0,Stock("wire",.55m),Stock("staples",500,"scrap",.05m)),
   R("nails","Cut 100 nails","Couper 100 clous","workshop","operator",1,22,0,Stock("wire",1.1m),Stock("nails",100,"scrap",.1m)),
   R("hooks","Form 40 hooks","Former 40 crochets","bench","laborer",0,26,0,Stock("wire",.85m),Stock("hooks",40,"scrap",.05m)),
   R("brackets","Cut 30 brackets","Couper 30 équerres","workshop","operator",1,30,0,Stock("plate",3.2m),Stock("brackets",30,"scrap",.2m)),
   R("mine","Extract 20 kg ore","Extraire 20 kg de minerai","mine","miner",2,30,0,Stock(),Stock("ore",20)),
   R("prepare","Crush and prepare ore","Concasser le minerai","crusher","operator",2,25,6,Stock("ore",20),Stock("concentrate",14,"tailings",6)),
   R("reduce","Reduce prepared ore","Réduire le minerai","smelter","operator",2,40,8,Stock("concentrate",14,"fuel",3,"water",5),Stock("iron",10,"slag",4)),
   R("steel","Refine iron into steel","Affiner l'acier","steelworks","operator",3,35,12,Stock("iron",10,"scrap",2,"fuel",1),Stock("steel",11,"scrap",1)),
   R("cast","Cast steel billets","Couler des billettes","caster","operator",3,25,5,Stock("steel",11,"water",2),Stock("stock",10.5m,"scrap",.5m)),
   R("rod","Roll wire rod","Laminer le fil machine","mill","operator",3,30,10,Stock("stock",10),Stock("rod",9.5m,"scrap",.5m)),
   R("plate","Roll steel plate","Laminer des tôles","mill","operator",3,34,12,Stock("stock",10),Stock("plate",9.5m,"scrap",.5m)),
   R("bar","Roll flat bar","Laminer des barres","mill","operator",3,28,9,Stock("stock",10),Stock("bar",9.5m,"scrap",.5m)),
   R("section","Roll structural sections","Laminer des profilés","mill","operator",3,40,14,Stock("stock",20),Stock("section",19,"scrap",1)),
   R("wire","Draw wire coils","Tréfiler des bobines","drawing","operator",2,24,4,Stock("rod",5),Stock("wire",4.8m,"scrap",.2m)),
   R("screws","Thread screws","Fileter des vis","lathe","operator",3,25,4,Stock("bar",1.1m),Stock("screws",100,"scrap",.1m)),
   R("bolts","Turn bolts","Usiner des boulons","lathe","operator",3,30,5,Stock("bar",2.2m),Stock("bolts",100,"scrap",.2m)),
   R("nuts","Tap nuts","Tarauder des écrous","lathe","operator",3,30,4,Stock("bar",1.2m),Stock("nuts",100,"scrap",.2m)),
   R("washers","Punch washers","Découper des rondelles","press","operator",2,18,3,Stock("plate",1.1m),Stock("washers",200,"scrap",.1m)),
   R("tube","Form and weld tubes","Former et souder des tubes","fabrication","operator",4,30,8,Stock("plate",5.2m),Stock("tube",5,"scrap",.2m)),
   R("parts","Machine spare parts","Usiner des pièces","lathe","operator",3,25,4,Stock("bar",3.2m),Stock("parts",6,"scrap",.2m)),
   R("beam","Finish structural beams","Finir les poutrelles","fabrication","operator",4,35,7,Stock("section",21),Stock("beam",2,"scrap",1)),
   R("girder","Weld structural girders","Souder des poutres","fabrication","operator",4,60,10,Stock("plate",10,"section",11),Stock("girder",1,"scrap",1)),
   R("frame","Build machine frames","Assembler des bâtis","fabrication","operator",4,50,8,Stock("bar",5,"plate",5,"bolts",20),Stock("frame",1,"scrap",.4m)),
   R("assembly","Assemble industrial modules","Assembler des modules","assembly","engineer",5,60,7,Stock("frame",1,"parts",4,"bolts",10),Stock("assembly",1,"scrap",.2m)),
   R("motor","Assemble purchased motor kits","Assembler des moteurs en kit","assembly","electrician",2,40,3,Stock("parts",4,"electronics",2),Stock("motor",1,"scrap",.2m)),
   R("drive","Integrate DC drives","Intégrer des variateurs CC","controls","control",4,45,2,Stock("parts",2,"electronics",3),Stock("drive",1,"scrap",.3m)),
   R("sensor","Calibrate sensors","Étalonner des capteurs","controls","control",4,30,2,Stock("electronics",2),Stock("sensor",1)),
   R("cabinet","Wire control cabinets","Câbler des armoires","controls","control",4,60,3,Stock("plate",4,"electronics",5,"wire",.6m),Stock("cabinet",1,"scrap",.1m)),
   R("robot","Assemble industrial robots","Assembler des robots","robotics","robotics",7,100,15,Stock("frame",1,"motor",2,"sensor",2,"electronics",6),Stock("robot",1))
  };
  static BuildingDef B(string id,string en,string fr,int tech,decimal cost,decimal material,string mat,decimal cap,int width=1,string role="operator",double kw=0)=>new BuildingDef{Id=id,En=en,Fr=fr,Tech=tech,Cost=cost,Material=material,MaterialId=mat,Capacity=cap,Width=width,Role=role,Seconds=12+tech*12,KW=kw};
  public static readonly BuildingDef[] Buildings=new[]{
   B("lab","Research laboratory","Laboratoire de recherche",1,140,15,"stock",150,1,"scientist"),B("school","Technical high school","École secondaire technique",1,120,15,"stock",50,2,"teacher"),B("college","Technical college","Collège technique",2,400,35,"stock",100,2,"teacher"),B("university","University and doctoral school","Université et école doctorale",4,1500,80,"plate",150,2,"scientist"),
   B("plot","Salvage plot","Terrain de récupération",0,0,0,"scrap",80,1,"personal"),B("bench","Workbench","Établi",0,12,6,"scrap",30,1,"laborer"),B("shelter","Worker shelter","Abri ouvrier",0,35,10,"scrap",60),
   B("workshop","Workshop","Atelier",1,90,15,"stock",100,2),B("warehouse","Warehouse","Entrepôt",1,70,10,"stock",600,2),B("housing","Worker housing","Logements",1,100,20,"stock",50,2),B("services","Clinic and services","Clinique et services",2,160,20,"stock",50,1,"supervisor"),B("training","Training office","Centre de formation",1,120,10,"stock",50,1,"engineer"),
   B("generator","Fuel generator","Génératrice",2,160,10,"stock",120,1,"electrician",40),B("mine","Hand mine and carts","Mine et chariots",2,120,10,"stock",240,2,"miner"),B("crusher","Ore preparation","Préparation du minerai",2,200,20,"stock",260,2),B("smelter","Reduction furnace","Four de réduction",2,260,30,"stock",240,2),
   B("steelworks","Steelmaking converter","Convertisseur d'acier",3,420,50,"stock",250,2),B("caster","Casting line","Ligne de coulée",3,250,30,"stock",200,2),B("mill","Rolling mill","Laminoir",3,360,40,"stock",300,2),B("drawing","Wire drawing line","Tréfilerie",2,150,15,"stock",150),B("lathe","Machine shop","Usinage",3,200,15,"stock",100),B("press","Motor press","Presse motorisée",2,130,15,"stock",80),
   B("fabrication","Fabrication hall","Hall de fabrication",4,520,60,"stock",400,2),B("assembly","Assembly hall","Hall d'assemblage",2,300,30,"stock",250,2),B("controls","Controls workshop","Atelier de commande",4,500,20,"plate",150,1,"control"),B("maintenance","Maintenance depot","Dépôt de maintenance",2,170,20,"stock",200,1,"mechanic"),B("robotics","Robotics laboratory","Laboratoire robotique",7,1200,80,"plate",350,2,"robotics"),B("compute","Coordination center","Centre de coordination",8,2000,100,"plate",300,2,"ai",12)
  }.Concat(EnergyCatalog.Buildings).ToArray();
  static RoleDef W(string id,string en,string fr,int tech,decimal hire,decimal wage)=>new RoleDef{Id=id,En=en,Fr=fr,Tech=tech,Hire=hire,Wage=wage};
  public static readonly RoleDef[] Roles={W("scientist","Research scientist","Scientifique",1,50,40),W("teacher","Teacher / lecturer","Enseignant",1,30,30),W("laborer","Laborer / handler","Manœuvre / manutention",0,12,12),W("operator","Operator","Opérateur",1,20,18),W("miner","Miner","Mineur",2,24,20),W("mechanic","Mechanic / millwright","Mécanicien",2,30,25),W("electrician","Electrician","Électricien",2,35,28),W("control","Control technician","Technicien en commande",4,45,32),W("planner","Maintenance planner","Planificateur",4,45,30),W("reliability","Reliability specialist","Fiabiliste",5,60,38),W("engineer","Engineer","Ingénieur",1,40,35),W("supervisor","Supervisor / manager","Superviseur",1,30,26),W("logistics","Procurement / logistics","Approvisionnement",3,40,28),W("robotics","Robotics specialist","Roboticien",7,80,42),W("ai","Systems specialist","Spécialiste système",8,100,50)};
  static TechDef T(string id,string en,string fr,string b,string product,decimal qty,string role,decimal cost,int orders)=>new TechDef{Id=id,En=en,Fr=fr,Installation=b,Product=product,Quantity=qty,Role=role,Cost=cost,Orders=orders};
  public static readonly TechDef[] Technologies={
   T("standard","Standardized work","Travail standardisé","bench","clips",400,"laborer",25,2),
   T("power","Electrification","Électrification","workshop","staples",500,"engineer",100,5),
   T("drive","DC drives and rolling","Variateurs CC et laminage","generator","wire",10,"electrician",250,10),
   T("relay","Relay interlocks","Interverrouillages à relais","lathe","parts",30,"engineer",400,15),
   T("plc","PLC coordination","Coordination par API","controls","cabinet",4,"control",700,20),
   T("supervisory","Supervisory control","Commande supervisée","assembly","assembly",8,"reliability",1200,25),
   T("robotics","Industrial robotics","Robotique industrielle","fabrication","girder",15,"engineer",1800,30),
   T("ai","AI coordination","Coordination IA","robotics","robot",6,"robotics",2500,40)
  };
  public static readonly Dictionary<string,ItemDef> Item=Items.ToDictionary(x=>x.Id);
  public static readonly Dictionary<string,RecipeDef> Recipe=Recipes.ToDictionary(x=>x.Id);
  public static readonly Dictionary<string,BuildingDef> Building=Buildings.ToDictionary(x=>x.Id);
  public static readonly Dictionary<string,RoleDef> Role=Roles.ToDictionary(x=>x.Id);
  public static decimal Mass(IDictionary<string,decimal> stock)=>stock.Sum(x=>Item[x.Key].Mass*x.Value);
 }
}
