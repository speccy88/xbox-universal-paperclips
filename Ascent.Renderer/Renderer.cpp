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
using Microsoft::WRL::ComPtr;
using namespace DirectX;
namespace {
void Check(HRESULT hr) { if (FAILED(hr)) throw hr; }
struct Vertex { XMFLOAT3 p,n; };
struct Instance { float x,y,z,sx,sy,sz,gray,yaw; };
class Renderer {
public:
 ComPtr<ID3D11Device> device; ComPtr<ID3D11DeviceContext> context;
 ComPtr<IDXGISwapChain1> swap; ComPtr<ISwapChainPanelNative> panel;
 ComPtr<ID3D11RenderTargetView> target; ComPtr<ID3D11DepthStencilView> depth;
 ComPtr<ID3D11VertexShader> vs; ComPtr<ID3D11PixelShader> ps;
 ComPtr<ID3D11InputLayout> layout; ComPtr<ID3D11Buffer> vertices,instances,camera;
 ComPtr<ID3D11RasterizerState> raster; D3D_FEATURE_LEVEL level;
 UINT width=0,height=0; static const UINT Limit=8192;
 Renderer(IUnknown* view) {
  Check(view->QueryInterface(IID_PPV_ARGS(&panel)));
  D3D_FEATURE_LEVEL levels[]={D3D_FEATURE_LEVEL_11_1,D3D_FEATURE_LEVEL_11_0,D3D_FEATURE_LEVEL_10_1,D3D_FEATURE_LEVEL_10_0};
  Check(D3D11CreateDevice(nullptr,D3D_DRIVER_TYPE_HARDWARE,nullptr,D3D11_CREATE_DEVICE_BGRA_SUPPORT,levels,4,D3D11_SDK_VERSION,&device,&level,&context));
  ComPtr<IDXGIDevice> dx; Check(device.As(&dx)); ComPtr<IDXGIAdapter> adapter; Check(dx->GetAdapter(&adapter));
  ComPtr<IDXGIFactory2> factory; Check(adapter->GetParent(IID_PPV_ARGS(&factory)));
  DXGI_SWAP_CHAIN_DESC1 desc={}; desc.Width=16;desc.Height=16;desc.Format=DXGI_FORMAT_B8G8R8A8_UNORM;desc.SampleDesc.Count=1;desc.BufferUsage=DXGI_USAGE_RENDER_TARGET_OUTPUT;desc.BufferCount=2;desc.SwapEffect=DXGI_SWAP_EFFECT_FLIP_SEQUENTIAL;desc.AlphaMode=DXGI_ALPHA_MODE_IGNORE;
  Check(factory->CreateSwapChainForComposition(device.Get(),&desc,nullptr,&swap)); Check(panel->SetSwapChain(swap.Get()));
  Check(device->CreateVertexShader(WorldVS,sizeof(WorldVS),nullptr,&vs)); Check(device->CreatePixelShader(WorldPS,sizeof(WorldPS),nullptr,&ps));
  D3D11_INPUT_ELEMENT_DESC elems[]={
   {"POSITION",0,DXGI_FORMAT_R32G32B32_FLOAT,0,0,D3D11_INPUT_PER_VERTEX_DATA,0},{"NORMAL",0,DXGI_FORMAT_R32G32B32_FLOAT,0,12,D3D11_INPUT_PER_VERTEX_DATA,0},
   {"INSTANCEPOS",0,DXGI_FORMAT_R32G32B32_FLOAT,1,0,D3D11_INPUT_PER_INSTANCE_DATA,1},{"INSTANCESIZE",0,DXGI_FORMAT_R32G32B32_FLOAT,1,12,D3D11_INPUT_PER_INSTANCE_DATA,1},
   {"GRAY",0,DXGI_FORMAT_R32_FLOAT,1,24,D3D11_INPUT_PER_INSTANCE_DATA,1},{"YAW",0,DXGI_FORMAT_R32_FLOAT,1,28,D3D11_INPUT_PER_INSTANCE_DATA,1}};
  Check(device->CreateInputLayout(elems,6,WorldVS,sizeof(WorldVS),&layout));
  std::vector<Vertex> v;
  auto face=[&](XMFLOAT3 a,XMFLOAT3 b,XMFLOAT3 c,XMFLOAT3 d,XMFLOAT3 n) { for(auto p:{a,b,c,a,c,d}) v.push_back({p,n}); };
  face({-.5f,-.5f,-.5f},{.5f,-.5f,-.5f},{.5f,.5f,-.5f},{-.5f,.5f,-.5f},{0,0,-1});
  face({.5f,-.5f,.5f},{-.5f,-.5f,.5f},{-.5f,.5f,.5f},{.5f,.5f,.5f},{0,0,1});
  face({-.5f,-.5f,.5f},{-.5f,-.5f,-.5f},{-.5f,.5f,-.5f},{-.5f,.5f,.5f},{-1,0,0});
  face({.5f,-.5f,-.5f},{.5f,-.5f,.5f},{.5f,.5f,.5f},{.5f,.5f,-.5f},{1,0,0});
  face({-.5f,.5f,-.5f},{.5f,.5f,-.5f},{.5f,.5f,.5f},{-.5f,.5f,.5f},{0,1,0});
  face({-.5f,-.5f,.5f},{.5f,-.5f,.5f},{.5f,-.5f,-.5f},{-.5f,-.5f,-.5f},{0,-1,0});
  D3D11_BUFFER_DESC bd={};bd.ByteWidth=UINT(v.size()*sizeof(Vertex));bd.Usage=D3D11_USAGE_IMMUTABLE;bd.BindFlags=D3D11_BIND_VERTEX_BUFFER;
  D3D11_SUBRESOURCE_DATA data={v.data(),0,0};Check(device->CreateBuffer(&bd,&data,&vertices));
  bd.ByteWidth=Limit*sizeof(Instance);bd.Usage=D3D11_USAGE_DYNAMIC;bd.CPUAccessFlags=D3D11_CPU_ACCESS_WRITE;Check(device->CreateBuffer(&bd,nullptr,&instances));
  bd.ByteWidth=64;bd.Usage=D3D11_USAGE_DEFAULT;bd.BindFlags=D3D11_BIND_CONSTANT_BUFFER;bd.CPUAccessFlags=0;Check(device->CreateBuffer(&bd,nullptr,&camera));
  D3D11_RASTERIZER_DESC rd={};rd.FillMode=D3D11_FILL_SOLID;rd.CullMode=D3D11_CULL_NONE;rd.DepthClipEnable=TRUE;Check(device->CreateRasterizerState(&rd,&raster));
 }
 ~Renderer(){ if(panel)panel->SetSwapChain(nullptr); }
 void Resize(UINT w,UINT h) {
  if(w==width&&h==height)return; width=w;height=h;
  context->OMSetRenderTargets(0,nullptr,nullptr);target.Reset();depth.Reset();
  Check(swap->ResizeBuffers(2,w,h,DXGI_FORMAT_B8G8R8A8_UNORM,0));ComPtr<ID3D11Texture2D> back;Check(swap->GetBuffer(0,IID_PPV_ARGS(&back)));Check(device->CreateRenderTargetView(back.Get(),nullptr,&target));
  D3D11_TEXTURE2D_DESC dd={};dd.Width=w;dd.Height=h;dd.MipLevels=1;dd.ArraySize=1;dd.Format=DXGI_FORMAT_D24_UNORM_S8_UINT;dd.SampleDesc.Count=1;dd.BindFlags=D3D11_BIND_DEPTH_STENCIL;
  ComPtr<ID3D11Texture2D> dt;Check(device->CreateTexture2D(&dd,nullptr,&dt));Check(device->CreateDepthStencilView(dt.Get(),nullptr,&depth));
 }
 void Draw(Instance* items,UINT count,UINT w,UINT h,float x,float z,float zoom,float logicalWidth,float logicalHeight) {
  Resize(std::clamp(w,16u,3840u),std::clamp(h,16u,2160u));count=std::min(count,Limit);
  // SwapChainPanel composes in logical pixels. Its back buffer uses physical pixels
  // (or a lower quality cap), so supply the inverse scale instead of cropping it.
  ComPtr<IDXGISwapChain2> composition;Check(swap.As(&composition));
  DXGI_MATRIX_3X2_F transform={logicalWidth/width,0,0,logicalHeight/height,0,0};Check(composition->SetMatrixTransform(&transform));
  XMVECTOR at=XMVectorSet(x,0,z,0);XMMATRIX view=XMMatrixLookAtLH(XMVectorAdd(at,XMVectorSet(26,30,26,0)),at,XMVectorSet(0,1,0,0));
  XMFLOAT4X4 vp;XMStoreFloat4x4(&vp,view*XMMatrixOrthographicLH(zoom*float(width)/height,zoom,.1f,160));context->UpdateSubresource(camera.Get(),0,nullptr,&vp,0,0);
  D3D11_MAPPED_SUBRESOURCE mapped;Check(context->Map(instances.Get(),0,D3D11_MAP_WRITE_DISCARD,0,&mapped));memcpy(mapped.pData,items,count*sizeof(Instance));context->Unmap(instances.Get(),0);
  float clear[]={2.f/3,2.f/3,2.f/3,1};context->ClearRenderTargetView(target.Get(),clear);context->ClearDepthStencilView(depth.Get(),D3D11_CLEAR_DEPTH|D3D11_CLEAR_STENCIL,1,0);
  ID3D11RenderTargetView* rt=target.Get();context->OMSetRenderTargets(1,&rt,depth.Get());D3D11_VIEWPORT viewport={0,0,float(width),float(height),0,1};context->RSSetViewports(1,&viewport);context->RSSetState(raster.Get());
  ID3D11Buffer* buffs[]={vertices.Get(),instances.Get()};UINT strides[]={sizeof(Vertex),sizeof(Instance)},offsets[]={0,0};context->IASetVertexBuffers(0,2,buffs,strides,offsets);context->IASetInputLayout(layout.Get());context->IASetPrimitiveTopology(D3D11_PRIMITIVE_TOPOLOGY_TRIANGLELIST);
  context->VSSetShader(vs.Get(),nullptr,0);ID3D11Buffer* cb=camera.Get();context->VSSetConstantBuffers(0,1,&cb);context->PSSetShader(ps.Get(),nullptr,0);context->DrawInstanced(36,count,0,0);Check(swap->Present(1,0));
 }
};
}
#define API extern "C" __declspec(dllexport)
API HRESULT __cdecl CreateRenderer(IUnknown* panel,void** result){try{*result=new Renderer(panel);return S_OK;}catch(HRESULT hr){return hr;}catch(...){return E_FAIL;}}
API HRESULT __cdecl RenderWorld(void* r,Instance* data,int count,int w,int h,float x,float z,float zoom,float logicalWidth,float logicalHeight){try{static_cast<Renderer*>(r)->Draw(data,count,w,h,x,z,zoom,logicalWidth,logicalHeight);return S_OK;}catch(HRESULT hr){return hr;}catch(...){return E_FAIL;}}
API int __cdecl RendererFeatureLevel(void* r){return int(static_cast<Renderer*>(r)->level);}
API void __cdecl TrimRenderer(void* r){ComPtr<IDXGIDevice3> dx; if(SUCCEEDED(static_cast<Renderer*>(r)->device.As(&dx)))dx->Trim();}
API void __cdecl DestroyRenderer(void* r){delete static_cast<Renderer*>(r);}
