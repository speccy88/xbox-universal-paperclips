using System;
using System.Runtime.InteropServices;
using Windows.UI.Xaml.Controls;
namespace UniversalPaperclipsXbox.Rendering
{
    public sealed class WorldRenderer : IDisposable
    {
        [StructLayout(LayoutKind.Sequential)] public struct Box { public float X,Y,Z,SX,SY,SZ,Gray,Yaw,R,G,B,Roughness,Emission,Tilt; public int Mesh; public float Padding; }
        [DllImport("Ascent.Renderer.dll", CallingConvention=CallingConvention.Cdecl)] static extern int CreateRenderer(IntPtr panel, out IntPtr renderer);
        [DllImport("Ascent.Renderer.dll", CallingConvention=CallingConvention.Cdecl)] static extern int RenderWorld(IntPtr renderer, [In] Box[] boxes,int count,int w,int h,float x,float z,float zoom,float logicalWidth,float logicalHeight,int lowQuality);
        [DllImport("Ascent.Renderer.dll", CallingConvention=CallingConvention.Cdecl)] static extern int RendererFeatureLevel(IntPtr renderer);
        [DllImport("Ascent.Renderer.dll", CallingConvention=CallingConvention.Cdecl)] static extern void TrimRenderer(IntPtr renderer);
        [DllImport("Ascent.Renderer.dll", CallingConvention=CallingConvention.Cdecl)] static extern void DestroyRenderer(IntPtr renderer);
        private IntPtr handle;
        bool disposed;int attempts;DateTime retryAfter;
        private readonly SwapChainPanel panel;
        public readonly Box[] Boxes = new Box[8192];
        public int Count { get; private set; }
        public string Status { get; private set; }
        public float CameraX=3.5f,CameraZ=-3.5f,Zoom=12;
        public int RenderWidth { get; private set; }
        public int RenderHeight { get; private set; }
        public bool Ready => handle!=IntPtr.Zero;
        public WorldRenderer(SwapChainPanel panel)
        {
            this.panel=panel;
            Create();
        }
        void Create()
        {
            attempts++;retryAfter=DateTime.UtcNow.AddSeconds(2);
            try {
                var p=Marshal.GetIUnknownForObject(panel);
                try { Marshal.ThrowExceptionForHR(CreateRenderer(p,out handle)); }
                finally { Marshal.Release(p); }
                Status="D3D11 · FL 0x"+RendererFeatureLevel(handle).ToString("X");
            } catch(Exception e) { Status="3D unavailable: "+e.Message; }
        }
        public void Clear(){ Count=0; }
        public void Add(double x,double y,double z,double sx,double sy,double sz,double gray,double yaw=0,double red=1,double green=1,double blue=1,double roughness=.65,double emission=0,int mesh=0,double tilt=0)
        {
            if(Count>=Boxes.Length)return;
            Boxes[Count++]=new Box { X=(float)x,Y=(float)y,Z=(float)z,SX=(float)sx,SY=(float)sy,SZ=(float)sz,Gray=(float)gray,Yaw=(float)yaw,R=(float)red,G=(float)green,B=(float)blue,Roughness=(float)roughness,Emission=(float)emission,Mesh=mesh,Tilt=(float)tilt };
        }
        public void Cylinder(double x,double y,double z,double diameter,double height,double gray,double yaw=0,double tilt=0,double red=1,double green=1,double blue=1,double roughness=.35,double emission=0)
            =>Add(x,y,z,diameter,height,diameter,gray,yaw,red,green,blue,roughness,emission,1,tilt);
        public void Draw(bool lowQuality)
        {
            if(disposed)return;
            if(!Ready&&attempts<3&&DateTime.UtcNow>=retryAfter)Create();
            if(!Ready||panel.ActualWidth<1||panel.ActualHeight<1)return;
            // Render the world at a full 1080p minimum in normal quality even when
            // the XAML host reports a 720p logical viewport. Honor higher DPI up to 1440p.
            int width=lowQuality?1280:Math.Min(2560,Math.Max(1920,(int)(panel.ActualWidth*panel.CompositionScaleX)));
            int height=Math.Max(16,(int)(width*panel.ActualHeight/panel.ActualWidth));
            RenderWidth=width;RenderHeight=height;
            int hr=RenderWorld(handle,Boxes,Count,width,height,CameraX,CameraZ,Zoom,(float)panel.ActualWidth,(float)panel.ActualHeight,lowQuality?1:0);
            if(hr<0){ Status="Graphics device interrupted: 0x"+hr.ToString("X");ReleaseDevice();retryAfter=DateTime.UtcNow.AddSeconds(2); }
        }
        public void Trim(){if(Ready)TrimRenderer(handle);}
        void ReleaseDevice(){if(Ready){DestroyRenderer(handle);handle=IntPtr.Zero;}}
        public void Recreate(){if(disposed)return;ReleaseDevice();attempts=0;Create();}
        public void Dispose(){disposed=true;ReleaseDevice();}
    }
}
