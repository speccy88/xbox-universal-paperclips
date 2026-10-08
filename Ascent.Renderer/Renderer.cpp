#include <windows.h>
#include <d3d11_1.h>
#include <dxgi1_3.h>
#include <windows.ui.xaml.media.dxinterop.h>
#include <DirectXMath.h>
#include <wrl/client.h>
#include <vector>
#include <algorithm>
#include "VertexShader.h"
#include "PixelShader.h"
#include "ShadowShader.h"
#include "ResolveVertex.h"
#include "ResolvePixel.h"
using Microsoft::WRL::ComPtr;
using namespace DirectX;
namespace {
void Check(HRESULT hr) { if (FAILED(hr)) throw hr; }
struct Vertex { XMFLOAT3 p,n; };
// Keep this ABI in sync with WorldRenderer.Box (64 bytes).
struct Instance { float x,y,z,sx,sy,sz,gray,yaw,r,g,b,roughness,emission,tilt; int mesh; float padding; };
struct Camera { XMFLOAT4X4 vp,light; XMFLOAT4 eye,settings; };
static_assert(sizeof(Instance)==64,"Managed instance ABI");
class Renderer {
public:
 ComPtr<ID3D11Device> device; ComPtr<ID3D11DeviceContext> context;
 ComPtr<IDXGISwapChain1> swap; ComPtr<ISwapChainPanelNative> panel;
 ComPtr<ID3D11RenderTargetView> target,hdrTarget; ComPtr<ID3D11ShaderResourceView> hdrView,shadowView;
 ComPtr<ID3D11DepthStencilView> depth,shadowDepth;
 ComPtr<ID3D11VertexShader> vs,shadowVS,resolveVS; ComPtr<ID3D11PixelShader> ps,resolvePS;
 ComPtr<ID3D11InputLayout> layout; ComPtr<ID3D11Buffer> vertices,instances,camera;
 ComPtr<ID3D11RasterizerState> raster,shadowRaster; ComPtr<ID3D11SamplerState> shadowSampler,linearSampler;
 D3D_FEATURE_LEVEL level; UINT width=0,height=0,shadowSize=0,cylinderCount=0;
 static const UINT Limit=8192; std::vector<Instance> sorted;
 Renderer(IUnknown* view) {
  Check(view->QueryInterface(IID_PPV_ARGS(&panel)));
  D3D_FEATURE_LEVEL levels[]={D3D_FEATURE_LEVEL_11_1,D3D_FEATURE_LEVEL_11_0,D3D_FEATURE_LEVEL_10_1,D3D_FEATURE_LEVEL_10_0};
  Check(D3D11CreateDevice(nullptr,D3D_DRIVER_TYPE_HARDWARE,nullptr,D3D11_CREATE_DEVICE_BGRA_SUPPORT,levels,4,D3D11_SDK_VERSION,&device,&level,&context));
  ComPtr<IDXGIDevice> dx; Check(device.As(&dx)); ComPtr<IDXGIAdapter> adapter; Check(dx->GetAdapter(&adapter));
  ComPtr<IDXGIFactory2> factory; Check(adapter->GetParent(IID_PPV_ARGS(&factory)));
  DXGI_SWAP_CHAIN_DESC1 desc={}; desc.Width=16;desc.Height=16;desc.Format=DXGI_FORMAT_B8G8R8A8_UNORM;desc.SampleDesc.Count=1;desc.BufferUsage=DXGI_USAGE_RENDER_TARGET_OUTPUT;desc.BufferCount=2;desc.SwapEffect=DXGI_SWAP_EFFECT_FLIP_SEQUENTIAL;desc.AlphaMode=DXGI_ALPHA_MODE_IGNORE;
  Check(factory->CreateSwapChainForComposition(device.Get(),&desc,nullptr,&swap)); Check(panel->SetSwapChain(swap.Get()));
  Check(device->CreateVertexShader(WorldVS,sizeof(WorldVS),nullptr,&vs)); Check(device->CreatePixelShader(WorldPS,sizeof(WorldPS),nullptr,&ps));
  Check(device->CreateVertexShader(ShadowVS,sizeof(ShadowVS),nullptr,&shadowVS));
  Check(device->CreateVertexShader(ResolveVS,sizeof(ResolveVS),nullptr,&resolveVS)); Check(device->CreatePixelShader(ResolvePS,sizeof(ResolvePS),nullptr,&resolvePS));
  D3D11_INPUT_ELEMENT_DESC elems[]={
   {"POSITION",0,DXGI_FORMAT_R32G32B32_FLOAT,0,0,D3D11_INPUT_PER_VERTEX_DATA,0},{"NORMAL",0,DXGI_FORMAT_R32G32B32_FLOAT,0,12,D3D11_INPUT_PER_VERTEX_DATA,0},
   {"INSTANCEPOS",0,DXGI_FORMAT_R32G32B32_FLOAT,1,0,D3D11_INPUT_PER_INSTANCE_DATA,1},{"INSTANCESIZE",0,DXGI_FORMAT_R32G32B32_FLOAT,1,12,D3D11_INPUT_PER_INSTANCE_DATA,1},
   {"GRAY",0,DXGI_FORMAT_R32_FLOAT,1,24,D3D11_INPUT_PER_INSTANCE_DATA,1},{"YAW",0,DXGI_FORMAT_R32_FLOAT,1,28,D3D11_INPUT_PER_INSTANCE_DATA,1},
   {"MATERIAL",0,DXGI_FORMAT_R32G32B32A32_FLOAT,1,32,D3D11_INPUT_PER_INSTANCE_DATA,1},{"DETAIL",0,DXGI_FORMAT_R32G32_FLOAT,1,48,D3D11_INPUT_PER_INSTANCE_DATA,1}};
  Check(device->CreateInputLayout(elems,8,WorldVS,sizeof(WorldVS),&layout));
  std::vector<Vertex> v;
  auto face=[&](XMFLOAT3 a,XMFLOAT3 b,XMFLOAT3 c,XMFLOAT3 d,XMFLOAT3 n) { for(auto p:{a,b,c,a,c,d}) v.push_back({p,n}); };
  face({-.5f,-.5f,-.5f},{.5f,-.5f,-.5f},{.5f,.5f,-.5f},{-.5f,.5f,-.5f},{0,0,-1});
  face({.5f,-.5f,.5f},{-.5f,-.5f,.5f},{-.5f,.5f,.5f},{.5f,.5f,.5f},{0,0,1});
  face({-.5f,-.5f,.5f},{-.5f,-.5f,-.5f},{-.5f,.5f,-.5f},{-.5f,.5f,.5f},{-1,0,0});
  face({.5f,-.5f,-.5f},{.5f,-.5f,.5f},{.5f,.5f,.5f},{.5f,.5f,-.5f},{1,0,0});
  face({-.5f,.5f,-.5f},{.5f,.5f,-.5f},{.5f,.5f,.5f},{-.5f,.5f,.5f},{0,1,0});
  face({-.5f,-.5f,.5f},{.5f,-.5f,.5f},{.5f,-.5f,-.5f},{-.5f,-.5f,-.5f},{0,-1,0});
  for(int k=0;k<24;k++) {
   float a=k*XM_2PI/24,b=(k+1)*XM_2PI/24;
   XMFLOAT3 na(cosf(a),0,sinf(a)),nb(cosf(b),0,sinf(b));
   XMFLOAT3 al(na.x*.5f,-.5f,na.z*.5f),ah(na.x*.5f,.5f,na.z*.5f),bl(nb.x*.5f,-.5f,nb.z*.5f),bh(nb.x*.5f,.5f,nb.z*.5f);
   for(auto vert:{Vertex{al,na},Vertex{bl,nb},Vertex{bh,nb},Vertex{al,na},Vertex{bh,nb},Vertex{ah,na},Vertex{ah,{0,1,0}},Vertex{bh,{0,1,0}},Vertex{{0,.5f,0},{0,1,0}},Vertex{bl,{0,-1,0}},Vertex{al,{0,-1,0}},Vertex{{0,-.5f,0},{0,-1,0}}})v.push_back(vert);
  }
  cylinderCount=UINT(v.size())-36;sorted.reserve(Limit);
  D3D11_BUFFER_DESC bd={};bd.ByteWidth=UINT(v.size()*sizeof(Vertex));bd.Usage=D3D11_USAGE_IMMUTABLE;bd.BindFlags=D3D11_BIND_VERTEX_BUFFER;
  D3D11_SUBRESOURCE_DATA data={v.data(),0,0};Check(device->CreateBuffer(&bd,&data,&vertices));
  bd.ByteWidth=Limit*sizeof(Instance);bd.Usage=D3D11_USAGE_DYNAMIC;bd.CPUAccessFlags=D3D11_CPU_ACCESS_WRITE;Check(device->CreateBuffer(&bd,nullptr,&instances));
  bd.ByteWidth=sizeof(Camera);bd.Usage=D3D11_USAGE_DEFAULT;bd.BindFlags=D3D11_BIND_CONSTANT_BUFFER;bd.CPUAccessFlags=0;Check(device->CreateBuffer(&bd,nullptr,&camera));
  D3D11_RASTERIZER_DESC rd={};rd.FillMode=D3D11_FILL_SOLID;rd.CullMode=D3D11_CULL_NONE;rd.DepthClipEnable=TRUE;Check(device->CreateRasterizerState(&rd,&raster));
  rd.DepthBias=80;rd.SlopeScaledDepthBias=1.5f;Check(device->CreateRasterizerState(&rd,&shadowRaster));
  D3D11_SAMPLER_DESC sd={};sd.Filter=D3D11_FILTER_COMPARISON_MIN_MAG_LINEAR_MIP_POINT;sd.AddressU=sd.AddressV=sd.AddressW=D3D11_TEXTURE_ADDRESS_BORDER;sd.BorderColor[0]=sd.BorderColor[1]=sd.BorderColor[2]=sd.BorderColor[3]=1;sd.ComparisonFunc=D3D11_COMPARISON_LESS_EQUAL;sd.MaxLOD=D3D11_FLOAT32_MAX;Check(device->CreateSamplerState(&sd,&shadowSampler));
  sd.Filter=D3D11_FILTER_MIN_MAG_MIP_LINEAR;sd.AddressU=sd.AddressV=sd.AddressW=D3D11_TEXTURE_ADDRESS_CLAMP;Check(device->CreateSamplerState(&sd,&linearSampler));
 }
 ~Renderer(){ if(panel)panel->SetSwapChain(nullptr); }
 void Shadows(UINT size) {
  if(size==shadowSize)return;shadowDepth.Reset();shadowView.Reset();
  D3D11_TEXTURE2D_DESC dd={};dd.Width=dd.Height=size;dd.MipLevels=dd.ArraySize=1;dd.Format=DXGI_FORMAT_R32_TYPELESS;dd.SampleDesc.Count=1;dd.BindFlags=D3D11_BIND_DEPTH_STENCIL|D3D11_BIND_SHADER_RESOURCE;
  ComPtr<ID3D11Texture2D> dt;Check(device->CreateTexture2D(&dd,nullptr,&dt));
  D3D11_DEPTH_STENCIL_VIEW_DESC ds={};ds.Format=DXGI_FORMAT_D32_FLOAT;ds.ViewDimension=D3D11_DSV_DIMENSION_TEXTURE2D;Check(device->CreateDepthStencilView(dt.Get(),&ds,&shadowDepth));
  D3D11_SHADER_RESOURCE_VIEW_DESC sr={};sr.Format=DXGI_FORMAT_R32_FLOAT;sr.ViewDimension=D3D11_SRV_DIMENSION_TEXTURE2D;sr.Texture2D.MipLevels=1;Check(device->CreateShaderResourceView(dt.Get(),&sr,&shadowView));shadowSize=size;
 }
 void Resize(UINT w,UINT h) {
  if(w==width&&h==height)return;
  context->OMSetRenderTargets(0,nullptr,nullptr);target.Reset();depth.Reset();hdrTarget.Reset();hdrView.Reset();
  Check(swap->ResizeBuffers(2,w,h,DXGI_FORMAT_B8G8R8A8_UNORM,0));ComPtr<ID3D11Texture2D> back;Check(swap->GetBuffer(0,IID_PPV_ARGS(&back)));Check(device->CreateRenderTargetView(back.Get(),nullptr,&target));
  D3D11_TEXTURE2D_DESC dd={};dd.Width=w;dd.Height=h;dd.MipLevels=1;dd.ArraySize=1;dd.Format=DXGI_FORMAT_D24_UNORM_S8_UINT;dd.SampleDesc.Count=1;dd.BindFlags=D3D11_BIND_DEPTH_STENCIL;
  ComPtr<ID3D11Texture2D> dt;Check(device->CreateTexture2D(&dd,nullptr,&dt));Check(device->CreateDepthStencilView(dt.Get(),nullptr,&depth));
  dd.Format=DXGI_FORMAT_R16G16B16A16_FLOAT;dd.BindFlags=D3D11_BIND_RENDER_TARGET|D3D11_BIND_SHADER_RESOURCE;
  ComPtr<ID3D11Texture2D> hdr;Check(device->CreateTexture2D(&dd,nullptr,&hdr));Check(device->CreateRenderTargetView(hdr.Get(),nullptr,&hdrTarget));Check(device->CreateShaderResourceView(hdr.Get(),nullptr,&hdrView));width=w;height=h;
 }
 void Geometry(UINT cubes,UINT cylinders) { if(cubes)context->DrawInstanced(36,cubes,0,0);if(cylinders)context->DrawInstanced(cylinderCount,cylinders,36,cubes); }
 void Draw(Instance* items,UINT count,UINT w,UINT h,float x,float z,float zoom,float logicalWidth,float logicalHeight,bool low) {
  Resize(std::clamp(w,16u,3840u),std::clamp(h,16u,2160u));Shadows(low?1024:2048);count=std::min(count,Limit);
  // Preserve the Xbox inverse composition scale: physical render pixels != XAML logical pixels.
  ComPtr<IDXGISwapChain2> composition;Check(swap.As(&composition));
  DXGI_MATRIX_3X2_F transform={logicalWidth/width,0,0,logicalHeight/height,0,0};Check(composition->SetMatrixTransform(&transform));
  XMVECTOR at=XMVectorSet(x,1.65f,z,0),eye=XMVectorAdd(at,XMVectorSet(27,23,27,0));
  XMMATRIX view=XMMatrixLookAtLH(eye,at,XMVectorSet(0,1,0,0));
  Camera cb;XMStoreFloat4x4(&cb.vp,view*XMMatrixOrthographicLH(zoom*float(width)/height,zoom,.1f,240));
  float extent=std::max(20.f,zoom*1.55f);XMMATRIX lightView=XMMatrixLookAtLH(XMVectorAdd(at,XMVectorSet(-28,42,-20,0)),at,XMVectorSet(0,1,0,0));
  XMStoreFloat4x4(&cb.light,lightView*XMMatrixOrthographicLH(extent*float(width)/height,extent,1,190));XMStoreFloat4(&cb.eye,eye);cb.settings={1.f/width,1.f/height,1.f/shadowSize,low?0.f:1.f};context->UpdateSubresource(camera.Get(),0,nullptr,&cb,0,0);
  // Only visual culling. Never modify authoritative simulation or shipment state.
  sorted.clear();auto visible=[&](const Instance& i){return std::abs(i.x-x)<zoom*1.7f+i.sx&&std::abs(i.z-z)<zoom*1.7f+i.sz;};
  for(UINT k=0;k<count;k++)if(items[k].mesh==0&&visible(items[k]))sorted.push_back(items[k]);UINT cubes=UINT(sorted.size());
  for(UINT k=0;k<count;k++)if(items[k].mesh!=0&&visible(items[k]))sorted.push_back(items[k]);UINT cylinders=UINT(sorted.size())-cubes;
  D3D11_MAPPED_SUBRESOURCE mapped;Check(context->Map(instances.Get(),0,D3D11_MAP_WRITE_DISCARD,0,&mapped));if(!sorted.empty())memcpy(mapped.pData,sorted.data(),sorted.size()*sizeof(Instance));context->Unmap(instances.Get(),0);
  ID3D11Buffer* buffs[]={vertices.Get(),instances.Get()};UINT strides[]={sizeof(Vertex),sizeof(Instance)},offsets[]={0,0};context->IASetVertexBuffers(0,2,buffs,strides,offsets);context->IASetInputLayout(layout.Get());context->IASetPrimitiveTopology(D3D11_PRIMITIVE_TOPOLOGY_TRIANGLELIST);
  ID3D11Buffer* constants=camera.Get();context->VSSetConstantBuffers(0,1,&constants);context->PSSetConstantBuffers(0,1,&constants);
  ID3D11ShaderResourceView* empty=nullptr;context->PSSetShaderResources(0,1,&empty);
  context->OMSetRenderTargets(0,nullptr,shadowDepth.Get());context->ClearDepthStencilView(shadowDepth.Get(),D3D11_CLEAR_DEPTH,1,0);
  D3D11_VIEWPORT shadowPort={0,0,float(shadowSize),float(shadowSize),0,1};context->RSSetViewports(1,&shadowPort);context->RSSetState(shadowRaster.Get());context->VSSetShader(shadowVS.Get(),nullptr,0);context->PSSetShader(nullptr,nullptr,0);Geometry(cubes,cylinders);
  float clear[]={.018f,.026f,.035f,1};context->ClearRenderTargetView(hdrTarget.Get(),clear);context->ClearDepthStencilView(depth.Get(),D3D11_CLEAR_DEPTH|D3D11_CLEAR_STENCIL,1,0);
  ID3D11RenderTargetView* rt=hdrTarget.Get();context->OMSetRenderTargets(1,&rt,depth.Get());D3D11_VIEWPORT viewport={0,0,float(width),float(height),0,1};context->RSSetViewports(1,&viewport);context->RSSetState(raster.Get());
  context->VSSetShader(vs.Get(),nullptr,0);context->PSSetShader(ps.Get(),nullptr,0);ID3D11ShaderResourceView* sr=shadowView.Get();context->PSSetShaderResources(0,1,&sr);ID3D11SamplerState* ss=shadowSampler.Get();context->PSSetSamplers(0,1,&ss);Geometry(cubes,cylinders);
  // HDR lighting is resolved to SDR for the existing XAML compositor; this is not HDR10 output.
  context->PSSetShaderResources(0,1,&empty);rt=target.Get();context->OMSetRenderTargets(1,&rt,nullptr);context->IASetInputLayout(nullptr);context->VSSetShader(resolveVS.Get(),nullptr,0);context->PSSetShader(resolvePS.Get(),nullptr,0);sr=hdrView.Get();context->PSSetShaderResources(0,1,&sr);ss=linearSampler.Get();context->PSSetSamplers(1,1,&ss);context->Draw(3,0);context->PSSetShaderResources(0,1,&empty);Check(swap->Present(1,0));
 }
};
}
#define API extern "C" __declspec(dllexport)
API HRESULT __cdecl CreateRenderer(IUnknown* panel,void** result){try{*result=nullptr;*result=new Renderer(panel);return S_OK;}catch(HRESULT hr){return hr;}catch(...){return E_FAIL;}}
API HRESULT __cdecl RenderWorld(void* r,Instance* data,int count,int w,int h,float x,float z,float zoom,float logicalWidth,float logicalHeight,int low){try{static_cast<Renderer*>(r)->Draw(data,std::max(0,count),w,h,x,z,zoom,logicalWidth,logicalHeight,low!=0);return S_OK;}catch(HRESULT hr){return hr;}catch(...){return E_FAIL;}}
API int __cdecl RendererFeatureLevel(void* r){return int(static_cast<Renderer*>(r)->level);}
API void __cdecl TrimRenderer(void* r){ComPtr<IDXGIDevice3> dx; if(SUCCEEDED(static_cast<Renderer*>(r)->device.As(&dx)))dx->Trim();}
API void __cdecl DestroyRenderer(void* r){delete static_cast<Renderer*>(r);}
