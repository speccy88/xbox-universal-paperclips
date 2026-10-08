using System;
using System.Linq;
using UniversalPaperclipsXbox.Ascent;
namespace UniversalPaperclipsXbox.Rendering
{
 public static class SceneTraffic
 {
  // Representative vehicles follow connected district roads. Their progress comes
  // from the real shipment countdown, including deliveries to the starting yard.
  public static void RoadPoint(double sx,double sz,double tx,double tz,double progress,out double x,out double z,out double yaw)
  {
   double first=Math.Abs(sx+2),middle=Math.Abs(tz-sz),last=Math.Abs(tx+2),distance=(first+middle+last)*Math.Max(0,Math.Min(1,progress));
   if(distance<=first){x=sx-distance;z=sz;yaw=Math.PI;return;}
   distance-=first;if(distance<=middle){x=-2;z=sz+Math.Sign(tz-sz)*distance;yaw=Math.Sign(tz-sz)*Math.PI/2;return;}
   x=-2+Math.Min(last,distance-middle);z=tz;yaw=0;
  }
  public static void Draw(WorldRenderer r,CampaignState s,bool motion)
  {
   int lastRow=s.Assets.Where(a=>a.Road).Select(a=>a.Site/10).DefaultIfEmpty(0).Max();
   if(lastRow>0)r.Add(-2,.012,lastRow*2.6-1.8,.85,.04,lastRow*5.2+.85,.075,roughness:.95);
   foreach(var sh in s.Shipments.Take(40)){
    var dest=s.Assets.FirstOrDefault(a=>a.Id==sh.To);if(dest==null)continue;
    var source=s.Assets.FirstOrDefault(a=>a.Id==sh.From);double sx=-2,sz=-4;
    if(source!=null)SceneBuilder.Position(source.Site,out sx,out sz);else sz=-6;
    SceneBuilder.Position(dest.Site,out double tx,out double tz);sz-=1.8;tz-=1.8;
    double progress=motion?1-Math.Min(1,sh.Remaining/Math.Max(.25,sh.TravelSeconds>0?sh.TravelSeconds:sh.Remaining)):.5;
    RoadPoint(sx,sz,tx,tz,progress,out double x,out double z,out double yaw);
    bool truck=s.Tech>=3;double length=truck?1.05:.65;
    r.Add(x,.31,z,length,.16,.48,.32,yaw,red:.66,green:.77,blue:.8);
    if(truck){r.Add(x+Math.Cos(yaw)*.45,.6,z+Math.Sin(yaw)*.45,.36,.55,.48,.48,yaw,red:.7,green:.8,blue:.82);r.Add(x+Math.Cos(yaw)*.56,.68,z+Math.Sin(yaw)*.56,.12,.19,.42,.17,yaw,roughness:.15);}
    for(int k=0;k<4;k++){double px=-length*.3+(k%2)*length*.6,pz=-.28+(k/2)*.56;r.Cylinder(x+Math.Cos(yaw)*px-Math.Sin(yaw)*pz,.17,z+Math.Sin(yaw)*px+Math.Cos(yaw)*pz,.24,.12,.14,yaw:yaw,tilt:Math.PI/2);}
    int pieces=Math.Max(1,Math.Min(4,(int)Math.Ceiling((double)(sh.Amount*Content.Item[sh.Item].Mass)/8)));
    for(int k=0;k<pieces;k++)r.Add(x-.12*Math.Cos(yaw),.5+(k/2)*.18,z-.1+(k%2)*.2,.32,.17,.17,.62,yaw,roughness:.8);
   }
  }
 }
}
