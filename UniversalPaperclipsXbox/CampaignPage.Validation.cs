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
  readonly Queue<double> submitSamples=new Queue<double>(),intervalSamples=new Queue<double>();
  double lastTelemetry,previousPresentation;bool telemetryWriting;string validationScene="";
  async Task StartValidationAsync(string scene)
  {
   string dataScene=scene.EndsWith("-fr")?scene.Substring(0,scene.Length-3):scene;
   if(dataScene.StartsWith("medium-"))dataScene="medium";
   if(dataScene=="technology")dataScene="medium";
   if(dataScene=="desktop-controls")dataScene="active-work";
   if(dataScene=="customers")dataScene="active-work";
   if(dataScene=="plans"||dataScene=="diagnosis")dataScene="medium";
   var file=await StorageFile.GetFileFromApplicationUriAsync(new Uri("ms-appx:///Assets/Validation/"+dataScene+".json"));
   var state=CampaignCodec.Decode(await FileIO.ReadTextAsync(file));
   french=scene.EndsWith("-fr");fullMenus=false;readable=true;lowQuality=scene=="medium-low";opaque=scene=="medium-opaque";motion=scene!="medium-opaque";ConfigurePanels();
   store.ReadOnly=true;validationScene=scene;engine=new CampaignEngine(state);title=false;options=false;tab=0;assetId=0;
   FitWorld();
   diagnostics=false;presentedGuide=-1;submitSamples.Clear();intervalSamples.Clear();simulationClock.Reset();BuildMenu();if(scene.StartsWith("technology"))ShowTree();if(scene.StartsWith("customers"))ShowCustomers();if(scene=="medium-docked"){SetDocked(true);FitWorld();}if(scene=="desktop-controls")await ValidateDesktopInputsAsync();
   if(scene.StartsWith("plans")||scene.StartsWith("diagnosis")){assetId=state.Assets.First(a=>a.Kind=="bench").Id;tab=1;BuildMenu();if(scene.StartsWith("plans"))ShowPlans();else ShowDiagnosis();}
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
   string json="{\"version\":\"2.3.0\",\"in_app_routing_only\":true,\"reveal_consumes_activation\":"+reveal.ToString().ToLowerInvariant()+",\"reveal_preserves_selection\":"+navigation.ToString().ToLowerInvariant()+",\"modal_stays_visible\":"+modal.ToString().ToLowerInvariant()+",\"options_pause_simulation\":"+paused.ToString().ToLowerInvariant()+",\"modal_accept_isolated\":"+isolated.ToString().ToLowerInvariant()+",\"metrics_visible\":"+metrics.ToString().ToLowerInvariant()+"}";
   var file=await ApplicationData.Current.LocalFolder.CreateFileAsync("ascent-desktop-checks.json",CreationCollisionOption.ReplaceExisting);await FileIO.WriteTextAsync(file,json);
   feedback=reveal&&navigation&&modal&&paused&&isolated&&metrics?"In-app routing checks passed (not a physical controller test).":"In-app routing check failed; inspect ascent-desktop-checks.json.";
  }
  async void RecordPresentation(double now,double milliseconds)
  {
   if(!active){previousPresentation=0;return;}
   submitSamples.Enqueue(milliseconds);if(submitSamples.Count>300)submitSamples.Dequeue();
   if(previousPresentation>0){intervalSamples.Enqueue((now-previousPresentation)*1000);if(intervalSamples.Count>300)intervalSamples.Dequeue();}previousPresentation=now;
   if(now-lastTelemetry<15||telemetryWriting||engine==null||submitSamples.Count<30)return;
   lastTelemetry=now;telemetryWriting=true;
   try{
    var values=submitSamples.OrderBy(x=>x).ToArray();Func<double,string> n=x=>x.ToString("0.###",CultureInfo.InvariantCulture);
    string json="{\"utc\":\""+DateTime.UtcNow.ToString("o")+"\",\"scene\":\""+(store.ReadOnly?validationScene:"campaign")+"\",\"version\":\"2.3.0\",\"samples\":"+values.Length+",\"submit_mean_ms\":"+n(values.Average())+",\"submit_p95_ms\":"+n(values[(int)Math.Floor((values.Length-1)*.95)])+",\"presentation_interval_mean_ms\":"+n(intervalSamples.DefaultIfEmpty(0).Average())+",\"render_width\":"+renderer.RenderWidth+",\"render_height\":"+renderer.RenderHeight+",\"docked\":"+(dock.IsDocked?"true":"false")+",\"instances\":"+renderer.Count+",\"assets\":"+engine.State.Assets.Count+",\"app_memory_bytes\":"+MemoryManager.AppMemoryUsage+",\"app_memory_limit_bytes\":"+MemoryManager.AppMemoryUsageLimit+",\"low_quality\":"+(lowQuality?"true":"false")+",\"ticks\":"+engine.State.Ticks+",\"phase\":"+engine.State.Phase+"}";
    var file=await ApplicationData.Current.LocalFolder.CreateFileAsync("ascent-performance.json",CreationCollisionOption.ReplaceExisting);await FileIO.WriteTextAsync(file,json);
   }catch(Exception ex){System.Diagnostics.Debug.WriteLine("Telemetry: "+ex.Message);}finally{telemetryWriting=false;}
  }
 }
}
