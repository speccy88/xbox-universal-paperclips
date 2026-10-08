using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Media;
using UniversalPaperclipsXbox.Rendering;
namespace UniversalPaperclipsXbox
{
 public sealed partial class CampaignPage : Page
 {
  WorldRenderer renderer; bool suspended; readonly Stopwatch clock=Stopwatch.StartNew();
  public CampaignPage(){InitializeComponent();Loaded+=LoadedPage;Unloaded+=(s,e)=>Stop();}
  void LoadedPage(object sender,RoutedEventArgs args){renderer=new WorldRenderer(WorldPanel);CompositionTarget.Rendering+=Render;var b=new Button{Content="Open preserved legacy factory",FontSize=23,Margin=new Thickness(0,8,0,8)};b.Click+=(s,e)=>{Stop();Window.Current.Content=new MainPage();};ActionsPanel.Children.Add(b);}
  void Render(object sender,object args){if(suspended||renderer==null)return;renderer.Clear();renderer.Add(0,-.2,0,24,.3,24,.48);for(int i=-10;i<=10;i+=2){renderer.Add(i,.01,0,.03,.02,24,.6);renderer.Add(0,.01,i,24,.02,.03,.6);}renderer.Add(1,.7,1,2,.15,1,.85);for(int i=0;i<4;i++)renderer.Add(.2+(i%2)*1.6,.3,.6+(i/2)*.8,.12,.8,.12,.4);renderer.Add(1,1,1,.5,.5,.5,.7,clock.Elapsed.TotalSeconds);renderer.Draw(false);StatusText.Text=renderer.Status+" · "+(Windows.System.MemoryManager.AppMemoryUsage/1048576)+" / "+(Windows.System.MemoryManager.AppMemoryUsageLimit/1048576)+" MiB";}
  void Stop(){CompositionTarget.Rendering-=Render;renderer?.Dispose();}
  public Task SuspendAsync(){suspended=true;renderer?.Trim();return Task.CompletedTask;}
  public void Resume(){suspended=false;}
  public void Back(){}
 }
}
