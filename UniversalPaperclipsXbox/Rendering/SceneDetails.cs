using System;
using System.Linq;
using UniversalPaperclipsXbox.Ascent;
namespace UniversalPaperclipsXbox.Rendering
{
 // Shared, bounded geometry. All machinery/stock/crew activity comes from actual assets.
 public static class SceneDetails
 {
  public static void Installation(WorldRenderer r,CampaignState s,Asset a,double x,double z,double w,double time,bool motion)
  {
   bool running=a.Status=="running"&&!a.Stopped&&a.Fault=="";
   double t=motion?a.RunSeconds:0;
   if(a.Kind=="plot"){
    // Personal hand tool, not a free industrial workbench.
    r.Add(x-.5,.16,z-.3,.45,.1,.25,.21,red:.85,green:.9,blue:1);
    r.Add(x-.45,.23,z-.3,.27,.03,.025,.75,yaw:.3,roughness:.2);
    for(int k=0;k<Math.Min(9,(int)Math.Ceiling(CampaignEngine.Get(a.Stock,"scrap")*2));k++)r.Add(x+.45+(k%3)*.12,.13+(k/3)*.06,z-.2,.25,.055,.18,.3,yaw:k*.8,roughness:.85);
    if(CampaignEngine.Get(a.Stock,"wire")>0)Spool(r,x+.6,z+.4,.28,t);
    for(int k=0;k<s.Clippers;k++){
     double px=x-.72+(k%2)*1.0,pz=z-.55+(k/2)*1.02;
     r.Add(px,.4,pz,.66,.58,.52,.23,red:.72,green:.84,blue:.88);
     r.Add(px,.72,pz,.74,.06,.58,.6,roughness:.22);
     r.Add(px-.26,1.01,pz-.14,.08,.55,.12,.31);r.Add(px+.26,1.01,pz-.14,.08,.55,.12,.31);
     r.Add(px,1.26,pz-.14,.62,.08,.14,.5,roughness:.2);
     double press=running&&motion?.05*Math.Sin(t*Math.PI*2):0;
     r.Add(px,1.04+press,pz-.08,.12,.36,.12,.78,roughness:.16);
     r.Add(px,.77+press,pz,.3,.06,.28,.52,roughness:.25);
     if(CampaignEngine.Get(a.Stock,"wire")>0)Spool(r,px+.38,pz,.21,t);
     r.Add(px-.2,.5,pz+.275,.08,.07,.025,.8,red:.48,green:.75,blue:.68,emission:running?.7:0);
    }
    for(int k=0;k<4;k++){r.Add(x-1.3+(k%2)*2.6,.25,z-1.2+(k/2)*2.4,.055,.5,.055,.42);}
    return;
   }
   if(a.Kind=="bench"){
    Spool(r,x+.55,z,.24,t);
    r.Add(x-.5,.83,z,.25,.1,.34,.18);r.Add(x-.5,.91,z,.2,.025,.08,.8,roughness:.18);
    r.Add(x-.63,.85,z-.24,.08,.05,.35,.26,yaw:.4,red:.8,green:.9,blue:1);
    return;
   }
   // State lamps are accompanied by fault geometry and textual stop causes in the UI.
   r.Add(x+w*.42,1.48,z-.5,.12,.09,.1,.85,red:a.Fault!=""?1:.42,green:a.Fault!=""?.35:.76,blue:a.Fault!=""?.08:.75,emission:running||a.Fault!=""?1.3:0);
   bool industrial=a.Kind=="workshop"||a.Kind=="press"||a.Kind=="mill"||a.Kind=="drawing"||a.Kind=="lathe"||a.Kind=="controls"||a.Kind=="caster";
   if(industrial){
    if(w>4){
     r.Add(x,1.18,z-1.04,w*.92,2.3,.11,.2,roughness:.72);
     for(double k=-w*.42;k<w*.45;k+=.28)r.Add(x+k,1.16,z-.96,.035,2.2,.07,.32,roughness:.42);
     r.Add(x,2.42,z-.73,w,.14,.72,.24,roughness:.42);
     r.Add(x,2.32,z-.35,w*.8,.035,.035,.8,red:1,green:.82,blue:.55,emission:running?.7:0);
     for(int k=0;k<3;k++)r.Add(x-w*.26+k*w*.26,1.76,z-.88,w*.19,.35,.035,.25,red:.55,green:.75,blue:.88,roughness:.12);
    }
    // Guard rails, motor housing, vent fins, console and conduit.
    r.Cylinder(x+1,.5,z-.35,.34,.48,.26,tilt:Math.PI/2,red:.65,green:.78,blue:.86,roughness:.3);
    for(int k=0;k<6;k++)r.Add(x+.84+k*.065,.55,z-.35,.025,.33,.37,.38,roughness:.3);
    r.Add(x+1,.67,z+.4,.28,.25,.035,.06,red:.45,green:.8,blue:.8,emission:running?.5:0);
    for(int k=0;k<3;k++)r.Add(x+.91+k*.075,.49,z+.22,.035,.04,.035,.8);
    r.Add(x,.07,z+.75,w*.8,.045,.045,.36,roughness:.2);
    r.Add(x,.32,z-.66,1.75,.04,.04,.46,red:1,green:.77,blue:.38);
    for(int k=0;k<4;k++)r.Cylinder(x-.68+k*.45,.09,z-.4,.055,.1,.65,roughness:.15);
    if(a.Kind=="drawing"||a.Kind=="workshop")Spool(r,x-1,z,.45,t);
    // Rollers and representative goods only move when a real order is running.
    if(a.Kind=="mill"||a.Kind=="press"||a.Kind=="caster"){
     r.Add(x, .5,z-1.03,2.15,.13,.42,.2);
     for(int k=0;k<8;k++)r.Cylinder(x-.9+k*.25,.6,z-1.03,.12,.4,.58,tilt:Math.PI/2,roughness:.18);
     if(running||a.Pending!="")for(int k=0;k<3;k++)r.Add(x-.9+(t*.4+k*.65)%1.8,.7,z-1.03,.26,.08,.28,.55,roughness:.25);
    }
   }
   if(a.Kind=="warehouse"){
    for(int level=0;level<3;level++){r.Add(x,.3+level*.63,z-.65,w*.87,.06,.5,.45);}
    for(double k=-w*.42;k<w*.45;k+=.7)r.Add(x+k,1.2,z-.93,.04,2.4,.03,.5);
   }
   if(a.Kind=="housing"||a.Kind=="shelter"||a.Kind=="services"||a.Kind=="lab"||a.Kind=="school"||a.Kind=="college"||a.Kind=="university"||a.Kind=="compute"){
    double h=a.Kind=="shelter"?.8:1.5;
    for(int k=0;k<4;k++){
     double px=x-w*.32+k*w*.2;
     r.Add(px,h*.65,z-1.03,.2,.29,.015,.42,red:1,green:.75,blue:.43,roughness:.13,emission:s.Workers.Any(person=>!person.Retired)?.32:0);
     r.Add(px,h*.65,z-1.05,.018,.32,.025,.15);
    }
    r.Add(x-.4,h+.25,z+.4,.5,.22,.45,.32);for(int k=0;k<5;k++)r.Add(x-.57+k*.075,h+.37,z+.4,.03,.02,.39,.14);
   }
   if(a.Kind=="smelter"||a.Kind=="steelworks"||EnergyCatalog.ByKind.ContainsKey(a.Kind)){
    for(int k=0;k<3;k++)r.Cylinder(x,.3+k*.54,z,1.57,.07,.18,roughness:.2);
    r.Cylinder(x-1,.35,z+.3,.45,.7,.3,red:.62,green:.73,blue:.78);
    for(int k=0;k<7;k++){r.Add(x+.94,.2+k*.35,z+.48,.14,.04,.035,.6,roughness:.25);}
    r.Add(x+.99,1.35,z+.48,.035,2.8,.04,.55);
   }
   if(a.Robotic&&!a.RobotParked){
    r.Cylinder(x+.7,.18,z-.8,.42,.25,.18);r.Cylinder(x+.7,1.4,z-.8,.25,.16,.44,tilt:Math.PI/2,roughness:.2);
    r.Add(x+.4+Math.Sin(t)*.15,1.43,z-.8,.12,.12,.12,.22,red:.42,green:.7,blue:.7);
   }
  }
  static void Spool(WorldRenderer r,double x,double z,double d,double t){
   r.Cylinder(x,.15+d/2,z,d,.55,.4,yaw:t,tilt:Math.PI/2,roughness:.22);
   for(int side=-1;side<=1;side+=2)r.Cylinder(x+side*.28,.15+d/2,z,d*1.25,.06,.28,tilt:Math.PI/2,red:.75,green:.82,blue:.88);
   for(int k=0;k<4;k++)r.Add(x-.32,.15+d/2+Math.Sin(t+k*Math.PI/2)*d*.38,z+Math.Cos(t+k*Math.PI/2)*d*.38,.06,.035,.035,.8);
  }
 }
}
