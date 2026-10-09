using System;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using Windows.Storage;
using Windows.System;
using UniversalPaperclipsXbox.Ascent;
namespace UniversalPaperclipsXbox
{
 public sealed partial class CampaignPage
 {
  #if DEBUG
  const string BuildConfiguration="Debug";
#else
  const string BuildConfiguration="Release .NET Native";
#endif
  readonly string telemetrySession=Guid.NewGuid().ToString("N");
  readonly long[] intervalHistogram=new long[251],submitHistogram=new long[201];long measuredIntervals,slowIntervals;double intervalTotal,intervalMax;
  void ResetMeasurements(){Array.Clear(intervalHistogram,0,intervalHistogram.Length);Array.Clear(submitHistogram,0,submitHistogram.Length);measuredIntervals=slowIntervals=0;intervalTotal=intervalMax=0;previousPresentation=0;}
  readonly Queue<double> submitSamples=new Queue<double>(),intervalSamples=new Queue<double>();
  double lastTelemetry,previousPresentation;bool telemetryWriting;string validationScene="";
  async Task StartValidationAsync(string scene)
  {
   string dataScene=scene.EndsWith("-fr")?scene.Substring(0,scene.Length-3):scene;
   if(dataScene=="direct-controls")dataScene="direct-start";
   if(dataScene.StartsWith("medium-"))dataScene="medium";
   if(dataScene=="technology")dataScene="medium";
   if(dataScene.StartsWith("persistence-"))dataScene="medium";
   if(dataScene=="ending-controls")dataScene="endgame";if(dataScene=="exceptions")dataScene="medium";
   if(dataScene=="desktop-controls")dataScene="active-work";
   if(dataScene=="customers")dataScene="active-work";
   if(new[]{"plans","diagnosis","people","staff-policy","repair-policy","operations-controls"}.Contains(dataScene))dataScene="medium";
   var file=await StorageFile.GetFileFromApplicationUriAsync(new Uri("ms-appx:///Assets/Validation/"+dataScene+".json"));
   var state=CampaignCodec.Decode(await FileIO.ReadTextAsync(file));
   french=scene.EndsWith("-fr");fullMenus=scene.StartsWith("advice")||scene=="erosion"||scene=="ending-controls";readable=true;lowQuality=scene=="medium-low";opaque=scene=="medium-opaque";motion=scene!="medium-opaque";ConfigurePanels();
   store.ReadOnly=true;validationScene=scene;engine=new CampaignEngine(state);title=false;options=false;tab=0;assetId=0;
   FitWorld();
   diagnostics=false;presentedGuide=-1;submitSamples.Clear();intervalSamples.Clear();ResetMeasurements();simulationClock.Reset();BuildMenu();if(scene.StartsWith("technology"))ShowTree();if(scene.StartsWith("customers"))ShowCustomers();if(scene=="medium-docked"){SetDocked(true);FitWorld();}if(scene=="desktop-controls")await ValidateDesktopInputsAsync();
   if(scene=="direct-controls")await ValidateDirectAsync();
   if(scene.StartsWith("persistence-"))await ValidatePersistenceAsync(scene=="persistence-reopen");
   if(scene=="operations-controls")await ValidateOperationsAsync();
   if(scene.StartsWith("advice")){tab=9;BuildMenu();ShowAdvice();}
   if(scene=="erosion"){tab=9;BuildMenu();SetDocked(true);}
   if(scene=="ending-controls")await ValidateEndingAsync();
   if(scene=="exceptions")ShowExceptions();
   if(scene.StartsWith("people"))ShowReport(engine.WorkforceStory(french));
   if(scene.StartsWith("staff-policy"))ShowPolicy("staff");if(scene=="repair-policy")ShowPolicy("repair");
   if(scene.StartsWith("plans")||scene.StartsWith("diagnosis")){assetId=state.Assets.First(a=>a.Kind=="bench").Id;tab=1;BuildMenu();if(scene.StartsWith("plans"))ShowPlans();else ShowDiagnosis();}
  }
  async Task ValidateEndingAsync()
  {
   string before=CampaignCodec.Encode(engine.State);var rejected=engine.Execute(new Command{Kind=CommandKind.Stop,Target=1});bool locked=!rejected.Ok&&rejected.En.Contains("Observer")&&before==CampaignCodec.Encode(engine.State);
   Input(UniversalPaperclipsXbox.Input.GameAction.Pause);engine.Paused=options;long tick=engine.State.Ticks;
   string[] actions={"save","checkpoint","title","exit","language","motion","readable"};bool controls=actions.All(id=>entries.Any(e=>e.Action==id));
   await Task.Delay(450);bool pause=engine.State.Ticks==tick&&options;
   selected=0;Input(UniversalPaperclipsXbox.Input.GameAction.Make);bool isolation=!options&&engine.State.Ticks==tick;
   ShowReport(engine.EndingReport(french));await Task.Delay(250);bool reportVisible=report&&details;bool reportStart=MenuScroll.VerticalOffset<1;
   var results=new[]{locked,controls,pause,isolation,reportVisible,reportStart};string[] names={"fictional_command_rejected","real_controls_available","ending_pause","modal_accept_isolated","journey_and_credits","report_opens_at_start"};
   string json="{\"version\":\"2.4.2\",\"in_app_routing_only\":true,"+string.Join(",",names.Select((name,i)=>"\""+name+"\":"+results[i].ToString().ToLowerInvariant()))+"}";
   var file=await ApplicationData.Current.LocalFolder.CreateFileAsync("ascent-ending-checks.json",CreationCollisionOption.ReplaceExisting);await FileIO.WriteTextAsync(file,json);
   feedback=results.All(x=>x)?"Ending routing checks passed. Physical input untested.":"Ending routing failed.";
  }
  async Task ValidateOperationsAsync()
  {
   assetId=engine.State.Assets.First(a=>a.Kind=="bench").Id;tab=1;BuildMenu();ShowPlans();
   string before=CampaignCodec.Encode(engine.State);Input(UniversalPaperclipsXbox.Input.GameAction.Make);
   bool manualIsolated=before==CampaignCodec.Encode(engine.State);
   selected=0;Input(UniversalPaperclipsXbox.Input.GameAction.Activate);bool plan=engine.PlanFor(assetId)?.Enabled==true;
   Apply(new Command{Kind=CommandKind.Queue,Target=assetId,Key=engine.Find(assetId).Recipe,Amount=1});bool overrideWorks=engine.PlanFor(assetId)?.Enabled==false;
   ShowPolicy("staff");int workers=engine.State.Workers.Count;decimal cash=engine.State.Cash;selected=0;Input(UniversalPaperclipsXbox.Input.GameAction.Activate);
   bool coverage=engine.State.Rules.Staffing&&engine.State.Rules.Pattern.Count>0&&engine.State.Workers.Count==workers&&engine.State.Cash==cash;
   ShowPolicy("repair");selected=0;Input(UniversalPaperclipsXbox.Input.GameAction.Activate);bool repair=engine.State.Rules.Maintenance==1;
   bool roundtrip=CampaignCodec.Encode(CampaignCodec.Decode(CampaignCodec.Encode(engine.State)))==CampaignCodec.Encode(engine.State);
   Input(UniversalPaperclipsXbox.Input.GameAction.Pause);engine.Paused=options;long ticks=engine.State.Ticks;await Task.Delay(400);bool pause=options&&ticks==engine.State.Ticks;
   Input(UniversalPaperclipsXbox.Input.GameAction.Pause);ShowPolicy("staff");
   var checks=new[]{manualIsolated,plan,overrideWorks,coverage,repair,roundtrip,pause};
   string[] names={"A_does_not_order_under_panel","X_enables_plan","manual_order_suspends_plan","coverage_saves_without_hiring_or_spending","repair_policy_changes","state_roundtrip","options_pause"};
   string json="{\"version\":\"2.4.2\",\"in_app_routing_only\":true,"+string.Join(",",names.Select((name,i)=>"\""+name+"\":"+checks[i].ToString().ToLowerInvariant()))+"}";
   var file=await ApplicationData.Current.LocalFolder.CreateFileAsync("ascent-operations-checks.json",CreationCollisionOption.ReplaceExisting);await FileIO.WriteTextAsync(file,json);
   feedback=checks.All(x=>x)?"Operating-panel routing checks passed. Physical input untested.":"Operating-panel routing failed; inspect evidence.";
  }
  async Task ValidateDesktopInputsAsync()
  {
   string before=CampaignCodec.Encode(engine.State);
   SetDocked(true);Input(UniversalPaperclipsXbox.Input.GameAction.Activate);
   bool reveal=!dock.IsDocked&&before==CampaignCodec.Encode(engine.State);
   SetDocked(true);int oldSelection=selected;Input(UniversalPaperclipsXbox.Input.GameAction.Next);
   bool navigation=!dock.IsDocked&&selected==oldSelection;
   SetDocked(true);Input(UniversalPaperclipsXbox.Input.GameAction.Pause);long ticks=engine.State.Ticks;
   SetDocked(true);bool modal=options&&!dock.IsDocked;
   await Task.Delay(400);bool paused=engine.State.Ticks==ticks;
   before=CampaignCodec.Encode(engine.State);selected=0;Input(UniversalPaperclipsXbox.Input.GameAction.Make);
   bool isolated=!options&&before==CampaignCodec.Encode(engine.State);
   bool metrics=MetricsWindow.Visibility==Windows.UI.Xaml.Visibility.Visible;
   string json="{\"version\":\"2.4.2\",\"in_app_routing_only\":true,\"reveal_consumes_activation\":"+reveal.ToString().ToLowerInvariant()+",\"reveal_preserves_selection\":"+navigation.ToString().ToLowerInvariant()+",\"modal_stays_visible\":"+modal.ToString().ToLowerInvariant()+",\"options_pause_simulation\":"+paused.ToString().ToLowerInvariant()+",\"modal_accept_isolated\":"+isolated.ToString().ToLowerInvariant()+",\"metrics_visible\":"+metrics.ToString().ToLowerInvariant()+"}";
   var file=await ApplicationData.Current.LocalFolder.CreateFileAsync("ascent-desktop-checks.json",CreationCollisionOption.ReplaceExisting);await FileIO.WriteTextAsync(file,json);
   feedback=reveal&&navigation&&modal&&paused&&isolated&&metrics?"In-app routing checks passed (not a physical controller test).":"In-app routing check failed; inspect ascent-desktop-checks.json.";
  }
  async void RecordPresentation(double now,double milliseconds)
  {
   if(!active){previousPresentation=0;return;}
   submitHistogram[Math.Min(200,Math.Max(0,(int)(milliseconds*4)))]++;
   submitSamples.Enqueue(milliseconds);if(submitSamples.Count>300)submitSamples.Dequeue();
   if(previousPresentation>0){double interval=(now-previousPresentation)*1000;intervalHistogram[Math.Min(250,Math.Max(0,(int)interval))]++;measuredIntervals++;intervalTotal+=interval;intervalMax=Math.Max(intervalMax,interval);if(interval>33.34)slowIntervals++;intervalSamples.Enqueue(interval);if(intervalSamples.Count>300)intervalSamples.Dequeue();}previousPresentation=now;
   if(now-lastTelemetry<15||telemetryWriting||submitSamples.Count<30)return;
   lastTelemetry=now;telemetryWriting=true;
   try{
    var values=submitSamples.OrderBy(x=>x).ToArray();Func<double,string> n=x=>x.ToString("0.###",CultureInfo.InvariantCulture);
    var state=engine?.State;
    string json="{\"configuration\":\""+BuildConfiguration+"\",\"session\":\""+telemetrySession+"\",\"renderer_ready\":"+renderer.Ready.ToString().ToLowerInvariant()+",\"measured_intervals\":"+measuredIntervals+",\"interval_total_ms\":"+n(intervalTotal)+",\"interval_max_ms\":"+n(intervalMax)+",\"intervals_over_33ms\":"+slowIntervals+",\"interval_histogram_1ms\":["+string.Join(",",intervalHistogram)+"],\"submit_histogram_quarter_ms\":["+string.Join(",",submitHistogram)+"],\"utc\":\""+DateTime.UtcNow.ToString("o")+"\",\"scene\":\""+(store.ReadOnly?validationScene:engine==null?"title":"campaign")+"\",\"version\":\"2.4.2\",\"samples\":"+values.Length+",\"submit_mean_ms\":"+n(values.Average())+",\"submit_p95_ms\":"+n(values[(int)Math.Floor((values.Length-1)*.95)])+",\"presentation_interval_mean_ms\":"+n(intervalSamples.DefaultIfEmpty(0).Average())+",\"render_width\":"+renderer.RenderWidth+",\"render_height\":"+renderer.RenderHeight+",\"docked\":"+(dock.IsDocked?"true":"false")+",\"instances\":"+renderer.Count+",\"assets\":"+(state?.Assets.Count??0)+",\"app_memory_bytes\":"+MemoryManager.AppMemoryUsage+",\"app_memory_limit_bytes\":"+MemoryManager.AppMemoryUsageLimit+",\"low_quality\":"+(lowQuality?"true":"false")+",\"ticks\":"+(state?.Ticks??0)+",\"phase\":"+(state?.Phase??0)+"}";
    var file=await ApplicationData.Current.LocalFolder.CreateFileAsync("ascent-performance.json",CreationCollisionOption.ReplaceExisting);await FileIO.WriteTextAsync(file,json);
   }catch(Exception ex){System.Diagnostics.Debug.WriteLine("Telemetry: "+ex.Message);}finally{telemetryWriting=false;}
  }
 }
}
