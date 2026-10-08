using System;
using System.Runtime.InteropServices;
using Windows.UI.Xaml.Controls;
namespace UniversalPaperclipsXbox.Rendering
{
    public sealed class WorldRenderer : IDisposable
    {
        [StructLayout(LayoutKind.Sequential)] public struct Box { public float X,Y,Z,SX,SY,SZ,Gray,Yaw; }
        [DllImport("Ascent.Renderer.dll", CallingConvention=CallingConvention.Cdecl)] static extern int CreateRenderer(IntPtr panel, out IntPtr renderer);
        [DllImport("Ascent.Renderer.dll", CallingConvention=CallingConvention.Cdecl)] static extern int RenderWorld(IntPtr renderer, [In] Box[] boxes,int count,int w,int h,float x,float z,float zoom,float logicalWidth,float logicalHeight);
        [DllImport("Ascent.Renderer.dll", CallingConvention=CallingConvention.Cdecl)] static extern int RendererFeatureLevel(IntPtr renderer);
        [DllImport("Ascent.Renderer.dll", CallingConvention=CallingConvention.Cdecl)] static extern void TrimRenderer(IntPtr renderer);
        [DllImport("Ascent.Renderer.dll", CallingConvention=CallingConvention.Cdecl)] static extern void DestroyRenderer(IntPtr renderer);
        private IntPtr handle;
        private readonly SwapChainPanel panel;
        public readonly Box[] Boxes = new Box[8192];
        public int Count { get; private set; }
        public string Status { get; private set; }
        public float CameraX=6,CameraZ=4,Zoom=23;
        public bool Ready => handle!=IntPtr.Zero;
        public WorldRenderer(SwapChainPanel panel)
        {
            this.panel=panel;
            try {
                var p=Marshal.GetIUnknownForObject(panel);
                try { Marshal.ThrowExceptionForHR(CreateRenderer(p,out handle)); }
                finally { Marshal.Release(p); }
                Status="D3D11 · FL 0x"+RendererFeatureLevel(handle).ToString("X");
            } catch(Exception e) { Status="3D unavailable: "+e.Message; }
        }
        public void Clear(){ Count=0; }
        public void Add(double x,double y,double z,double sx,double sy,double sz,double gray,double yaw=0)
        {
            if(Count>=Boxes.Length)return;
            Boxes[Count++]=new Box { X=(float)x,Y=(float)y,Z=(float)z,SX=(float)sx,SY=(float)sy,SZ=(float)sz,Gray=(float)gray,Yaw=(float)yaw };
        }
        public void Draw(bool lowQuality)
        {
            if(!Ready||panel.ActualWidth<1||panel.ActualHeight<1)return;
            int width=Math.Min(lowQuality?1280:1920,(int)(panel.ActualWidth*panel.CompositionScaleX));
            int height=Math.Max(16,(int)(width*panel.ActualHeight/panel.ActualWidth));
            int hr=RenderWorld(handle,Boxes,Count,width,height,CameraX,CameraZ,Zoom,(float)panel.ActualWidth,(float)panel.ActualHeight);
            if(hr<0){ Status="Graphics device interrupted: 0x"+hr.ToString("X"); Dispose(); }
        }
        public void Trim(){if(Ready)TrimRenderer(handle);}
        public void Dispose(){if(Ready){DestroyRenderer(handle);handle=IntPtr.Zero;}}
    }
}
