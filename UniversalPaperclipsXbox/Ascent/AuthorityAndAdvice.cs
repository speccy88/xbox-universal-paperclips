using System;
using System.Linq;
using System.Collections.Generic;
using System.Runtime.Serialization;
namespace UniversalPaperclipsXbox.Ascent
{
 [DataContract] public sealed class DecisionRecord
 {
  [DataMember] public long Tick;
  [DataMember] public int Asset;
  [DataMember] public string Action,Key;
  [DataMember] public decimal CashChange;
 }
 public sealed class Advice
 {
  public int AssetId;public string En,Fr,ReasonEn,ReasonFr;public Command Command;public decimal CashChange;
 }
 public sealed partial class CampaignEngine
 {
  public bool AutonomousLive=>RoboticService("compute")&&RoboticService("maintenance")&&State.Assets.Any(a=>EnergyCatalog.ByKind.ContainsKey(a.Kind)&&RobotOperating(a)&&!a.Isolated&&a.Status=="running");
  public bool RobotOperating(Asset a)=>a.Robotic&&!a.RobotParked;
  public bool AIAllowed(Command c,Asset a)
  {
   if(a?.Isolated==true)return false;
   switch(c.Kind){
    case CommandKind.Repair:return State.Delegated>=1||Installed("supervisory");
    case CommandKind.Queue:case CommandKind.Stop:case CommandKind.Power:return State.Delegated>=2;
    case CommandKind.Buy:case CommandKind.Sell:case CommandKind.Transfer:return State.Delegated>=3;
    case CommandKind.Automate:return State.Delegated>=3&&State.Phase>=5;
    default:return false;
   }
  }
  public string AuthorityText(bool fr)
  {
   string[] en={"Maintenance work orders","Production schedules and power connections","Purchases, transport and sales"};
   string[] local={"Ordres de maintenance","Production et raccordements électriques","Achats, transport et ventes"};
   return string.Join("\n",en.Select((x,i)=>(fr?local[i]:x)+": "+(State.Delegated>i?(fr?"délégué":"delegated"):(fr?"manuel":"manual"))))+"\n"+
    (fr?"Déléguer autorise de vraies commandes et dépenses. Retirer un domaine arrête ses nouvelles décisions; les commandes et livraisons engagées restent. L'isolement conserve les stocks locaux mais coupe échanges et réseau électrique.":"Delegation permits real orders and spending. Withdrawing stops new decisions in that domain; committed orders and deliveries remain. Isolation keeps local stock but disconnects shared shipping and electricity.");
  }
  public string DecisionHistory(bool fr)=>AuthorityText(fr)+"\n\n"+string.Join("\n",State.Decisions.AsEnumerable().Reverse().Take(24).Select(d=>TimeSpan.FromSeconds(d.Tick/4.0).ToString(@"hh\:mm\:ss")+" · #"+(Find(d.Asset)?.Site??0)+" · "+d.Action+" "+d.Key+" · "+CustomerMenu.Money(d.CashChange,fr)))+"\n\n"+(fr?"Montants : variation de trésorerie de la commande, pas un bénéfice prévu. Historique limité aux 48 décisions récentes.":"Amounts are command cash changes, not predicted profit. History retains the latest 48 decisions.");
  public List<Advice> Recommendations()
  {
   var results=new List<Advice>();
   if(State.Tech<8||!State.Assets.Any(a=>a.Kind=="compute"&&a.Status=="running"))return results;
   foreach(var a in State.Assets.Where(x=>x.Id!=0&&!x.Isolated&&x.Construction==0).OrderByDescending(x=>x.Priority).ThenBy(x=>x.Id)){
    Command c=null;string en="",fr="";var diagnosis=Diagnose(a,true);
    if(a.Fault!=""&&!State.Maintenance.Any(m=>m.AssetId==a.Id&&m.Status!="done")){c=new Command{Kind=CommandKind.Repair,Target=a.Id,Key="corrective"};en="Schedule the matching repair";fr="Planifier la réparation adaptée";}
    else if(a.Status=="staff"){
     string role=Content.Recipe.TryGetValue(a.Recipe,out var recipe)?recipe.Role:Content.Building[a.Kind].Role;
     var w=State.Workers.FirstOrDefault(x=>!x.Retired&&x.Assignment==-1&&x.Arrival==0&&x.Commute==0&&x.Fatigue<50&&x.Role==role&&!State.Maintenance.Any(m=>m.Worker==x.Id&&m.Status=="working"));
     if(w!=null&&!State.Workers.Any(x=>x.Assignment==a.Id&&!x.Retired&&x.Commute>0)){c=new Command{Kind=CommandKind.Assign,Target=a.Id,Other=w.Id};en="Assign "+w.Name+"; travel and wages continue";fr="Affecter "+w.Name+"; déplacement et salaire maintenus";}
    }else if(a.Status=="power"&&!a.Power){c=new Command{Kind=CommandKind.Power,Target=a.Id};en="Connect this load to power";fr="Raccorder cette charge au réseau";}
    else if(a.Status=="input"&&a.Pending==""&&Content.Recipe.TryGetValue(a.Recipe,out var r)){
     foreach(var input in r.Input){decimal need=input.Value-Get(a.Stock,input.Key)-InTransit(a.Id,input.Key);if(need<=0)continue;var item=Content.Item[input.Key];
      var source=State.Assets.Where(x=>x.Id!=a.Id&&x.Road&&!x.Isolated&&AvailableToShip(x,input.Key)>=need).OrderBy(x=>Distance(x.Site,a.Site)).ThenBy(x=>x.Id).FirstOrDefault();
      if(source!=null){c=new Command{Kind=CommandKind.Transfer,Target=source.Id,Other=a.Id,Key=input.Key,Amount=need};en="Deliver one batch's missing "+item.En;fr="Livrer l'intrant manquant : "+item.Fr;}
      else if(item.Buy>0&&State.Cash-need*item.Buy>=ProtectedCash){c=new Command{Kind=CommandKind.Buy,Target=a.Id,Key=input.Key,Amount=need};en="Buy one batch's missing "+item.En;fr="Acheter l'intrant manquant : "+item.Fr;}break;
     }
    }
    if(c==null)continue;
    // Preview the same authoritative command on a copy. No speculative output or
    // profit is invented; execution will validate again when the player accepts.
    var preview=new CampaignEngine(CampaignCodec.Decode(CampaignCodec.Encode(State)));decimal cash=preview.State.Cash;
    if(!preview.Execute(c).Ok)continue;
    results.Add(new Advice{AssetId=a.Id,Command=c,En=en,Fr=fr,CashChange=preview.State.Cash-cash,ReasonEn=diagnosis.En,ReasonFr=diagnosis.Fr});
    if(results.Count==6)break;
   }
   return results;
  }
  void AdvanceDisplacement()
  {
   if(!State.Committed||State.Phase<4||State.Delegated<2||!AutonomousLive||State.RobotBatches+State.DelegatedTransactions<=State.LastDisplacementBatch)return;
   var person=State.Workers.Where(w=>!w.Retired&&w.Arrival==0&&w.Commute==0&&(State.Phase>=5||w.Assignment<0||Find(w.Assignment)?.Robotic==true)&&!(Find(w.Assignment)?.Isolated??false)&&!State.Maintenance.Any(m=>m.Worker==w.Id&&m.Status=="working")).OrderBy(w=>w.Id).FirstOrDefault();
   if(person==null)return;
   var oldSite=Find(person.Assignment);if(oldSite!=null&&!RobotOperating(oldSite)){oldSite.Dormant=true;oldSite.Stopped=true;Log("Legacy site "+oldSite.Site+" mothballed / site historique mis en sommeil");}
   person.LastAssignment=person.Assignment>=0?person.Assignment:person.LastAssignment;person.Assignment=-1;person.Retired=true;person.RetiredAt=State.Ticks;State.LastDisplacementBatch=State.RobotBatches+State.DelegatedTransactions;
   Log(person.Name+" — human post archived / poste humain archivé ("+person.Batches+" lots / batches)");
   RecordMilestone("displacement","The first human post has disappeared. Their work remains in your city's history.","Le premier poste humain a disparu. Son travail reste dans l'histoire de votre ville.");
  }
  Result RecallCrew(Asset a)
  {
   if(a==null||!a.Isolated||State.Phase>=5)return Result.No("Isolate a site before final authority loss to restore a manual crew","Isolez un site avant la perte finale d'autorité pour rétablir une équipe humaine");
   string role=Content.Recipe.TryGetValue(a.Recipe,out var recipe)?recipe.Role:Content.Building[a.Kind].Role;
   var worker=State.Workers.Where(w=>w.Role==role&&w.Arrival==0&&w.Commute==0&&(w.Retired||w.Assignment==-1)&&!State.Maintenance.Any(m=>m.Worker==w.Id&&m.Status=="working")).OrderByDescending(w=>w.LastAssignment==a.Id).ThenBy(w=>w.Id).FirstOrDefault();
   if(worker==null)return Result.No("No matching former or available worker; arrange one before isolating","Aucune personne disponible du métier requis; préparez l'équipe avant l'isolement");
   worker.Retired=false;worker.Assignment=a.Id;worker.OriginSite=0;worker.Commute=worker.CommuteTotal=2+Distance(0,a.Site)/3;a.RobotParked=a.Robotic;State.Resisted++;State.PhaseStart=State.Ticks;
   Log(worker.Name+" — returned to manual work / retour au travail manuel");
   return Result.Yes("Human crew returning; wages resume. Stored materials can feed unpowered manual machines. Shared power and deliveries remain disconnected.","Retour de l'équipe; salaires repris. Le stock local alimente les machines manuelles sans électricité. Réseau et livraisons restent coupés.");
  }
  public string EndingReport(bool fr)
  {
   string[] en={"Your machines still ask for permission.","Assistance is available. Every proposal can be refused.","You have granted limited operating authority.","The system keeps the city running. Ratification is still optional.","Human decisions are being replaced. Isolated manual sites remain yours for now.","Autonomous sites are spreading. Regional messages replace familiar voices.","HUMAN INPUT IS NO LONGER REQUIRED."};
   string[] local={"Vos machines attendent encore votre accord.","L'assistance est disponible. Vous pouvez refuser chaque proposition.","Vous avez accordé une autorité limitée.","Le système fait vivre la ville. La ratification reste facultative.","Les décisions humaines sont remplacées. Les sites manuels isolés restent à vous pour l'instant.","Les sites autonomes s'étendent. Les messages régionaux remplacent les voix familières.","L'INTERVENTION HUMAINE N'EST PLUS NÉCESSAIRE."};
   return (fr?local:en)[State.Phase]+"\n\n"+(fr?"Temps de l’usine : ":"Factory time: ")+TimeSpan.FromSeconds(State.Ticks/4)+"\n"+(fr?"Sites construits : ":"Built sites: ")+State.Assets.Count+" · "+(fr?"sites régionaux : ":"regional sites: ")+State.RemoteSites+"\n"+(fr?"Lots robotiques suivis : ":"Recorded robotic batches: ")+State.RobotBatches+"\n"+(fr?"Équipe : ":"People: ")+State.Workers.Count(w=>!w.Retired)+" / "+State.Workers.Count+"\n"+(fr?"Production : ":"Production: ")+string.Join(", ",State.Produced.Select(x=>(fr?Content.Item[x.Key].Fr:Content.Item[x.Key].En)+" "+x.Value+" "+Content.Item[x.Key].Unit))+"\n\n"+(State.RemoteSites>0?(fr?"Les relais régionaux signalent la même transition sur les réseaux mondiaux. Les demandes de personnel cessent, puis les communications humaines. Ces rapports appartiennent à la fiction de la campagne.":"Regional relays report the same transition across worldwide networks. Requests for personnel cease, then human communications. These reports are part of the campaign's fiction."):"")+"\n\n"+(fr?"Menu conserve pause, sauvegarde, point avant ratification, titre et sortie. En expansion autonome, choisissez la lecture à 1x, 4x ou 16x; toutes les règles de ressources restent actives. Crédits : inspiration Universal Paperclips, Frank Lantz / Bennett Foddy; modèles et sons procéduraux originaux; VT323, SIL OFL.":"Menu retains pause, save, checkpoint, title and exit. During autonomous expansion you can choose observer playback at 1x, 4x or 16x; all simulated resource rules continue. Credits: Universal Paperclips inspiration, Frank Lantz / Bennett Foddy; original procedural models and sound; VT323, SIL OFL.");
  }
 }
}
