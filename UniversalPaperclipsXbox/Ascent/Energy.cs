using System;
using System.Linq;
using System.Collections.Generic;
namespace UniversalPaperclipsXbox.Ascent
{
 public sealed class GeneratorDef
 {
  public string Kind,Technology,Fuel;public double KW;public decimal FuelPerSecond;
 }
 public static class EnergyCatalog
 {
  public static readonly GeneratorDef[] Generators={
   G("generator","","fuel",40,.004m),G("coalplant","coal","fuel",120,.025m),G("oilplant","oil","fuel",160,.016m),G("gasplant","gas","fuel",220,.015m),
   G("solararray","solar","",55,0),G("windfarm","wind","",75,0),G("hydroplant","hydro","",140,0),G("reactor","fission","nuclearfuel",600,.000004m)
  };
  static GeneratorDef G(string kind,string tech,string fuel,double kw,decimal rate)=>new GeneratorDef{Kind=kind,Technology=tech,Fuel=fuel,KW=kw,FuelPerSecond=rate};
  public static readonly Dictionary<string,GeneratorDef> ByKind=Generators.ToDictionary(g=>g.Kind);
  static BuildingDef B(string id,string en,string fr,int era,decimal cash,decimal material,int width=2)=>new BuildingDef{Id=id,En=en,Fr=fr,Tech=era,Cost=cash,Material=material,MaterialId="stock",Capacity=200,Width=width,Role="electrician",Seconds=30+era*15};
  public static readonly BuildingDef[] Buildings={B("coalplant","Boiler and steam turbine","Chaudière et turbine à vapeur",2,420,30),B("oilplant","Oil-fired steam plant","Centrale au mazout",3,650,40),B("gasplant","Gas turbine plant","Centrale à turbine à gaz",4,1100,60),B("solararray","Solar array","Parc solaire",3,550,20),B("windfarm","Wind turbine","Éolienne",3,620,25),B("hydroplant","River hydroelectric station","Centrale hydroélectrique",4,1700,100),B("reactor","Fission plant","Centrale à fission",7,6000,160,3),B("batterybank","Battery station","Poste de batteries",3,500,20)};
  public static string Requirement(string kind)=>kind=="batterybank"?"battery":ByKind.TryGetValue(kind,out var g)?g.Technology:"";
 }
 public sealed partial class CampaignEngine
 {
  double generatedKW;
  IEnumerable<Asset> Batteries=>State.Assets.Where(a=>a.Kind=="batterybank"&&a.Construction==0&&a.Power&&!a.Isolated&&!a.Stopped&&a.Fault=="");
  bool Installed(string id)=>TechnologyOperations.Has(State,id);
  void AdvancePower()
  {
   generatedKW=0;AvailableKW=0;UsedKW=0;
   foreach(var g in State.Assets.Where(a=>EnergyCatalog.ByKind.ContainsKey(a.Kind)).OrderBy(a=>a.Id)){
    var def=EnergyCatalog.ByKind[g.Kind];g.Status="idle";
    if(g.Construction>0){g.Status="construction";continue;}if(g.Stopped||g.Isolated||!g.Road){g.Status="stopped";continue;}if(g.Fault!=""){g.Status="failed";continue;}
    if(State.Maintenance.Any(m=>m.AssetId==g.Id&&m.Status=="working")){g.Status="maintenance";continue;}
    if(g.Condition<(g.Kind=="reactor"?40:10)){g.Status="interlock";continue;}
    if(def.Fuel!=""&&!Staffed(g,"electrician")){g.Status="staff";continue;}
    decimal fuel=def.FuelPerSecond*(decimal)Step;
    if(def.Fuel!=""&&Get(g.Stock,def.Fuel)<fuel){g.Status="input";continue;}
    if(fuel>0){ExpenseMaterial(g,def.Fuel,fuel,"utilities");State.UsedMass+=fuel*Content.Item[def.Fuel].Mass;}
    double factor=g.Kind=="solararray"?Math.Max(0,Math.Sin(State.Ticks*Step*Math.PI/300)):g.Kind=="windfarm"?.25+.75*(.5+.5*Math.Sin(State.Ticks*Step/91+1)):1;
    generatedKW+=def.KW*factor;g.Status=factor<.01?"weather":"running";g.RunSeconds+=factor>.01?Step:0;if(factor>.01)CreditWork(g,"electrician");
    g.Condition=Math.Max(0,g.Condition-Step*.004*TechnologyOperations.WearFactor(State));
    if(State.Ticks%240==0&&g.Condition<75&&NextRandom()<(uint)(100-g.Condition)){g.Fault="electrical";g.Failures++;}
   }
   AvailableKW=generatedKW+Batteries.Sum(a=>Math.Min(20,(double)a.StoredKWh*3600/Step));
   // Coordination is an actual connected electrical load. No authority transitions on a powerless server.
   foreach(var center in State.Assets.Where(a=>a.Kind=="compute"&&a.Construction==0)){
    if(center.Power&&!center.Stopped&&!center.Isolated&&center.Fault==""&&AvailableKW-UsedKW>=12&&(center.Robotic||Staffed(center,"ai"))){UsedKW+=12;center.Status="running";}else center.Status="power";
   }
   foreach(var depot in State.Assets.Where(a=>a.Kind=="maintenance"&&a.Robotic&&a.Construction==0)){
    if(depot.Power&&!depot.Stopped&&!depot.Isolated&&depot.Fault==""&&AvailableKW-UsedKW>=2){UsedKW+=2;depot.Status="running";}else depot.Status="power";
   }
  }
  void FinishPower()
  {
   double deficit=Math.Max(0,UsedKW-generatedKW),surplus=Math.Max(0,generatedKW-UsedKW);
   foreach(var b in Batteries.OrderBy(a=>a.Id)){
    if(deficit>0){decimal kwh=Math.Min(b.StoredKWh,(decimal)(Math.Min(20,deficit)*Step/3600));b.StoredKWh-=kwh;deficit-=(double)kwh*3600/Step;b.Status="discharging";}
    else if(surplus>0){decimal input=Math.Min((20-b.StoredKWh)/.85m,(decimal)(Math.Min(20,surplus)*Step/3600));input=Math.Max(0,input);b.StoredKWh+=input*.85m;surplus-=(double)input*3600/Step;State.StorageLossKWh+=input*.15m;b.Status=input>0?"charging":"idle";}
   }
   State.GeneratedKWh+=(decimal)(generatedKW*Step/3600);
   State.EnergyKWh+=(decimal)(UsedKW*Step/3600);
   State.SpilledKWh+=(decimal)(Math.Max(0,surplus)*Step/3600);
  }
  void AdvanceResearch()
  {
   if(State.Research=="")return;var project=TechnologyTree.ById[State.Research];
   var science=State.Workers.FirstOrDefault(w=>!w.Retired&&w.Role=="scientist"&&w.Assignment==-1&&w.Arrival==0&&w.Commute==0&&w.Education>=project.Education&&w.Fatigue<95);
   var engineer=State.Workers.FirstOrDefault(w=>!w.Retired&&w.Role=="engineer"&&w.Assignment==-1&&w.Arrival==0&&w.Commute==0&&w.Fatigue<95);
   double power=project.Era<2?0:2+project.Era;
   var lab=State.Assets.FirstOrDefault(a=>a.Kind=="lab"&&a.Construction==0&&!a.Stopped&&!a.Isolated&&a.Fault==""&&(power==0||a.Power));
   if(lab==null||science==null||engineer==null||State.Cash<=0||AvailableKW-UsedKW<power)return;
   UsedKW+=power;lab.Status="running";State.ResearchWork+=Step*TechnologyOperations.ResearchFactor(State);
   if(State.ResearchWork>=project.Work){State.Technologies.Add(project.Id);Log("Research / Recherche: "+project.En);State.Research="";State.ResearchWork=0;}
  }
 }
}
