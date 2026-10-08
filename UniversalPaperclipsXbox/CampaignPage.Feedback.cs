using System;
using System.Linq;
using Windows.Media.Playback;
namespace UniversalPaperclipsXbox
{
 public sealed partial class CampaignPage
 {
  double soundVolume=1,lastDeliverySound;string observedJourney="";int observedCelebrations,observedDeliveries;
  void ObserveJourney()
  {
   if(engine==null||title)return;var s=engine.State;
   if(observedJourney!=s.RunId){observedJourney=s.RunId;observedCelebrations=s.Celebrations.Count;observedDeliveries=s.DeliveredShipments;return;}
   if(s.Celebrations.Count>observedCelebrations){var beat=s.Celebrations.Last();observedCelebrations=s.Celebrations.Count;feedback=french?beat.Fr:beat.En;goalNoticeUntil=clock.Elapsed.TotalSeconds+10;Sound(beat.Code.StartsWith("built-")?"build":"milestone");}
   if(s.DeliveredShipments>observedDeliveries){observedDeliveries=s.DeliveredShipments;if(clock.Elapsed.TotalSeconds-lastDeliverySound>2){lastDeliverySound=clock.Elapsed.TotalSeconds;Sound("delivery");}}
  }
  void WorkAudio(bool playing)
  {
   double workers=engine==null?0:Math.Min(1,engine.State.Workers.Count(w=>!w.Retired&&w.Arrival==0)/8.0);
   double machines=engine==null?0:Math.Min(1,engine.State.Assets.Count(a=>a.Status=="running"&&a.Recipe!=""&&a.Id!=0)/5.0);
   double deliveries=engine==null?0:Math.Min(1,engine.State.Shipments.Count/4.0);
   foreach(var layer in new[]{new{Id="people",Level=.16*workers},new{Id="workshop",Level=.11*machines},new{Id="haul",Level=.1*deliveries}}){
    if(!audio.TryGetValue(layer.Id,out var player))continue;player.Volume=soundVolume*layer.Level;
    if(playing&&player.Volume>0){if(player.PlaybackSession.PlaybackState!=MediaPlaybackState.Playing)player.Play();}else player.Pause();
   }
  }
 }
}
