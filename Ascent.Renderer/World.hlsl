cbuffer Camera : register(b0) {
 row_major float4x4 VP;
 row_major float4x4 LightVP;
 float4 Eye;
 float4 Settings; // inverse render size, inverse shadow size, high quality
};
Texture2D ShadowMap : register(t0);
SamplerComparisonState ShadowSampler : register(s0);
struct Input {
 float3 position:POSITION; float3 normal:NORMAL; float3 center:INSTANCEPOS; float3 size:INSTANCESIZE;
 float gray:GRAY; float yaw:YAW; float4 material:MATERIAL; float2 detail:DETAIL;
};
struct Output {
 float4 position:SV_POSITION; float3 world:TEXCOORD0; float3 normal:TEXCOORD1;
 float4 light:TEXCOORD2; float4 material:COLOR0; float emission:TEXCOORD3;
};
float3 Rotate(float3 p,float yaw,float tilt) {
 float c=cos(tilt),s=sin(tilt);p=float3(p.x*c-p.y*s,p.x*s+p.y*c,p.z);
 c=cos(yaw);s=sin(yaw);return float3(p.x*c-p.z*s,p.y,p.x*s+p.z*c);
}
float3 Position(Input v) { return Rotate(v.position*v.size,v.yaw,v.detail.y)+v.center; }
Output VS(Input v) {
 Output o;o.world=Position(v);o.position=mul(float4(o.world,1),VP);
 o.normal=Rotate(v.normal/max(v.size,.001),v.yaw,v.detail.y);
 o.light=mul(float4(o.world,1),LightVP);o.material=float4(v.material.rgb*v.gray,v.material.a);o.emission=v.detail.x;return o;
}
float4 ShadowVS(Input v):SV_POSITION { return mul(float4(Position(v),1),LightVP); }
float Shadow(float4 light) {
 float3 p=light.xyz/light.w;float2 uv=p.xy*float2(.5,-.5)+.5;
 if(any(uv<0)||any(uv>1)||p.z<0||p.z>1)return 1;
 float total=0;
 [unroll]for(int y=-1;y<=1;y++)[unroll]for(int x=-1;x<=1;x++)total+=ShadowMap.SampleCmpLevelZero(ShadowSampler,uv+float2(x,y)*Settings.z,p.z-.00018);
 return total/9;
}
float4 PS(Output i):SV_TARGET {
 float3 n=normalize(i.normal),l=normalize(float3(-28,42,-20)),v=normalize(Eye.xyz-i.world);
 float rough=saturate(i.material.a),shadow=Shadow(i.light),ndl=saturate(dot(n,l));
 float grain=frac(sin(dot(floor(i.world*65),float3(12.9898,78.233,37.719)))*43758.5453);
 // Palette values are perceptual albedos; convert to linear before HDR lighting.
 float3 base=pow(saturate(i.material.rgb),2.2)*(.58+.04*grain*rough);
 float3 ambient=lerp(float3(.06,.065,.07),float3(.23,.29,.35),n.y*.5+.5);
 float gloss=pow(saturate(dot(n,normalize(l+v))),lerp(100,8,rough))*(.005+.55*(1-rough)*(1-rough));
 float3 lit=base*(ambient+float3(2.5,2.32,1.99)*ndl*shadow)+gloss*shadow*float3(1.25,1.31,1.36);
 lit+=base*i.emission*3;
 // Cool reflected light keeps machinery legible inside the cast shadows.
 lit+=base*saturate(dot(n,normalize(float3(1,.25,1))))*.12;
 float haze=saturate((length(Eye.xz-i.world.xz)-32)/150)*.35;
 return float4(lerp(lit,float3(.07,.085,.105),haze),1);
}
