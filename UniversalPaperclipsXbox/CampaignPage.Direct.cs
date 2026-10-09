using System;
using System.Linq;
using Windows.UI;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Media.Imaging;
using UniversalPaperclipsXbox.Ascent;
namespace UniversalPaperclipsXbox
{
 public sealed partial class CampaignPage
 {
  double clipFlashUntil;
  bool DirectScreen=>engine?.State.Tactile==true&&!ManagementModal;
  Image ActionIcon(string id,double size=58)=>new Image{Source=new SvgImageSource(new Uri("ms-appx:///Assets/Actions/"+id+".svg")),Width=size,Height=size,Margin=new Thickness(0,0,16,0),VerticalAlignment=VerticalAlignment.Center};
  UIElement EntryContent(MenuEntry entry)
  {
   var label=new TextBlock{Text=french?entry.Fr:entry.En,TextWrapping=TextWrapping.Wrap,Width=entry.Icon==""?584:510,FontSize=38,FontFamily=pixelFont,VerticalAlignment=VerticalAlignment.Center};
   if(entry.Icon=="")return label;
   var row=new StackPanel{Orientation=Orientation.Horizontal};row.Children.Add(ActionIcon(entry.Icon));row.Children.Add(label);return row;
  }
  void RefreshDirect()
  {
   bool direct=DirectScreen&&tab==0;
   DescriptionText.Visibility=direct?Visibility.Collapsed:Visibility.Visible;
   if(!direct)return;
   var fresh=DirectMenu.Rows(engine);
   // New discoveries alter the controls once. Making clips never rebuilds focus.
   if(!fresh.Select(EntryKey).SequenceEqual(entries.Select(EntryKey))){string key=selected>=0&&selected<entries.Count?EntryKey(entries[selected]):"";entries=fresh;selected=Math.Max(0,entries.FindIndex(x=>EntryKey(x)==key));PresentRows();}
   for(int i=0;i<entries.Count&&i<buttons.Count;i++)if(buttons[i].Content is StackPanel row&&row.Children.Last() is TextBlock label){
    label.Text=french?fresh[i].Fr:fresh[i].En;
    if(entries[i].Command?.Key=="clip")buttons[i].Background=new SolidColorBrush(clock.Elapsed.TotalSeconds<clipFlashUntil?Color.FromArgb(255,168,199,194):i==selected?Colors.White:Color.FromArgb(255,211,211,211));
   }
   StatusText.Text=T("WIRE ","FIL ")+Count(engine.WireClips)+T(" clips  ·  AUTOCLIPPERS "," trombones  ·  AUTOCLIPPERS ")+engine.State.Clippers+"  ·  "+T("SALES ","VENTES ")+(engine.State.AutoRetail?T("AUTO","AUTO"):T("MANUAL","MANUELLES"));
  }
  string directCardKey="";
  async System.Threading.Tasks.Task ValidateDirectAsync()
  {
   engine=new CampaignEngine(CampaignState.NewDirect(41));BuildMenu();
   long tick=engine.State.Ticks;var button=buttons[0];
   for(int i=0;i<100;i++)Input(UniversalPaperclipsXbox.Input.GameAction.Make);
   bool immediate=engine.ReadyClips==100&&engine.WireClips==900&&engine.State.Ticks==tick&&engine.Depot.Pending=="";
   bool stable=ReferenceEquals(button,buttons[0])&&selected==0;
   for(int i=0;i<52;i++)engine.Tick();RefreshStatus();selected=1;Input(UniversalPaperclipsXbox.Input.GameAction.Activate);
   bool wire=engine.WireClips==1900&&engine.State.Cash==2&&engine.State.Shipments.Count==0;
   string before=CampaignCodec.Encode(engine.State);SetDocked(true);Input(UniversalPaperclipsXbox.Input.GameAction.Activate);
   bool docked=!dock.IsDocked&&before==CampaignCodec.Encode(engine.State);
   Input(UniversalPaperclipsXbox.Input.GameAction.Pause);engine.Paused=true;tick=engine.State.Ticks;await System.Threading.Tasks.Task.Delay(400);
   bool pause=engine.State.Ticks==tick;selected=0;decimal made=CampaignEngine.Get(engine.State.Produced,"clips");Input(UniversalPaperclipsXbox.Input.GameAction.Make);
   bool modal=!options&&CampaignEngine.Get(engine.State.Produced,"clips")==made;
   ShowDetails();before=CampaignCodec.Encode(engine.State);Input(UniversalPaperclipsXbox.Input.GameAction.Make);bool detail=before==CampaignCodec.Encode(engine.State);Back();
   bool save=CampaignCodec.Encode(CampaignCodec.Decode(CampaignCodec.Encode(engine.State)))==CampaignCodec.Encode(engine.State);
   var checks=new[]{immediate,stable,wire,docked,pause,modal,detail,save};var names=new[]{"A_immediate_no_tick","focus_not_rebuilt","X_wire_immediate","dock_reveal_only","options_pause","modal_A_no_underlying_clip","details_A_isolated","save_roundtrip"};
   string json="{\"version\":\"2.4.2\",\"in_app_routing_only\":true,"+string.Join(",",names.Select((name,i)=>"\""+name+"\":"+checks[i].ToString().ToLowerInvariant()))+"}";
   var file=await Windows.Storage.ApplicationData.Current.LocalFolder.CreateFileAsync("ascent-direct-checks.json",Windows.Storage.CreationCollisionOption.ReplaceExisting);await Windows.Storage.FileIO.WriteTextAsync(file,json);
   feedback=checks.All(x=>x)?"Direct opening routing passed. Physical input untested.":"Direct opening routing failed.";
  }
  void DirectCard(string icon,string heading,string value,string extra="")
  {
   var row=new StackPanel{Orientation=Orientation.Horizontal};row.Children.Add(ActionIcon(icon,52));
   var text=new StackPanel{Width=276};text.Children.Add(new TextBlock{Text=heading,FontSize=29,TextWrapping=TextWrapping.Wrap});text.Children.Add(new TextBlock{Text=value,FontFamily=readableFont,FontSize=34,FontWeight=Windows.UI.Text.FontWeights.SemiBold,TextWrapping=TextWrapping.Wrap});
   if(extra!="")text.Children.Add(new TextBlock{Text=extra,FontSize=27,TextWrapping=TextWrapping.Wrap});row.Children.Add(text);DirectCards.Children.Add(row);
  }
  void RefreshDirectCards()
  {
   bool show=DirectScreen&&engine.State.Phase<4;
   DirectCards.Visibility=show?Visibility.Visible:Visibility.Collapsed;GoalTitle.Visibility=show?Visibility.Collapsed:Visibility.Visible;
   if(!show){directCardKey="";return;}
   GoalBody.Visibility=GoalProgress.Visibility=Visibility.Collapsed;GoalCaption.Text=T("LIVE PRODUCTION","PRODUCTION EN DIRECT");
   var s=engine.State;var shop=engine.FirstWorkshop;var worker=shop==null?null:s.Workers.FirstOrDefault(w=>!w.Retired&&w.Assignment==shop.Id);
   string sales=CampaignEngine.Get(s.MarketSold,"clips")>=engine.MarketDemand(UniversalPaperclipsXbox.Ascent.Content.Item["clips"])?T("Market full","Marché saturé"):s.AutoRetail?T("Selling automatically","Vente automatique"):T("Manual sales","Ventes manuelles");
   string key=french+"/"+engine.WireClips+"/"+s.Clippers+"/"+engine.Depot.Status+"/"+sales+"/"+Math.Ceiling(shop?.Construction??0)+"/"+worker?.Name+"/"+worker?.Batches+"/"+worker?.Education+"/"+Math.Ceiling(worker?.Arrival??0)+"/"+shop?.Status+"/"+(int)(shop?.Progress??0)+"/"+(shop==null?Count(Math.Min(500,CampaignEngine.Get(s.Produced,"clips"))):"");
   if(key==directCardKey)return;directCardKey=key;DirectCards.Children.Clear();
   DirectCard("wire",T("WIRE → PAPERCLIPS","FIL → TROMBONES"),Count(engine.WireClips),T("clips remaining","trombones restants"));
   DirectCard("machine","AUTOCLIPPER × "+s.Clippers,(engine.Depot.Status=="running"?s.Clippers:0)+T(" clips / s"," trombones / s"),s.Clippers==0?T("First machine: $5","Première machine : 5 $"):engine.WireClips==0?T("Buy wire ←","Acheter du fil ←"):T("Automatic production","Production automatique"));
   DirectCard("cash",T("PAPERCLIPS → CASH","TROMBONES → ARGENT"),T("$0.06 / clip","0,06 $ / pc"),sales);
   if(shop!=null){
    string state=shop.Construction>0?Math.Ceiling(shop.Construction)+T(" s · building"," s · chantier"):worker==null?T("Hire an operator ←","Embaucher ←"):worker.Arrival>0?Math.Ceiling(worker.Arrival)+T(" s · arriving"," s · arrivée"):CampaignMenus.Status(shop.Status,french);
    if(worker!=null&&shop.Status=="idle"&&engine.PlanFor(shop.Id)?.Notice=="target")state=T("Stock target met","Stock cible atteint");
    DirectCard("worker",worker==null?T("WORKSHOP","ATELIER"):worker.Name.ToUpperInvariant(),state,worker!=null?worker.Batches+T(" batches completed\n"," lots terminés\n")+Money(CampaignEngine.HourlyWage(worker))+"/h":"");
   }else if(s.Clippers>0)DirectCard("factory",T("WORKSHOP","ATELIER"),Count(Math.Min(500,CampaignEngine.Get(s.Produced,"clips")))+" / 500",T("clips made · kit $152.50","trombones fabriqués · 152,50 $"));
  }
 }
}
