using System;
using System.Linq;
using UniversalPaperclipsXbox.Ascent;
namespace UniversalPaperclipsXbox.Rendering
{
 public static class SceneBuilder
 {
  public static void Position(int site,out double x,out double z){x=(site%10)*3.4;z=(site/10)*5.2;}
  public static void Build(WorldRenderer r,CampaignState s,double time,bool motion,int selected=-1,bool manualPulse=false)
  {
   r.Clear();r.Add(14,-.25,12,180,.35,160,.24,roughness:1,red:.88,green:.95,blue:1);
   r.Add(14,-.04,29,44,.04,3.5,.09,roughness:1);
   for(int row=0;row<6;row++)if(s!=null&&s.Assets.Any(a=>a.Road&&a.Site/10==row)){
    double end=s.Assets.Where(a=>a.Road&&a.Site/10==row).Max(a=>(a.Site%10+Content.Building[a.Kind].Width)*3.4)-1;
    r.Add((end-2)/2,-.015,row*5.2-1.8,end+2,.035,.85,.07,roughness:.96);
    r.Add((end-2)/2,.015,row*5.2-2.27,end+2,.12,.1,.4);
    for(double k=-1;k<end;k+=1.8)r.Add(k,.01,row*5.2-1.8,.65,.02,.04,.6,red:1,green:.9,blue:.6);
   }
   if(s==null){r.Add(0,.03,0,2.4,.08,2.4,.62);return;}
   foreach(var a in s.Assets){Position(a.Site,out double x,out double z);x+=(Content.Building[a.Kind].Width-1)*1.7;double w=Content.Building[a.Kind].Width*3.4-.5;
    r.Add(x,.015,z,w,.05,2.6,a.Isolated?.12:.3);
    if(a.Road)r.Add(x,.01,z-1.6,1,.03,1,.32);
    if(a.Construction>0){double h=Math.Max(0,1-a.Construction/Content.Building[a.Kind].Seconds);r.Add(x,.1+h*.6,z,w*.85,.2+h,1.8,.67);for(int k=0;k<4;k++)r.Add(x-w/2+(k%2)*w,1,z-.9+(k/2)*1.8,.05,2,.05,.8);continue;}
    double cycle=motion?a.RunSeconds*3:0;double shade=a.Fault!=""?.28:a.Stopped?.36:.54;
    if(a.Id==selected){r.Add(x,.1,z-1.4,w,.08,.06,1);r.Add(x,.1,z+1.4,w,.08,.06,1);r.Add(x-w/2,.1,z,.06,.08,2.8,1);r.Add(x+w/2,.1,z,.06,.08,2.8,1);}
    if(s.Phase>=5&&(a.Kind=="housing"||a.Kind=="shelter"||a.Kind=="services"))shade=.3;
    if(a.Kind=="plot"){r.Add(x,.05,z,2.3,.1,2.3,.22,roughness:1);}
    else if(a.Kind=="bench"){r.Add(x,.7,z,2,.13,1,.72);for(int k=0;k<4;k++)r.Add(x-.8+(k%2)*1.6,.35,z-.4+(k/2)*.8,.1,.7,.1,.4);r.Add(x,.9,z,.8,.15,.4,.9);}
    else if(a.Kind=="housing"||a.Kind=="shelter"||a.Kind=="services"||a.Kind=="training"||a.Kind=="compute"||a.Kind=="lab"||a.Kind=="school"||a.Kind=="college"||a.Kind=="university"){
     double height=a.Kind=="shelter"?.8:1.5;r.Add(x,height/2,z,w*.85,height,1.9,shade);r.Add(x,height+.1,z,w,.2,2.15,.36);for(int k=0;k<4;k++)r.Add(x-w*.32+k*w*.2,height*.65,z-1,.25,.35,.04,.2);r.Add(x,height*.35,z-1,.35,height*.7,.05,.3);
     if(a.Kind=="compute")for(int k=0;k<5;k++)r.Add(x-w*.35+k*.5,height+.3,z,.18,.4,.18,.8);
    }else if(a.Kind=="solararray"){
     for(int k=0;k<8;k++){double px=x-w*.35+(k%4)*w*.23,pz=z-.65+(k/4)*1.25;r.Add(px,.35,pz,.09,.7,.09,.6);r.Add(px,.7,pz,w*.2,.09,1,.2);r.Add(px,.76,pz,.02,.02,.94,.9);}
    }else if(a.Kind=="windfarm"){
     r.Add(x,1.9,z,.18,3.8,.18,.9);r.Add(x,3.5,z-.2,.35,.35,.5,.7);for(int k=0;k<3;k++)for(int segment=1;segment<7;segment++){double angle=k*Math.PI*2/3+cycle*.25,d=segment*.22;r.Add(x+Math.Cos(angle)*d,3.5+Math.Sin(angle)*d,z-.5,.19,.19,.12,.95);}
    }else if(a.Kind=="batterybank"){
     for(int k=0;k<4;k++){r.Add(x-w*.3+k*w*.2,.65,z,.7,1.3,1.1,.7);r.Add(x-w*.3+k*w*.2,1.35,z,.5,.1,.7,.25);}r.Add(x,.2,z-.7,Math.Max(.1,(double)a.StoredKWh/20*w),.1,.12,.95);
    }else if(a.Kind=="hydroplant"){
     r.Add(x,.9,z,w,1.8,.8,.7);for(int k=0;k<5;k++)r.Add(x-w*.4+k*w*.2,.55,z-.5,.25,1,.4,.25);r.Add(x,.25,z+1,w,.2,1.7,.35);
    }else if(a.Kind=="mine"){
     for(int k=0;k<4;k++)r.Add(x,.05-k*.03,z,2.6-k*.5,.07,2.4-k*.4,.35-k*.04);
     r.Add(x-.8,.7,z,.12,1.5,.12,.7);r.Add(x+.8,.7,z,.12,1.5,.12,.7);r.Add(x,1.4,z,1.9,.15,.3,.75);
     r.Add(x,1,z,.9,.09,.1,.9,Math.Sin(cycle)*.5);
     if(s.InstalledTechnologies.Contains("excavators")){r.Add(x+1,.4,z,.8,.4,1.5,.4);r.Add(x+1,1,z,.6,.8,.8,.8);for(int k=0;k<5;k++)r.Add(x+1-k*.22,1.4+k*.06,z-.6,.3,.16,.2,.7);r.Add(x-.1,.9+Math.Sin(cycle)*.1,z-.6,.4,.35,.5,.3);}
    }else if(a.Kind=="smelter"||a.Kind=="steelworks"||EnergyCatalog.ByKind.ContainsKey(a.Kind)){
     r.Cylinder(x,.8,z,1.5,1.6,shade,roughness:.48);r.Cylinder(x,1.62,z,1.62,.12,.24);
     r.Cylinder(x+.7,1.5,z+.5,.3,3,.22);r.Add(x,.8,z-.8,.5,.5,.15,a.Status=="running"?.9:.1,red:1,green:.38,blue:.08,emission:a.Status=="running"?2:0);
     if(motion&&a.Status=="running")for(int k=0;k<3;k++)r.Add(x+.7,3+(time*.25+k*.5)%1.5,z+.5,.2+k*.07,.12,.2+k*.07,.48);
    }else if(a.Kind=="warehouse"){
     r.Add(x,1.2,z-1,w,2.4,.12,.5);r.Add(x-w/2,1.2,z,.12,2.4,2.1,.42);r.Add(x+w/2,.5,z,.12,1,2.1,.42);r.Add(x,2.5,z-.72,w,.15,.65,.4);
    }else{
     // Open-sided industrial hall: visible moving equipment, no opaque roof over the machines.
     if(Content.Building[a.Kind].Width>1){for(int k=0;k<4;k++)r.Add(x-w*.45+(k%2)*w*.9,1.2,z-1+(k/2)*2,.1,2.4,.1,.45);r.Add(x,2.4,z+.9,w,.2,.2,.6);}
     if(!SceneMachines.Draw(r,a,x,z,w,motion)){
     r.Add(x,.25,z,1.7,.5,1.1,.4);r.Add(x-.6,.9,z,.25,1.4,.9,shade);r.Add(x+.6,.9,z,.25,1.4,.9,shade);r.Add(x,1.6,z,1.6,.2,.8,shade);
     if(a.Kind=="mill"||a.Kind=="drawing"||a.Kind=="lathe")for(int k=0;k<3;k++)r.Cylinder(x-.5+k*.5,.75,z,.35,.85,.5,cycle,Math.PI/2,roughness:.2);
     else r.Add(x,1+Math.Sin(cycle)*.15,z,.7,.3,.6,.85);
     r.Add(x+1,.65,z+.4,.35,1.3,.3,.72); // Motor/control cabinet at each powered installation.
     }
    }
    SceneDetails.Installation(r,s,a,x,z,w,time,motion);
    int stock=Math.Min(12,(int)Math.Ceiling(Content.Mass(a.Stock)/8));for(int k=0;k<stock;k++)r.Add(x-w*.35+(k%3)*.38,.15+(k/6)*.3,z+.5+(k/3%2)*.35,.3,.28,.28,.55+(k%2)*.2);
    if(a.Robotic&&!a.RobotParked){r.Add(x+.7,.9,z-.8,.15,1.5,.15,.75);r.Add(x+.5,1.5,z-.8,.9,.15,.15,.85,Math.Sin(cycle));}
    if(a.Fault!=""){r.Add(x,2.7,z,.5,.5,.05,.95);r.Add(x,2.7,z-.04,.08,.35,.03,.1);}
   }
   var building=s.Assets.FirstOrDefault(a=>a.Construction>0&&a.Road);
   if(s.Tactile&&s.Phase<5){
    // Counter appliances work by themselves. Keep the founder beside the counter,
    // with hand motion only for an actual manual input, not appliance activity.
    Human(r,-1.55,.65,.9,motion&&manualPulse?time:0,manualPulse,"personal");
    if(building!=null){Position(building.Site,out double cx,out double cz);Human(r,cx-.6,cz-.8,.9,motion?time:0,true,"builder");}
   }
   else if(s.Phase<5&&(s.Assets[0].Status=="running"||building!=null)){Position(building?.Site??0,out double bx,out double bz);Human(r,bx-.6,bz-.8,.9,motion?time:0,true,building==null?"personal":"builder");}
   foreach(var worker in s.Workers.Take(80).Where(w=>w.Arrival==0&&!w.Retired&&!s.Maintenance.Any(m=>m.Worker==w.Id&&m.Status=="working"))){
    var a=s.Assets.FirstOrDefault(asset=>asset.Id==worker.Assignment)??s.Assets.FirstOrDefault(asset=>asset.Kind=="housing"||asset.Kind=="shelter")??s.Assets[0];Position(a.Site,out double x,out double z);x+=(Content.Building[a.Kind].Width-1)*1.7;
    double facing=0;bool working=worker.Assignment>=0&&a.Status=="running"&&worker.Commute==0;
    if(worker.Commute>0){Position(worker.OriginSite,out double ox,out double oz);SceneTraffic.RoadPoint(ox,oz-1.8,x,z-1.8,motion?1-worker.Commute/Math.Max(.25,worker.CommuteTotal):.5,out x,out z,out double heading);facing=heading-Math.PI/2;}
    else {x+=.6+(worker.Assignment<0?(worker.Id%3)*.35:0);z-=1.1;}
    Human(r,x,z,.8,motion&&(working||worker.Commute>0)?time:0,working,worker.Role,facing);
   }
   SceneTraffic.Draw(r,s,motion);
   foreach(var m in s.Maintenance.Where(m=>m.Status=="working").Take(20)){var a=s.Assets.First(asset=>asset.Id==m.AssetId);Position(a.Site,out double x,out double z);if(m.Worker==-2)Spider(r,x,z,time,motion);else Human(r,x-1,z-.5,.5,motion?time:0,true,"mechanic");}
   if(s.Phase>=3){
    bool live=s.Assets.Any(a=>a.Kind=="maintenance"&&a.Status=="running");int count=0;
    foreach(var a in s.Assets.Where(a=>a.Robotic&&!a.RobotParked&&!a.Isolated).Take(16)){
     Position(a.Site,out double x,out double z);bool running=a.Status=="running";
     Android(r,x-.8,z-.5,motion&&running?time:0);
     if(s.Phase>=5&&live&&count++<8)Spider(r,x+Math.Sin((motion?time*.2:0)+a.Id),z-1,time,motion);
    }
   }
   for(int site=0;site<s.RemoteSites;site++){double x=43+site*10,z=8+site*8;r.Add(x,-.1,z,8,.2,8,.45);for(int k=0;k<5;k++){r.Add(x-2+(k%3)*2,1,z-2+(k/3)*3,1.4,2,1.5,.65);r.Add(x-2+(k%3)*2,2.6,z-2+(k/3)*3,.3,1.3,.3,.4);}if(s.Phase>=5)Spider(r,x,z,motion?time:0,motion);}
  }
  static void Human(WorldRenderer r,double x,double z,double shade,double t,bool working=false,string role="",double facing=0){
   int first=r.Count;
   r.Cylinder(x,1.4,z,.23,.24,.48,red:1,green:.83,blue:.7,roughness:.9);
   r.Cylinder(x,1.54,z,.29,.09,.62,red:1,green:.76,blue:.39,roughness:.55);
   r.Add(x,1.04,z,.34,.49,.23,.4,red:.62,green:.79,blue:.86,roughness:.9);
   r.Add(x,1.14,z+.13,.25,.06,.014,.68,red:1,green:.86,blue:.5);
   for(int k=0;k<2;k++){
    double swing=t==0?0:Math.Sin(t*(working?3:4)+k*Math.PI)*.2;double leg=working?0:swing;
    r.Cylinder(x-.1+k*.2,.46,z+leg*.35,.12,.67,.28,roughness:.9);
    r.Add(x-.1+k*.2,.12,z+leg*.35+.055,.15,.13,.25,.16,roughness:.95);
    r.Cylinder(x-.24+k*.48,working?1.1:.98,z+(working?.27:-swing),.11,.46,.38,red:.62,green:.79,blue:.86,roughness:.9,tilt:working?.65+swing:swing);
   }
   if(working&&(role=="miner"||role=="builder")){r.Add(x,1.28+Math.Sin(t*3)*.12,z+.45,.055,.75,.055,.5,tilt:.7);r.Add(x,1.6+Math.Sin(t*3)*.12,z+.68,.45,.065,.08,.68);}
   if(role=="mechanic"){r.Add(x+.35,.16,z,.35,.26,.24,.26,red:.68,green:.81,blue:.84);r.Add(x+.35,.32,z,.14,.055,.08,.6);}
   if(facing!=0)for(int i=first;i<r.Count;i++){var b=r.Boxes[i];double dx=b.X-x,dz=b.Z-z;b.X=(float)(x+Math.Cos(facing)*dx-Math.Sin(facing)*dz);b.Z=(float)(z+Math.Sin(facing)*dx+Math.Cos(facing)*dz);b.Yaw+=(float)facing;r.Boxes[i]=b;}
  }
  static void Android(WorldRenderer r,double x,double z,double t){
   r.Cylinder(x,1.37,z,.24,.25,.72,roughness:.22);r.Add(x,1.05,z,.31,.42,.24,.45,roughness:.3);r.Add(x,1.4,z-.13,.16,.025,.02,.7,red:.5,green:.8,blue:.9,emission:.5);
   for(int k=0;k<2;k++){double p=Math.Sin(t*3+k*Math.PI)*.12;r.Cylinder(x-.1+k*.2,.51,z,.085,.66,.67,tilt:p);r.Cylinder(x-.22+k*.44,1.05,z+.15,.07,.48,.7,tilt:.6+p);r.Add(x-.1+k*.2,.12,z+.04,.14,.12,.24,.22);}
  }
  static void Spider(WorldRenderer r,double x,double z,double time,bool motion){r.Add(x,.45,z,.45,.2,.4,.8);for(int k=0;k<6;k++){double t=k*Math.PI/3+(motion?Math.Sin(time*5+k)*.12:0);r.Add(x+Math.Cos(t)*.4,.2,z+Math.Sin(t)*.4,.6,.06,.06,.55,t);}}
 }
}
