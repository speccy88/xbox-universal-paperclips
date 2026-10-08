using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UniversalPaperclipsXbox.Ascent;
partial class Program
{
 static void PlaytestHarness(string folder)
 {
  Directory.CreateDirectory(folder);
  var rows=new List<string>{"seed,policy,seconds,era,phase,cash,manual_commands,cash_below_one_seconds,longest_policy_action_gap_seconds,no_running_line_seconds,productive_without_policy_action_seconds,delivered_customers,missed_customers,setback_recovered,chapter_seconds"};
  var losses=new List<string>{"seed,policy,status,configured_asset_seconds"};
  foreach(var spec in new[]{(17u,"volume"),(29u,"precision"),(103u,"integrated")}){
   var state=GuidedWorkshop(null,spec.Item1);var policy=new FactoryPolicy(state,spec.Item2){UsePlans=true};var e=policy.E;
   var durations=new Dictionary<string,decimal>();int crisis=0,gap=0,maxGap=0,idle=0,productive=0;long outageAt=-1,restoreAt=-1;int generator=-1;bool restored=false,recovered=false;decimal beforeOutput=0;
   for(;state.Ticks<12*3600*4;){
    if(state.Ticks%4==0){
     int actions=policy.Actions;
     // A player can close dispatch and stop a generator. Use real commands and
     // retain all inventory, wages, reservations and damage during the setback.
     if(outageAt<0&&state.Tech>=3&&state.Assets.Any(a=>a.Kind=="generator"&&a.Construction==0)){
      generator=state.Assets.First(a=>a.Kind=="generator"&&a.Construction==0).Id;
      Check(Cmd(e,CommandKind.Stop,generator));if(state.AutomaticShipping)Check(Cmd(e,CommandKind.ToggleDispatch));
      outageAt=state.Ticks;beforeOutput=state.Produced.Values.Sum();
     }
     if(outageAt>=0&&!restored&&state.Ticks-outageAt>=240){
      Check(Cmd(e,CommandKind.Stop,generator));if(!state.AutomaticShipping)Check(Cmd(e,CommandKind.ToggleDispatch));
      restored=true;restoreAt=state.Ticks;
     }
     policy.Decide();
     if(state.Cash<1)crisis++;
     bool running=state.Assets.Any(a=>a.Id!=0&&a.Status=="running");if(!running)idle++;
     if(actions==policy.Actions){gap++;if(running)productive++;}else gap=0;maxGap=Math.Max(maxGap,gap);
     if(restored&&state.Ticks-restoreAt>120&&running&&state.Produced.Values.Sum()>beforeOutput)recovered=true;
    }
    e.Tick();foreach(var asset in state.Assets.Where(a=>a.Id!=0&&a.Construction==0&&a.Recipe!=""))CampaignEngine.Add(durations,asset.Status,.25m);
    if(state.Ticks%2400==0)Conservation(e);
    if(state.Phase==6)break;
   }
   Conservation(e);File.WriteAllText(Path.Combine(folder,spec.Item2+"-final.json"),CampaignCodec.Encode(state));
   rows.Add(string.Join(",",spec.Item1,spec.Item2,state.Ticks/4,state.Tech,state.Phase,state.Cash,policy.Actions,crisis,maxGap,idle,productive,state.DeliveredOrders,state.MissedOrders,recovered,string.Join("/",state.ChapterTicks.Select(t=>t/4))));
   foreach(var loss in durations.OrderBy(x=>x.Key))losses.Add(spec.Item1+","+spec.Item2+","+loss.Key+","+loss.Value);
   File.WriteAllLines(Path.Combine(folder,"playtest-policies.csv"),rows);File.WriteAllLines(Path.Combine(folder,"playtest-losses.csv"),losses);
   Console.WriteLine(rows.Last());Console.WriteLine("next="+e.ResearchNeeds(false)+"; "+string.Join("/",state.Assets.GroupBy(a=>a.Status).Select(g=>g.Key+":"+g.Count())));
   Check(restored&&recovered&&state.Phase==6);
   decimal output=state.Produced.Values.Sum();for(int t=0;t<3600*4;t++)e.Tick();Conservation(e);Check(state.Workers.All(w=>w.Retired)&&e.AutonomousLive&&state.Produced.Values.Sum()>output);
   Console.WriteLine("  autonomous hour passed, cash="+state.Cash);
  }
  File.WriteAllText(Path.Combine(folder,"METHOD.md"),"Engineering policies, accelerated in wall time but normal fixed-step simulation. Guided opening, real command-only purchases/production/plans, then 60 simulated seconds of stopped generation and disabled automatic dispatch. Three seeds and strategies, no grants. Metrics after guided workshop: accepted scripted commands are not human input counts; action gaps/no running lines do not imply no useful available action. Productive inactivity means at least one non-founder running line while the policy issues no accepted manual command. Summed asset-seconds can exceed elapsed seconds. Automated completions are not human playtests or enjoyment/pacing acceptance.");
 }
}
