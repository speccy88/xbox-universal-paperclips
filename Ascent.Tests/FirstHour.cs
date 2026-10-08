using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UniversalPaperclipsXbox.Ascent;
partial class Program
{
 static void FirstHour(string folder)
 {
  Directory.CreateDirectory(folder);var rows=new List<string>{"seed,policy,active_seconds,era,cash,manual_accepted_commands,delivered_customers,missed_customers,powered_asset_seconds,no_running_lines_seconds,chapter_seconds"};
  foreach(var spec in new[]{(17u,"volume"),(29u,"precision"),(103u,"integrated")}){
   var s=GuidedWorkshop(null,spec.Item1);var policy=new FactoryPolicy(s,spec.Item2){UsePlans=true,EraLimit=3};var e=policy.E;double powered=0;int stopped=0;
   for(;s.Ticks<3600*4;){
    if(s.Ticks%4==0){policy.Decide();if(!s.Assets.Any(a=>a.Id!=0&&a.Status=="running"))stopped++;}
    e.Tick();powered+=s.Assets.Count(a=>a.Status=="running"&&Content.Recipe.ContainsKey(a.Recipe)&&Content.Recipe[a.Recipe].KW>0)*CampaignEngine.Step;
    if(s.Ticks%240==0)Conservation(e);
   }
   Conservation(e);rows.Add(string.Join(",",spec.Item1,spec.Item2,s.Ticks/4,s.Tech,s.Cash,policy.Actions,s.DeliveredOrders,s.MissedOrders,powered,stopped,string.Join("/",s.ChapterTicks.Select(t=>t/4))));
   File.WriteAllText(Path.Combine(folder,spec.Item2+"-hour.json"),CampaignCodec.Encode(s));Console.WriteLine(rows.Last());
   Check(s.Tech>=3&&powered>60&&s.Cash>0);
   if(spec.Item2=="precision")Check(CampaignEngine.Get(s.Produced,"hooks")>=200&&CampaignEngine.Get(s.Produced,"screws")>=400);
   if(spec.Item2=="integrated")Check(CampaignEngine.Get(s.Produced,"ore")>=20&&CampaignEngine.Get(s.Produced,"concentrate")>=14);
  }
  File.WriteAllLines(Path.Combine(folder,"first-hour.csv"),rows);
  File.WriteAllText(Path.Combine(folder,"METHOD.md"),"Scripted, accelerated engineering runs, not human playtests. First 9–10 minutes follow visible guided controls without gifts; thereafter a command policy buys, assigns and chooses products, with optional stock plans. Customer contracts are deliberately accepted only with deliverable stock; this does not prove a novice can forecast an order. Idle-line time counts seconds with no running non-founder line, not player boredom or absence of useful actions. Choices outside this policy remain available. No pacing or enjoyment acceptance is implied.");
 }
}
