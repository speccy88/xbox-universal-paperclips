using System;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
namespace UniversalPaperclipsXbox.Ascent
{
 // At most one sample per simulation tick. Actual completed output and cash
 // transactions, never a projection from machine speed or rendering frames.
 [DataContract] public sealed class ActivitySample
 {
  [DataMember] public long Tick;
  [DataMember] public decimal Clips,Received,Spent,Operating,Investing,Financing;
 }
 public sealed partial class CampaignEngine
 {
  ActivitySample CurrentActivity()
  {
   var last=State.Activity.LastOrDefault();
   if(last==null||last.Tick!=State.Ticks){last=new ActivitySample{Tick=State.Ticks};State.Activity.Add(last);}
   return last;
  }
  void RecordCash(decimal received,decimal spent,string activity)
  {
   if(received==0&&spent==0)return;
   var sample=CurrentActivity();sample.Received+=received;sample.Spent+=spent;
   decimal net=received-spent;
   if(activity=="investing")sample.Investing+=net;else if(activity=="financing")sample.Financing+=net;else sample.Operating+=net;
  }
  void RecordOutput(string item,decimal amount){if(item=="clips")CurrentActivity().Clips+=amount;}
  IEnumerable<ActivitySample> RecentActivity=>State.Activity.Where(x=>x.Tick>State.Ticks-240);
  public decimal ClipsLastMinute=>RecentActivity.Sum(x=>x.Clips);
  public decimal CashLastMinute=>RecentActivity.Sum(x=>x.Received-x.Spent);
  public decimal ReadyClips=>Get(Depot.Stock,"clips");
  public decimal PromisedClips=>State.CustomerOrders.Where(x=>x.Product=="clips").Sum(x=>x.Quantity);
  public string RepeatPersonal=>State.PlannedPersonal!=""?State.PlannedPersonal:State.Personal;
  public double PersonalSecondsLeft=>Depot.Pending!=""?Math.Max(0,Content.Recipe[Depot.Pending].Seconds-Depot.Progress):State.Personal=="contract"?Math.Max(0,20-Depot.Progress):0;
  Result PlanPersonal(Command c)
  {
   if(!new[]{"recover","handclips","contract"}.Contains(c.Key))return Result.No("Unknown personal task","Tâche inconnue");
   int count=Math.Min(20,Math.Max(1,(int)c.Amount));
   if(Depot.Pending!=""||(State.Personal=="contract"&&Depot.Progress>0)){
    // Replace only unstarted work. Reserved materials, cost and partial progress
    // remain with the current batch; a second founder is never created.
    State.PlannedPersonal=c.Key;State.PlannedBatches=count;Depot.Queue=1;
    return Result.Yes("Next job planned. The current small batch finishes first; you can change the plan anytime.","Prochaine tâche prévue. Le petit lot en cours se termine d'abord; vous pouvez changer le plan.");
   }
   StartPersonal(c.Key,count);return Result.Yes("Work started. Plan the next job or find a customer while it runs.","Travail lancé. Prévoyez la suite ou trouvez un client pendant ce temps.");
  }
  void StartPersonal(string task,int count)
  {
   State.Personal=task;Depot.Recipe=task=="contract"?"":task;Depot.Queue=count;Depot.Progress=0;
   State.PlannedPersonal="";State.PlannedBatches=0;
  }
  void StartPlannedPersonal(){if(State.PlannedPersonal!="")StartPersonal(State.PlannedPersonal,State.PlannedBatches);}
  public string MetricExplanation(bool fr)
  {
   var culture=CultureInfo.GetCultureInfo(fr?"fr-CA":"en-US");Func<decimal,string> money=n=>n.ToString("C2",culture);
   var samples=RecentActivity.ToArray();
   return fr?"PRODUCTION : trombones terminés dans les 60 dernières secondes actives, toutes vos machines comprises. Aucun taux théorique.\nSTOCK : trombones dans votre cour, prêts à expédier. Les livraisons en route et les lots en cours sont exclus.\nARGENT : disponible maintenant.\nFLUX / MIN : entrées moins sorties réelles sur ces 60 secondes, achats et emprunts compris. Ce n'est pas le bénéfice.\n\nEntrées : "+money(samples.Sum(x=>x.Received))+"\nSorties : "+money(samples.Sum(x=>x.Spent))+"\nExploitation : "+money(samples.Sum(x=>x.Operating))+"\nInvestissements : "+money(samples.Sum(x=>x.Investing))+"\nFinancement : "+money(samples.Sum(x=>x.Financing))+"\n\nLes pauses et le temps hors du jeu ne comptent pas. Au début, seuls les résultats déjà obtenus sont affichés."
   :"PRODUCTION: clips completed in the last 60 active seconds, across your machines. Actual output, not a theoretical rate.\nSTOCK: clips in your yard ready to ship. Deliveries in transit and unfinished batches are excluded.\nCASH: money available now.\nCASH FLOW / MIN: actual money in minus money out over those 60 seconds, including purchases and loans. This is not profit.\n\nMoney in: "+money(samples.Sum(x=>x.Received))+"\nMoney out: "+money(samples.Sum(x=>x.Spent))+"\nOperating: "+money(samples.Sum(x=>x.Operating))+"\nInvesting: "+money(samples.Sum(x=>x.Investing))+"\nFinancing: "+money(samples.Sum(x=>x.Financing))+"\n\nPaused and closed time do not count. At startup only results already achieved are shown.";
  }
 }
}
