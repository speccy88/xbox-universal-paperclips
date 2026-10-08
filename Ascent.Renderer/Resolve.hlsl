cbuffer Camera : register(b0) { row_major float4x4 VP; row_major float4x4 LightVP; float4 Eye; float4 Settings; };
Texture2D Scene : register(t0);
SamplerState Linear : register(s1);
struct Screen { float4 position:SV_POSITION; float2 uv:TEXCOORD0; };
Screen ResolveVS(uint id:SV_VertexID) { Screen o;o.uv=float2((id<<1)&2,id&2);o.position=float4(o.uv*float2(2,-2)+float2(-1,1),0,1);return o; }
float3 Film(float3 c) { c=max(0,c*1.15);return saturate((c*(2.51*c+.03))/(c*(2.43*c+.59)+.14)); }
float Luma(float3 c) { return dot(c,float3(.299,.587,.114)); }
float4 ResolvePS(Screen s):SV_TARGET {
 float2 p=Settings.xy;float3 c=Scene.Sample(Linear,s.uv).rgb;
 float3 n=Scene.Sample(Linear,s.uv+float2(0,-p.y)).rgb, south=Scene.Sample(Linear,s.uv+float2(0,p.y)).rgb;
 float3 w=Scene.Sample(Linear,s.uv+float2(-p.x,0)).rgb,e=Scene.Sample(Linear,s.uv+float2(p.x,0)).rgb;
 // Bounded edge smoothing at native output resolution; text stays in the crisp XAML overlay.
 float ln=Luma(Film(n)),ls=Luma(Film(south)),lw=Luma(Film(w)),le=Luma(Film(e));
 float range=max(max(ln,ls),max(lw,le))-min(min(ln,ls),min(lw,le));
 if(range>.13) { float2 axis=abs(ln-ls)>abs(lw-le)?float2(p.x,0):float2(0,p.y);c=lerp(c,(Scene.Sample(Linear,s.uv+axis*.5).rgb+Scene.Sample(Linear,s.uv-axis*.5).rgb)*.5,.5); }
 if(Settings.w>0) {
  float3 glow=0;
  [unroll]for(int k=0;k<4;k++){float2 d=float2((k&1)?1:-1,(k&2)?1:-1);glow+=max(0,Scene.Sample(Linear,s.uv+d*p*3).rgb-1.5);}
  c+=glow*.035;
 }
 float3 color=pow(Film(c),1/2.2);
 float edge=dot(s.uv-.5,s.uv-.5);color*=1-.13*edge;
 float dither=frac(dot(s.position.xy,float2(.75487766,.56984029)))-.5;
 return float4(saturate(color+dither/255),1);
}
