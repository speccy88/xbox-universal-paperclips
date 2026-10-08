cbuffer Camera : register(b0) { row_major float4x4 VP; };
struct Input { float3 position : POSITION; float3 normal : NORMAL; float3 center : INSTANCEPOS; float3 size : INSTANCESIZE; float gray : GRAY; float yaw : YAW; };
struct Output { float4 position : SV_POSITION; float3 color : COLOR; };
Output VS(Input v) {
 float c = cos(v.yaw), s = sin(v.yaw);
 float3 p = v.position * v.size;
 p = float3(p.x*c-p.z*s,p.y,p.x*s+p.z*c) + v.center;
 float3 n = float3(v.normal.x*c-v.normal.z*s,v.normal.y,v.normal.x*s+v.normal.z*c);
 float light = .43 + .57*saturate(dot(n,normalize(float3(-.6,1,-.4))));
 Output o; o.position = mul(float4(p,1),VP); o.color = v.gray*light; return o;
}
float4 PS(Output p) : SV_TARGET {
 static const float bayer[16]={0,8,2,10,12,4,14,6,3,11,1,9,15,7,13,5};
 uint2 pixel=(uint2)p.position.xy/2;float threshold=(bayer[(pixel.y%4)*4+pixel.x%4]+.5)/16;
 float gray=floor(saturate(p.color.r)*3+threshold)/3;
 return float4(gray,gray,gray,1);
}
