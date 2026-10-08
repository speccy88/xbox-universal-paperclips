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
   if(dataScene=="technology")dataScene="medium";
   if(dataScene=="customers")dataScene="active-work";
   var file=await StorageFile.GetFileFromApplicationUriAsync(new Uri("ms-appx:///Assets/Validation/"+dataScene+".json"));
   var state=CampaignCodec.Decode(await FileIO.ReadTextAsync(file));
   french=scene.EndsWith("-fr");fullMenus=false;readable=true;
   store.ReadOnly=true;validationScene=scene;engine=new CampaignEngine(state);title=false;options=false;tab=0;assetId=0;
   bool close=dataScene=="small"||dataScene=="opening"||dataScene=="workbench"||dataScene=="workshop"||dataScene=="active-work";
   renderer.Zoom=close?24:dataScene=="medium"?42:70;renderer.CameraX=close?12:25;renderer.CameraZ=close?-12:-13;
   diagnostics=false;presentedGuide=-1;submitSamples.Clear();intervalSamples.Clear();simulationClock.Reset();BuildMenu();if(scene.StartsWith("technology"))ShowTree();if(scene.StartsWith("customers"))ShowCustomers();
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
    string json="{\"utc\":\""+DateTime.UtcNow.ToString("o")+"\",\"scene\":\""+(store.ReadOnly?validationScene:"campaign")+"\",\"version\":\"2.1.4\",\"samples\":"+values.Length+",\"submit_mean_ms\":"+n(values.Average())+",\"submit_p95_ms\":"+n(values[(int)Math.Floor((values.Length-1)*.95)])+",\"presentation_interval_mean_ms\":"+n(intervalSamples.DefaultIfEmpty(0).Average())+",\"instances\":"+renderer.Count+",\"assets\":"+engine.State.Assets.Count+",\"app_memory_bytes\":"+MemoryManager.AppMemoryUsage+",\"app_memory_limit_bytes\":"+MemoryManager.AppMemoryUsageLimit+",\"low_quality\":"+(lowQuality?"true":"false")+",\"ticks\":"+engine.State.Ticks+",\"phase\":"+engine.State.Phase+"}";
    var file=await ApplicationData.Current.LocalFolder.CreateFileAsync("ascent-performance.json",CreationCollisionOption.ReplaceExisting);await FileIO.WriteTextAsync(file,json);
   }catch(Exception ex){System.Diagnostics.Debug.WriteLine("Telemetry: "+ex.Message);}finally{telemetryWriting=false;}
  }
 }
}
