using System;
using System.Linq;
using Windows.Foundation;
using Windows.UI;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Media.Animation;
using UniversalPaperclipsXbox.Input;
using UniversalPaperclipsXbox.Rendering;
using UniversalPaperclipsXbox.Ascent;
namespace UniversalPaperclipsXbox
{
 public sealed partial class CampaignPage
 {
  readonly ManagementDock dock=new ManagementDock();
  bool goalExpanded,dragging;Point dragPoint;double goalNoticeUntil,visualSeconds;
  bool CameraAvailable=>engine!=null&&!title&&!options&&!confirming&&!tree&&!details;
  bool ManagementModal=>title||options||confirming||tree||details;
  void ConfigurePanels()
  {
   var surface=new SolidColorBrush(Color.FromArgb(opaque?(byte)255:(byte)232,227,231,229));
   MenuWindow.Background=GoalWindow.Background=TechnologyWindow.Background=surface;
   ((PlaneProjection)DockedMenu.Projection).RotationY=opaque||!motion?0:10;
   DockedMenu.Background=surface;
   MenuProjection.RotationY=opaque||!motion?0:4;MenuProjection.RotationX=opaque||!motion?0:-1;
  }
  void LayoutDesktop()
  {
   if(ManagementModal)dock.Set(false,true);
   bool hidden=dock.IsDocked;
   MenuWindow.Visibility=tree||hidden?Visibility.Collapsed:Visibility.Visible;
   MenuBacking.Height=Math.Max(0,MenuWindow.ActualHeight);
   MenuBacking.Visibility=tree||hidden||opaque?Visibility.Collapsed:Visibility.Visible;
   DockedMenu.Visibility=hidden?Visibility.Visible:Visibility.Collapsed;
   DockButton.Visibility=CameraAvailable?Visibility.Visible:Visibility.Collapsed;
   DockedLabel.Text=T("X · OPEN\n","X · OUVRIR\n")+CampaignGuide.Name(tab,french);
   bool expanded=title||goalExpanded||clock.Elapsed.TotalSeconds<goalNoticeUntil;
   GoalBody.Visibility=expanded?Visibility.Visible:Visibility.Collapsed;
   GoalCaption.Text=(expanded?"− ":"+ ")+T("NEXT STEP","PROCHAINE ÉTAPE");
   CameraTools.Visibility=CameraAvailable?Visibility.Visible:Visibility.Collapsed;
   FitButton.Content=T("RS / F · FRAME","RS / F · CADRER");
   if(!ManagementModal)HintText.Text=hidden?T("X · Open menu   A · Repeat   Y · Next step   Right stick / drag · Pan   LT/RT / wheel · Zoom   Menu · Pause","X · Ouvrir   A · Répéter   Y · Objectif   Stick droit / glisser · Caméra   LT/RT / molette · Zoom   Menu · Pause"):
    (engine!=null&&CampaignGuide.Tabs(engine.State,fullMenus).Length>1?"LB/RB · Menus   ":"")+T("X · Choose   A · Repeat   B · Tuck away   Y · Details   Menu · Pause","X · Choisir   A · Répéter   B · Réduire   Y · Détails   Menu · Pause");
   if(DirectScreen)HintText.Text=HintText.Text.Replace("A · Repeat","A · Make +1").Replace("A · Répéter","A · Créer +1");
  }
  void SetDocked(bool value)
  {
   if(value&&!CameraAvailable)return;
   if(value==dock.IsDocked)return;
   bool before=dock.IsDocked;dock.Set(value,ManagementModal);LayoutDesktop();
   if(before&&!dock.IsDocked)AnimateMenu();
  }
  void AnimateMenu()
  {
   if(!motion||opaque)return;
   var animation=new DoubleAnimation{From=-28,To=0,Duration=new Duration(TimeSpan.FromMilliseconds(180)),EasingFunction=new CubicEase{EasingMode=EasingMode.EaseOut}};
   Storyboard.SetTarget(animation,MenuSlide);Storyboard.SetTargetProperty(animation,"X");var story=new Storyboard();story.Children.Add(animation);story.Begin();
  }
  void DockMenu(object sender,RoutedEventArgs e){SetDocked(true);}
  void RestoreMenu(object sender,RoutedEventArgs e){SetDocked(false);Focus();}
  void ToggleGoal(object sender,RoutedEventArgs e){if(DirectScreen)return;goalExpanded=!goalExpanded;goalNoticeUntil=0;LayoutDesktop();}
  void FitWorld()
  {
   if(renderer==null)return;
   var assets=engine?.State.Assets;
   if(assets==null||assets.Count<=1){renderer.Zoom=10;renderer.CameraX=dock.IsDocked?0:2.1f;renderer.CameraZ=dock.IsDocked?0:-2.1f;return;}
   double minX=0,maxX=0,minZ=0,maxZ=0;
   foreach(var a in assets){SceneBuilder.Position(a.Site,out double x,out double z);maxX=Math.Max(maxX,x+UniversalPaperclipsXbox.Ascent.Content.Building[a.Kind].Width*3.4);maxZ=Math.Max(maxZ,z+2);}
   float zoom=(float)Math.Max(12,Math.Min(55,(maxX-minX+maxZ-minZ)*.68));
   renderer.Zoom=zoom;renderer.CameraX=(float)((minX+maxX)/2)+(dock.IsDocked?0:zoom*.14f);renderer.CameraZ=(float)((minZ+maxZ)/2)-(dock.IsDocked?0:zoom*.14f);
  }
  void FrameWorld(object sender,RoutedEventArgs e){if(CameraAvailable)FitWorld();}
  void ZoomIn(object sender,RoutedEventArgs e){if(CameraAvailable){renderer.Zoom=Math.Max(6,renderer.Zoom-2);SetDocked(true);}}
  void ZoomOut(object sender,RoutedEventArgs e){if(CameraAvailable){renderer.Zoom=Math.Min(80,renderer.Zoom+2);SetDocked(true);}}
  void WorldPressed(object sender,PointerRoutedEventArgs e)
  {
   if(!CameraAvailable)return;var point=e.GetCurrentPoint(WorldViewport);if(!point.Properties.IsLeftButtonPressed)return;
   dragging=true;dragPoint=point.Position;WorldViewport.CapturePointer(e.Pointer);SetDocked(true);e.Handled=true;
  }
  void WorldMoved(object sender,PointerRoutedEventArgs e)
  {
   if(!dragging||!CameraAvailable)return;var p=e.GetCurrentPoint(WorldViewport).Position;double scale=renderer.Zoom/Math.Max(1,WorldViewport.ActualHeight);
   double dx=(p.X-dragPoint.X)*scale,dy=(p.Y-dragPoint.Y)*scale;
   renderer.CameraX+=(float)(dx*.707+dy*.97);renderer.CameraZ+=(float)(-dx*.707+dy*.97);dragPoint=p;e.Handled=true;
  }
  void WorldReleased(object sender,PointerRoutedEventArgs e){dragging=false;WorldViewport.ReleasePointerCapture(e.Pointer);}
  void WorldWheel(object sender,PointerRoutedEventArgs e){if(!CameraAvailable)return;renderer.Zoom=Math.Max(6,Math.Min(80,renderer.Zoom-e.GetCurrentPoint(WorldViewport).Properties.MouseWheelDelta/120f));SetDocked(true);e.Handled=true;}
 }
}
