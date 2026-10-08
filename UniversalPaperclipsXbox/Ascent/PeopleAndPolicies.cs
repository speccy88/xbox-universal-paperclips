using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
namespace UniversalPaperclipsXbox.Ascent
{
 [DataContract] public sealed class StaffingSlot
 {
  [DataMember] public int AssetId;
  [DataMember] public string Role;
 }
 [DataContract] public sealed class OperatingRules
 {
  [DataMember] public bool Staffing;
  [DataMember] public int Maintenance;
  [DataMember] public decimal RepairBudget=25,RepairSpent;
  [DataMember] public long Window;
  [DataMember] public List<StaffingSlot> Pattern=new List<StaffingSlot>();
 }
 [DataContract] public sealed class JourneyEvent
 {
  [DataMember] public string Code,En,Fr;
  [DataMember] public long Tick;
 }
 public sealed partial class CampaignEngine
 {
  public static string WorkerName(int id)=>new[]{"Alex","Camille","Sam","Charlie","Morgan","Robin","Jo","Sacha","Max","Lou"}[Math.Abs(id)%10]+(id>=10?" "+id:"");
  public Worker AssignedOperator(Asset a,string role)=>State.Workers.Where(w=>!w.Retired&&w.Assignment==a.Id&&w.Role==role&&w.Arrival==0&&w.Commute==0&&w.Fatigue<95&&!State.Maintenance.Any(m=>m.Worker==w.Id&&m.Status=="working")).OrderBy(w=>w.Id).FirstOrDefault();
  public static int Skill(Worker w)=>w==null?0:Math.Min(2,(int)(w.WorkedSeconds/1800)+Math.Max(0,w.Education-1));
  public static decimal HourlyWage(Worker w)=>Content.Role[w.Role].Wage*(1+.04m*Math.Max(0,w.Education-1));
  double HumanEfficiency(Asset a,string role)=>RobotOperating(a)?1:1+.04*Skill(AssignedOperator(a,role));
  void RecordMilestone(string code,string en,string fr)
  {
   if(State.Celebrations.Any(x=>x.Code==code))return;
   State.Celebrations.Add(new JourneyEvent{Code=code,En=en,Fr=fr,Tick=State.Ticks});
   Log(en+" / "+fr);
  }
  void CreditWork(Asset a,string role,bool batch=false)
  {
   if(RobotOperating(a))return;var w=AssignedOperator(a,role);if(w==null)return;
   if(batch)w.Batches++;else w.WorkedSeconds+=Step;
  }
  Result RulesCommand(Command c)
  {
   if(c.Kind!=CommandKind.StaffPattern&&c.Kind!=CommandKind.MaintenancePolicy&&c.Kind!=CommandKind.RepairPriority)return null;
   var rules=State.Rules;
   if(c.Kind==CommandKind.RepairPriority){var order=State.Maintenance.FirstOrDefault(m=>m.Id==c.Target&&m.Status=="queued");if(order==null)return Result.No("Choose a queued work order","Choisissez un ordre en attente");order.Priority=(order.Priority+1)%3;return Result.Yes();}
   if(c.Kind==CommandKind.StaffPattern){
    if(State.Tech<1)return Result.No("Workshop organization required","Organisation de l'atelier requise");
    if(c.Key=="off"){rules.Staffing=false;return Result.Yes();}
    if(c.Key=="save"){
     var pattern=State.Workers.Where(w=>!w.Retired&&w.Assignment>=0).Select(w=>new StaffingSlot{AssetId=w.Assignment,Role=w.Role}).GroupBy(x=>x.AssetId+":"+x.Role).Select(g=>g.First()).ToList();
     if(pattern.Count==0)return Result.No("Assign your first shift before saving its pattern","Affectez une équipe avant d'enregistrer son modèle");rules.Pattern=pattern;
    }else if(c.Key!="on")return Result.No("Unknown staffing option","Option d'affectation inconnue");
    if(rules.Pattern.Count==0)return Result.No("Save a staffed shift first","Enregistrez d'abord une équipe affectée");
    rules.Staffing=true;return Result.Yes("Saved roles refill from rested, unassigned staff. No recruitment or spending. Manual assignment suspends this policy.","Les postes sont repris par du personnel libre et reposé. Aucun recrutement ni achat. Une affectation manuelle suspend la règle.");
   }
   if(State.Tech<2)return Result.No("Electrification opens maintenance policies","L'électrification ouvre les règles de maintenance");
   if(c.Key=="budget")rules.RepairBudget=rules.RepairBudget>=100?0:rules.RepairBudget+25;
   else if(c.Key=="mode")rules.Maintenance=(rules.Maintenance+1)%4;
   else return Result.No("Unknown maintenance option","Option de maintenance inconnue");
   return Result.Yes();
  }
  void AdvanceOperatingRules()
  {
   var rules=State.Rules;if(State.Phase>=4)return;
   if(rules.Window!=State.Ticks/1200){rules.Window=State.Ticks/1200;rules.RepairSpent=0;}
   if(rules.Staffing){
    foreach(var slot in rules.Pattern.OrderBy(x=>x.AssetId).ThenBy(x=>x.Role)){
     var a=Find(slot.AssetId);if(a==null||a.Robotic||a.Isolated||a.Construction>0||a.Stopped)continue;
     foreach(var tired in State.Workers.Where(w=>w.Assignment==a.Id&&w.Role==slot.Role&&w.Fatigue>=80).ToArray())PlanExecute(new Command{Kind=CommandKind.Assign,Target=-1,Other=tired.Id});
     if(Staffed(a,slot.Role)||State.Workers.Any(w=>!w.Retired&&w.Assignment==a.Id&&w.Role==slot.Role&&w.Arrival==0&&w.Commute>0))continue;
     var free=State.Workers.Where(w=>!w.Retired&&w.Role==slot.Role&&w.Assignment==-1&&w.Arrival==0&&w.Commute==0&&w.Fatigue<50&&!State.Maintenance.Any(m=>m.Worker==w.Id&&m.Status=="working")).OrderBy(w=>w.Fatigue).ThenBy(w=>w.Id).FirstOrDefault();
     if(free!=null)PlanExecute(new Command{Kind=CommandKind.Assign,Target=a.Id,Other=free.Id});
    }
   }
   if(rules.Maintenance==0)return;
   double threshold=rules.Maintenance==1?0:rules.Maintenance==2?35:65;
   foreach(var a in State.Assets.Where(x=>x.Id!=0&&x.Construction==0&&!x.Isolated).OrderByDescending(x=>x.Priority).ThenBy(x=>x.Id)){
    if((a.Fault!=""||a.Condition<threshold)&&!State.Maintenance.Any(m=>m.AssetId==a.Id&&m.Status!="done"))PlanExecute(new Command{Kind=CommandKind.Repair,Target=a.Id,Key=a.Fault!=""?"corrective":"preventive"});
    foreach(var m in State.Maintenance.Where(x=>x.AssetId==a.Id&&x.Status=="queued"&&x.Mode!="inspect")){
     if(Get(a.Stock,m.Part)+InTransit(a.Id,m.Part)>=1)continue;
     if(State.Assets.Any(x=>x.Id!=a.Id&&x.Road&&!x.Isolated&&AvailableToShip(x,m.Part)>=1))continue;
     decimal cost=Content.Item[m.Part].Buy;
     if(cost<=rules.RepairBudget-rules.RepairSpent&&State.Cash-cost>=ProtectedCash&&PlanExecute(new Command{Kind=CommandKind.Buy,Target=a.Id,Key=m.Part,Amount=1}))rules.RepairSpent+=cost;
    }
   }
  }
  public string WorkforceStory(bool fr)
  {
   return string.Join("\n\n",State.Workers.Take(12).Select(w=>w.Name+" · "+(fr?Content.Role[w.Role].Fr:Content.Role[w.Role].En)+"\n"+(fr?"Suivi depuis ":"Recorded since ")+TimeSpan.FromSeconds(w.RecordedSince/4.0).ToString(@"hh\:mm\:ss")+" · "+(w.JoinedKnown?(fr?"embauche dans cette campagne":"joined in this campaign"):(fr?"historique antérieur non enregistré":"earlier history unrecorded"))+"\n"+(w.WorkedSeconds/60).ToString("0")+(fr?" min de travail · ":" working min · ")+w.Batches+(fr?" lots · ":" batches · ")+w.Repairs+(fr?" réparations":" repairs")+"\n"+(fr?"Compétence ":"Skill ")+Skill(w)+" / 2 · "+w.Education+(fr?" niveau d'études · ":" education level · ")+CustomerMenu.Money(HourlyWage(w),fr)+(fr?" / h active":" / active hour")+"\n"+(w.Retired?(fr?"Poste remplacé par les opérations autonomes. Sa contribution reste dans votre histoire.":"Role replaced by autonomous operations. Their contribution remains in your history."):w.Commute>0?(fr?"En déplacement vers son poste.":"Travelling to their assignment."):w.Assignment<0?(fr?"Disponible / repos.":"Available / resting."):(fr?"Affectation au site ":"Assigned to site ")+Find(w.Assignment)?.Site)))+"\n\n"+(fr?"La compétence vient du travail effectué (un niveau par 30 min) et des études, maximum 2. Chaque niveau ajoute 4 % de vitesse et 1 point de qualité. Un niveau d'études supplémentaire ajoute 4 % au salaire. Les robots ne reçoivent pas les contributions humaines.":"Skill comes from performed work (one level per 30 min) and education, capped at 2. Each level adds 4% processing speed and 1 quality point. Each additional education level adds 4% wages. Robots do not receive human contributions.");
  }
 }
}
