using System;
using UniversalPaperclipsXbox.Ascent;
namespace UniversalPaperclipsXbox.Rendering
{
 // Original modular equipment, drawn through the same instanced D3D11 path.
 public static class SceneMachines
 {
  public static bool Draw(WorldRenderer r,Asset a,double x,double z,double w,bool motion)
  {
   double t=motion?a.RunSeconds:0,progress=a.Pending!=""&&Content.Recipe.ContainsKey(a.Pending)?a.Progress/Content.Recipe[a.Pending].Seconds:0;
   if(a.Kind=="drawing"){
    r.Add(x,.15,z,2.5,.3,1.2,.2);for(int k=0;k<2;k++){double px=x-.8+k*1.6;r.Cylinder(px,.73,z,.8,.65,.48,yaw:t,tilt:Math.PI/2,roughness:.2);for(int side=-1;side<=1;side+=2)r.Cylinder(px+side*.35,.73,z,.96,.07,.3,tilt:Math.PI/2);r.Add(px,.75+Math.Sin(t)*.37,z+Math.Cos(t)*.37,.76,.035,.035,.78);}
    r.Add(x,.77,z,.5,.55,.48,.34);r.Add(x,.76,z-.06,1.4,.022,.022,.88,roughness:.1);return true;
   }
   if(a.Kind=="lathe"){
    r.Add(x,.37,z,2.4,.65,1,.22);r.Add(x-.85,.99,z,.55,.85,.85,.48);r.Cylinder(x-.53,1,z,.65,.18,.35,tilt:Math.PI/2,roughness:.15);
    r.Cylinder(x+.1,1,z,.17,1.2,.75,tilt:Math.PI/2,roughness:.14);r.Add(x+.85,.87,z,.28,.5,.5,.4);
    r.Add(x-.25+progress*.7,.98,z-.38,.2,.2,.26,.55);r.Add(x+.2,.16,z-.65,1.2,.23,.36,.15);
    for(int k=0;k<3;k++)r.Add(x-.55,1+Math.Sin(t*3+k*2.09)*.24,z+Math.Cos(t*3+k*2.09)*.24,.2,.07,.08,.75);return true;
   }
   if(a.Kind=="mill"){
    r.Add(x,.2,z,w*.85,.4,1.5,.22);for(int station=0;station<3;station++){double px=x-1.6+station*1.6;for(int side=-1;side<=1;side+=2)r.Add(px+side*.55,1,z,.15,1.65,1,.42);for(int roller=0;roller<2;roller++)r.Cylinder(px,.75+roller*.4,z,.42,1,.64,yaw:t,tilt:Math.PI/2,roughness:.16);r.Add(px,1.86,z,1.25,.16,1,.32);}
    if(a.Pending!="")r.Add(x-1+progress*2,.95,z-.15,2.2,.055,.38,.7,roughness:.2);return true;
   }
   if(a.Kind=="crusher"){
    r.Add(x,.3,z,2.4,.6,1.5,.28);r.Add(x,1.1,z,1.5,1.5,1.1,.4);r.Add(x,1.9,z,2.2,.2,1.6,.56);
    r.Add(x,1.96,z,1.8,.025,1.2,.08);for(int k=0;k<6;k++)r.Add(x-.65+k*.25,2.02,z,.2,.12,.7,.22,yaw:t*.2+k);
    r.Add(x+1.7,.48,z,1.5,.12,.6,.25);if(a.Pending!="")for(int k=0;k<3;k++)r.Add(x+1.2+(progress+k*.3)%1,.61,z,.21,.18,.2,.47);return true;
   }
   if(a.Kind=="caster"){
    r.Cylinder(x-1.5,1.1,z,1.4,1.7,.3);r.Add(x-1.5,1.98,z,.8,.03,.7,.6,red:1,green:.38,blue:.13,emission:a.Pending!=""?.6:0);
    r.Add(x+.8,.5,z,2.9,.2,.9,.25);for(int k=0;k<8;k++)r.Cylinder(x-.3+k*.3,.65,z,.16,.85,.65,tilt:Math.PI/2);
    if(a.Pending!="")r.Add(x+.7,.8,z,1.9,.18,.38,.62,red:1,green:.62,blue:.33,emission:.15);return true;
   }
   if(a.Kind=="controls"){
    for(int k=0;k<3;k++){r.Add(x-.8+k*.75,.9,z,.6,1.8,.55,.54);r.Add(x-.8+k*.75,.95,z-.29,.47,1.45,.03,.15);for(int j=0;j<5;j++){r.Add(x-.8+k*.75,.45+j*.24,z-.32,.36,.06,.04,.68);r.Add(x-.9+k*.75,.9,z-.34,.025,1.3,.025,.45,red:.6,green:.82,blue:.86);}}
    r.Add(x,.5,z-.9,1.5,.08,.4,.62);return true;
   }
   if(a.Kind=="fabrication"||a.Kind=="assembly"||a.Kind=="robotics"){
    r.Add(x,.2,z,3.7,.4,1.7,.26);r.Add(x,.65,z-.5,2.7,.18,.2,.58);r.Add(x,.65,z+.5,2.7,.18,.2,.58);
    for(int k=0;k<3;k++)r.Add(x-1.1+k*1.1,.7,z,.18,.18,1.1,.55);
    for(int side=-1;side<=1;side+=2){r.Add(x+side*2,1.5,z,.16,3,.16,.39);r.Add(x+side*1.6,2.7,z,.8,.12,.12,.53);}
    r.Add(x,2.9,z,4.3,.18,.2,.48);r.Add(x+(progress-.5)*2,2.35,z,.055,.9,.055,.64);r.Add(x+(progress-.5)*2,1.86,z,.22,.18,.22,.32);
    if(a.Kind=="robotics"){r.Cylinder(x-1,.7,z-.8,.45,1.2,.4);r.Add(x-.6,1.33,z-.8,.8,.13,.16,.64,yaw:Math.Sin(t)*.35);}
    if(a.Status=="running")r.Add(x+.4,.9,z-.5,.09,.09,.08,.9,red:.63,green:.84,blue:1,emission:motion?.5+.3*Math.Sin(t*2):.5);return true;
   }
   return false;
  }
 }
}
