using System;
using Catalog = UniversalPaperclipsXbox.Ascent.Content;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Threading.Tasks;
using Windows.System;
using Windows.Storage;
using Windows.UI;
using Windows.UI.Core;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.Media.Core;
using Windows.Media.Playback;
using UniversalPaperclipsXbox.Rendering;
using UniversalPaperclipsXbox.Ascent;
using UniversalPaperclipsXbox.Input;
using UniversalPaperclipsXbox.Persistence;
namespace UniversalPaperclipsXbox
{
 public sealed partial class CampaignPage : Page
 {
  WorldRenderer renderer;CampaignEngine engine;readonly CampaignStore store=new CampaignStore();readonly GamepadManager pad=new GamepadManager();readonly SimulationClock simulationClock=new SimulationClock();
  readonly DispatcherTimer uiTimer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(250)};
  readonly Stopwatch clock=Stopwatch.StartNew();readonly List<Button> buttons=new List<Button>();readonly int[] selections=new int[10];readonly double[] scrolls=new double[10];
  List<MenuEntry> entries=new List<MenuEntry>();readonly Dictionary<string,MediaPlayer> audio=new Dictionary<string,MediaPlayer>();
  bool suspended,active=true,options,title=true,details,movingFocus,tree,french,sound,motion,opaque,lowQuality,saving,loaded,confirming,diagnostics,stopped,report;
  int observerSpeed=1;Action confirmAction;int tab,selected,assetId,treeBranch;double previous,lastSave,lastFrame,totalFrame;int frameCount;string feedback="";
  string T(string en,string fr)=>french?fr:en;string Money(decimal n)=>n.ToString("C2",CultureInfo.GetCultureInfo(french?"fr-CA":"en-US"));
  public CampaignPage()
  {
   InitializeComponent();ReadOptions();Loaded+=LoadedPage;Unloaded+=(s,e)=>Stop();pad.Action+=Input;
   MenuScroll.BringIntoViewRequested+=(s,e)=>{if(report)e.Handled=true;};
   AddHandler(PreviewKeyDownEvent,new KeyEventHandler(HandleKeyDown),true);AddHandler(PreviewKeyUpEvent,new KeyEventHandler((s,e)=>{if((int)e.Key>=195&&(int)e.Key<=218||e.Key==VirtualKey.Space)e.Handled=true;}),true);
   // System focus transitions are not always cancellable. Keep one navigation
   // owner without throwing when Windows must restore focus after activation.
   GettingFocus+=(s,e)=>{if(pad.Connected&&!movingFocus&&(e.InputDevice==FocusInputDeviceKind.GameController||e.InputDevice==FocusInputDeviceKind.Keyboard))e.TryCancel();};
   Window.Current.VisibilityChanged+=VisibilityChanged;Window.Current.Activated+=Activated;
  }
  void ReadOptions(){var v=ApplicationData.Current.LocalSettings.Values;observerSpeed=v.ContainsKey("ObserverSpeed")?Convert.ToInt32(v["ObserverSpeed"]):1;if(observerSpeed!=4&&observerSpeed!=16)observerSpeed=1;soundVolume=v.ContainsKey("AscentVolume")?Math.Max(0,Math.Min(1,Convert.ToDouble(v["AscentVolume"]))):1;french=v.ContainsKey("Language")&&(string)v["Language"]=="fr";sound=!v.ContainsKey("Sound")||(bool)v["Sound"];motion=!v.ContainsKey("Motion")||(bool)v["Motion"];opaque=v.ContainsKey("Opaque")&&(bool)v["Opaque"];lowQuality=v.ContainsKey("LowQuality")&&(bool)v["LowQuality"];fullMenus=v.ContainsKey("FullMenus")&&(bool)v["FullMenus"];readable=!v.ContainsKey("ReadableText")||(bool)v["ReadableText"];}
  void StoreOptions(){if(store.ReadOnly){ConfigurePanels();return;}var v=ApplicationData.Current.LocalSettings.Values;v["ObserverSpeed"]=observerSpeed;v["AscentVolume"]=soundVolume;v["Language"]=french?"fr":"en";v["Sound"]=sound;v["Motion"]=motion;v["Opaque"]=opaque;v["LowQuality"]=lowQuality;v["FullMenus"]=fullMenus;v["ReadableText"]=readable;ConfigurePanels();}
  async void LoadedPage(object sender,RoutedEventArgs args)
  {
   if(loaded)return;loaded=true;renderer=new WorldRenderer(WorldPanel);FitWorld();
   foreach(string id in new[]{"clip","move","purchase","error","menu","industry","autonomous","workshop","haul","people","milestone","delivery","build"}){var p=new MediaPlayer{Volume=.22,AudioCategory=MediaPlayerAudioCategory.GameEffects};p.CommandManager.IsEnabled=false;p.Source=MediaSource.CreateFromUri(new Uri("ms-appx:///Assets/"+id+".wav"));if(new[]{"industry","autonomous","workshop","haul","people"}.Contains(id))p.IsLoopingEnabled=true;audio[id]=p;}
   StoreOptions();BuildMenu();previous=clock.Elapsed.TotalSeconds;CompositionTarget.Rendering+=Render;uiTimer.Tick+=(s,e)=>{if(active&&!suspended)RefreshStatus();};uiTimer.Start();
#if DEBUG || ASCENT_VALIDATION
   // Explicit developer-only scene request. It only loads packaged test data into a
   // save-disabled session; no path supplied by the request can be opened.
   var request=await ApplicationData.Current.LocalFolder.TryGetItemAsync("ascent-validation-request.txt") as StorageFile;
   if(request!=null){string scene=(await FileIO.ReadTextAsync(request)).Trim();await request.DeleteAsync();if(new[]{"direct-start","direct-start-fr","direct-auto","direct-workshop","direct-workshop-fr","direct-controls","small","medium","endgame","opening","opening-fr","workbench","workbench-fr","medium-fr","workshop","workshop-fr","technology","technology-fr","active-work","active-work-fr","customers","customers-fr","medium-docked","medium-low","medium-opaque","desktop-controls","plans","plans-fr","diagnosis","diagnosis-fr","people","people-fr","staff-policy","staff-policy-fr","repair-policy","operations-controls","advice","advice-fr","erosion","ending-controls","exceptions","persistence-write","persistence-reopen"}.Contains(scene))await StartValidationAsync(scene);}
#endif
  }
  void Sound(string id){if(sound&&active&&!suspended&&audio.TryGetValue(id,out var p)){p.Volume=.22*soundVolume;p.PlaybackSession.Position=TimeSpan.Zero;p.Play();}}
  async void Render(object sender,object args)
  {
   if(suspended||renderer==null)return;double now=clock.Elapsed.TotalSeconds,dt=now-previous;previous=now;if(active)pad.Poll(now);
   if(engine!=null){engine.Paused=!active||title||options||confirming;simulationClock.Advance(dt,engine.Paused,engine.Tick,engine.State.Phase>=5?observerSpeed:1);}
   if(CameraAvailable&&renderer!=null){if(Math.Abs(pad.CameraX)+Math.Abs(pad.CameraY)+Math.Abs(pad.Zoom)>.05)SetDocked(true);renderer.CameraX+=(float)(pad.CameraX*Math.Min(.05,dt)*7);renderer.CameraZ-=(float)(pad.CameraY*Math.Min(.05,dt)*7);renderer.Zoom=Math.Max(6,Math.Min(80,renderer.Zoom+(float)(pad.Zoom*dt*15)));}
   if(engine!=null&&!engine.Paused&&!engine.State.StrategicPause&&motion)visualSeconds+=Math.Min(.05,Math.Max(0,dt));
   if(now-lastFrame>=(lowQuality?1.0/30:1.0/60)-.001){lastFrame=now;var sw=Stopwatch.StartNew();SceneBuilder.Build(renderer,engine?.State,visualSeconds,motion&&engine!=null&&!title,assetId,clock.Elapsed.TotalSeconds<clipFlashUntil);if(engine?.State.Phase>=6&&!options&&!title&&!engine.Paused&&!engine.State.StrategicPause){renderer.Zoom=motion?Math.Min(80,renderer.Zoom+(float)(dt*1.2)):80;renderer.CameraX=motion?renderer.CameraX+(33-renderer.CameraX)*(float)(dt*.1):33;renderer.CameraZ=motion?renderer.CameraZ+(16-renderer.CameraZ)*(float)(dt*.1):16;}renderer.Draw(lowQuality);totalFrame+=sw.Elapsed.TotalMilliseconds;frameCount++;RecordPresentation(now,sw.Elapsed.TotalMilliseconds);}
   if(engine!=null&&!title&&now-lastSave>=15&&!saving){lastSave=now;saving=true;try{await store.SaveAsync(engine.State);}finally{saving=false;}}
  }
  void UpdateAmbience()
  {
   bool playing=sound&&active&&!suspended&&!title&&!options&&!confirming&&engine!=null&&!engine.State.StrategicPause;
   WorkAudio(playing);
   double activity=engine==null?0:Math.Min(1,engine.State.Assets.Count(a=>a.Id!=0&&a.Status=="running")/5.0);
   double cold=engine==null?0:Math.Min(1,engine.State.Phase/5.0);
   foreach(string id in new[]{"industry","autonomous"})if(audio.TryGetValue(id,out var p)){p.Volume=.12*soundVolume*activity*(id=="industry"?1-cold:cold);if(playing&&p.Volume>0){if(p.PlaybackSession.PlaybackState!=MediaPlaybackState.Playing)p.Play();}else p.Pause();}
  }
  void RefreshStatus()
  {
   UpdateAmbience();ObserveJourney();ObserveGuide();RefreshDesktop();
   if(engine==null){StatusText.Text=T("Begin with your own two hands.","Commencez avec vos deux mains.");FeedbackText.Text="";return;}
   var s=engine.State;var a=engine.Find(assetId)??engine.Depot;
   StatusText.Text=T("Wire: ","Fil : ")+CampaignEngine.Get(engine.Depot.Stock,"wire").ToString("0.0",CultureInfo.GetCultureInfo(french?"fr-CA":"en-US"))+" kg   ·   "+T("Rates: last 60 active seconds · Y for help","Taux : 60 dernières secondes actives · Aide : Y");
   if(!SimpleMenus||s.GuideStage>=7)StatusText.Text+= "   ·   "+T("Power ","Énergie ")+engine.UsedKW.ToString("0")+" / "+engine.AvailableKW.ToString("0")+" kW";
   if(s.Phase>=5&&observerSpeed>1)StatusText.Text+=T(" · OBSERVER "," · OBSERVATEUR ")+observerSpeed+T("x · rates per factory minute","x · taux par minute simulée");
   if(!title&&!options&&!confirming&&!details&&!tree)DescriptionText.Text=engine.State.Tactile&&tab==0?"":SimpleMenus?SimpleDescription(a):tab==0?WorkStatus():tab==8?ResearchChecklist():
    (french?Catalog.Building[a.Kind].Fr:Catalog.Building[a.Kind].En)+" · "+CampaignMenus.Status(a.Status,french)+"\n"+T("Jobs left: ","Tâches restantes : ")+a.Queue+"   ·   "+T("Local storage: ","Stockage local : ")+Catalog.Mass(a.Stock).ToString("0.0")+" / "+Catalog.Building[a.Kind].Capacity+" kg";
   FeedbackText.Text=diagnostics?renderer.Status+" · "+(totalFrame/Math.Max(1,frameCount)).ToString("0.00")+" ms CPU · "+renderer.Count+" objects · "+(MemoryManager.AppMemoryUsage/1048576)+" / "+(MemoryManager.AppMemoryUsageLimit/1048576)+" MiB\n"+store.Status:feedback;
   if(s.Phase>=6&&!options&&!title&&!confirming&&!diagnostics)FeedbackText.Text=T("HUMAN INPUT IS NO LONGER REQUIRED. Menu still opens pause, checkpoint and exit.","L'INTERVENTION HUMAINE N'EST PLUS NÉCESSAIRE. Menu : pause, point de contrôle et sortie.");
   RefreshSaleLabel();RefreshDirect();
  }
  string NextGoal(){if(!engine.Has("bench"))return T("Recover materials, make and sell clips. Build a $12 workbench with 6 kg scrap.","Récupérez, fabriquez et vendez. Établi : 12 $ et 6 kg de rebuts.");if(engine.State.Workers.Count==0)return T("Hire a laborer. Assign them to the workbench and queue clips.","Recrutez un manœuvre, affectez-le à l'établi et lancez des lots.");return engine.ResearchNeeds(french);}
  void BuildMenu()
  {
   advising=false;policyView="";planning=false;tree=false;details=false;report=false;customers=false;TechnologyWindow.Visibility=Visibility.Collapsed;MenuWindow.Visibility=Visibility.Visible;entries.Clear();
   if(confirming){MenuTitle.Text=T("CONFIRM","CONFIRMER");entries.Add(new MenuEntry("Confirm","Confirmer","confirm"));entries.Add(new MenuEntry("Cancel","Annuler","cancel"));}
   else if(options){MenuTitle.Text=T("OPTIONS / PAUSED","OPTIONS / EN PAUSE");DescriptionText.Text=T("Take your time. The game is paused.","Prenez votre temps. Le jeu est en pause.");entries.Add(new MenuEntry("Resume","Reprendre","options"));entries.Add(new MenuEntry("Language: "+(french?"French":"English"),"Langue : "+(french?"Français":"Anglais"),"language"));entries.Add(new MenuEntry("Text: "+(readable?"easy to read":"all pixel"),"Texte : "+(readable?"lecture facile":"tout en pixels"),"readable"));entries.Add(new MenuEntry("Management menus: "+(fullMenus?"show all":"discover gradually"),"Menus : "+(fullMenus?"tout afficher":"découvrir peu à peu"),"fullmenus"));entries.Add(new MenuEntry("Sound: "+sound,"Son : "+(sound?"Activé":"Désactivé"),"sound"));entries.Add(new MenuEntry("Volume: "+(int)(soundVolume*100)+"%","Volume : "+(int)(soundVolume*100)+" %","volume"));entries.Add(new MenuEntry("Animations: "+motion,"Animations : "+(motion?"Activées":"Désactivées"),"motion"));entries.Add(new MenuEntry("Opaque panels: "+opaque,"Panneaux opaques : "+(opaque?"Oui":"Non"),"opaque"));entries.Add(new MenuEntry("Low graphics quality: "+lowQuality,"Qualité graphique réduite : "+(lowQuality?"Oui":"Non"),"quality"));if(engine?.State.Phase>=5)entries.Add(new MenuEntry("Observer playback: "+observerSpeed+"x","Lecture observateur : "+observerSpeed+"x","observer-speed"));if(engine!=null){entries.Add(new MenuEntry("Save now","Sauvegarder","save"));entries.Add(new MenuEntry("Load pre-takeover checkpoint","Charger le point avant la prise de contrôle","checkpoint"));entries.Add(new MenuEntry("Journey / statistics","Parcours / statistiques","journal"));}entries.Add(new MenuEntry("Return to title","Retour au titre","title"));entries.Add(new MenuEntry("Exit game","Quitter le jeu","exit"));}
   else if(title){MenuTitle.Text="INDUSTRIAL ASCENT / 2.4.2";DescriptionText.Text=T("Start small and discover one new idea at a time. Your original factory has its own save.","Commencez petit et découvrez une idée à la fois. Votre usine d'origine garde sa sauvegarde.");entries.Add(new MenuEntry("Continue campaign","Continuer la campagne","continue"));entries.Add(new MenuEntry("New campaign (archive existing)","Nouvelle campagne (archiver l'actuelle)","new"));entries.Add(new MenuEntry("Original paperclip factory","Usine de trombones d'origine","legacy"));entries.Add(new MenuEntry("Options / accessibility","Options / accessibilité","options"));entries.Add(new MenuEntry("Exit","Quitter","exit"));}
   else{if(!CampaignGuide.Tabs(engine.State,fullMenus).Contains(tab))tab=0;MenuTitle.Text=CampaignGuide.Name(tab,french).ToUpperInvariant();entries=CampaignMenus.Rows(engine,tab,assetId,fullMenus);selected=selections[tab];}
#if DEBUG || ASCENT_VALIDATION
   if(title&&!options&&!confirming){entries.Add(new MenuEntry("Validate small world (no save)","Valider le petit monde (sans sauvegarde)","validate:small"));entries.Add(new MenuEntry("Validate medium world (no save)","Valider le monde moyen (sans sauvegarde)","validate:medium"));entries.Add(new MenuEntry("Validate ending world (no save)","Valider le monde final (sans sauvegarde)","validate:endgame"));}
#endif
   PresentRows();RefreshDesktop();RefreshSaleLabel();
   RefreshDirect();
   bool tabs=engine!=null&&CampaignGuide.Tabs(engine.State,fullMenus).Length>1&&!title&&!options;
   HintText.Text=(tabs?T("LB/RB · Menus   ","LB/RB · Menus   "):"")+T("X / Enter · Choose   A / Space · Repeat   Y / F1 · Help   Menu / Esc · Pause","X / Entrée · Choisir   A / Espace · Répéter   Y / F1 · Aide   Menu / Échap · Pause");
   if(DirectScreen)HintText.Text=HintText.Text.Replace("A / Space · Repeat","A / Space · Make +1").Replace("A / Espace · Répéter","A / Espace · Créer +1");
  }
  void PresentRows()
  {
   ActionsPanel.Children.Clear();buttons.Clear();for(int i=0;i<entries.Count;i++){int index=i;var b=new Button{Content=EntryContent(entries[i]),HorizontalAlignment=HorizontalAlignment.Stretch,HorizontalContentAlignment=HorizontalAlignment.Stretch,Padding=new Thickness(12,8,12,8),Margin=new Thickness(0,5,0,5),MinHeight=70,BorderThickness=new Thickness(2),BorderBrush=new SolidColorBrush(Colors.Black),Background=new SolidColorBrush(Color.FromArgb(255,211,211,211)),Foreground=new SolidColorBrush(Colors.Black)};b.Click+=(s,e)=>{selected=index;Activate();};b.GotFocus+=(s,e)=>{if(!pad.Connected)selected=index;};buttons.Add(b);ActionsPanel.Children.Add(b);}selected=Math.Max(0,Math.Min(selected,buttons.Count-1));Focus();
  }
  void Focus(){if(buttons.Count==0)return;for(int i=0;i<buttons.Count;i++){buttons[i].BorderThickness=new Thickness(i==selected?4:2);buttons[i].Background=new SolidColorBrush(i==selected?Colors.White:Color.FromArgb(255,211,211,211));}if(report)return;movingFocus=true;try{buttons[selected].Focus(FocusState.Keyboard);buttons[selected].StartBringIntoView();}finally{movingFocus=false;}if(!title&&!options&&!confirming&&!details&&!tree){selections[tab]=selected;scrolls[tab]=MenuScroll.VerticalOffset;}}
  void Move(int d){if(dock.ConsumeReveal(d<0?GameAction.Previous:GameAction.Next,ManagementModal)){LayoutDesktop();AnimateMenu();Focus();return;}if(report){MenuScroll.ChangeView(null,Math.Max(0,MenuScroll.VerticalOffset+d*110),null,true);return;}selected=Math.Max(0,Math.Min(buttons.Count-1,selected+d));Focus();Sound("move");}
  void CycleTab(int d){if(title||options||confirming||engine==null)return;var tabs=CampaignGuide.Tabs(engine.State,fullMenus);int index=Array.IndexOf(tabs,tab);OpenTab(tabs[(Math.Max(0,index)+d+tabs.Length)%tabs.Length]);}
  void Input(GameAction action)
  {
   if(action==GameAction.Pause){options=!options;confirming=false;BuildMenu();pad.Reset();return;}
   if(action==GameAction.Back){Back();return;}
   if(action==GameAction.FrameCamera){if(CameraAvailable)FitWorld();return;}
   if(action==GameAction.Diagnostics){diagnostics=!diagnostics;return;}
   if(dock.IsDocked&&action==GameAction.Details){ToggleGoal(null,null);return;}
   if(dock.ConsumeReveal(action,ManagementModal)){LayoutDesktop();AnimateMenu();Focus();return;}
   if(action==GameAction.PreviousTab){CycleTab(-1);return;}if(action==GameAction.NextTab){CycleTab(1);return;}
   if(action==GameAction.Previous||action==GameAction.Left){Move(-1);return;}if(action==GameAction.Next||action==GameAction.Right){Move(1);return;}
   if(action==GameAction.Details){ShowDetails();return;}
   if(action==GameAction.Make){if(title||options||confirming){Activate();return;}if(engine!=null&&!details&&!tree){Apply(engine.State.Tactile?new Command{Kind=CommandKind.Tactile,Key="clip"}:new Command{Kind=CommandKind.Work,Key=engine.RepeatPersonal,Amount=5});}return;}
   if(action==GameAction.Activate)Activate();
  }
  void HandleKeyDown(object sender,KeyRoutedEventArgs e)
  {
   if((int)e.Key>=195&&(int)e.Key<=218){e.Handled=true;return;}
   bool arrows=e.Key==VirtualKey.Up||e.Key==VirtualKey.Down||e.Key==VirtualKey.Left||e.Key==VirtualKey.Right;
   if(arrows&&pad.Connected){e.Handled=true;return;}
   if(e.Key==VirtualKey.Tab)return;e.Handled=true;if(e.KeyStatus.WasKeyDown)return;
   switch(e.Key){case VirtualKey.Space:Input(GameAction.Make);break;case VirtualKey.Enter:Activate();break;case VirtualKey.Escape:Input(GameAction.Pause);break;case VirtualKey.F3:Input(GameAction.Diagnostics);break;case VirtualKey.F1:Input(GameAction.Details);break;case VirtualKey.Q:CycleTab(-1);break;case VirtualKey.E:CycleTab(1);break;case VirtualKey.Up:Move(-1);break;case VirtualKey.Down:Move(1);break;case VirtualKey.Left:Move(-1);break;case VirtualKey.Right:Move(1);break;case VirtualKey.F:if(CameraAvailable)FitWorld();break;case VirtualKey.J:if(CameraAvailable){renderer.CameraX-=2;SetDocked(true);}break;case VirtualKey.L:if(CameraAvailable){renderer.CameraX+=2;SetDocked(true);}break;case VirtualKey.I:if(CameraAvailable){renderer.CameraZ-=2;SetDocked(true);}break;case VirtualKey.K:if(CameraAvailable){renderer.CameraZ+=2;SetDocked(true);}break;case VirtualKey.Add:ZoomIn(null,null);break;case VirtualKey.Subtract:ZoomOut(null,null);break;default:e.Handled=false;break;}
  }
  async void Activate()
  {
   if(dock.ConsumeReveal(GameAction.Activate,ManagementModal)){LayoutDesktop();AnimateMenu();Focus();return;}
   if(selected<0||selected>=entries.Count)return;var entry=entries[selected];if(entry.Command!=null){Apply(entry.Command);return;}
   string action=entry.Action;
   if(action.StartsWith("diagnose:")){assetId=int.Parse(action.Substring(9));ShowDiagnosis();return;}
   if(action.StartsWith("route:")){var route=action.Split(':');assetId=int.Parse(route[2]);OpenTab(int.Parse(route[1]));return;}

   if(action.StartsWith("visit:")){OpenTab(int.Parse(action.Substring(6)));return;}
   if(action.StartsWith("validate:")){await StartValidationAsync(action.Substring(9));return;}
   if(action.StartsWith("selectasset:")){assetId=int.Parse(action.Substring(12));BuildMenu();return;}
   if(action.StartsWith("order:")){var id=action.Substring(6);bool fromCustomers=customers;Confirm((french?entry.Fr:entry.En)+"\n"+(french?entry.DetailFr:entry.DetailEn),()=>{Apply(new Command{Kind=CommandKind.AcceptOrder,Key=id});if(fromCustomers)ShowCustomers();});return;}
   if(action.StartsWith("build:")){var id=action.Substring(6);var b=Catalog.Building[id];
    if(SimpleMenus&&engine.State.Tech<2){int site=Enumerable.Range(1,9).FirstOrDefault(p=>p%10+b.Width<=10&&!engine.State.Assets.Any(a=>a.Site/10==p/10&&a.Site<p+b.Width&&a.Site+Catalog.Building[a.Kind].Width>p));if(site!=0){Confirm((french?b.Fr:b.En)+" · "+Money(b.Cost)+" + "+b.Material+" kg "+(b.MaterialId=="scrap"?T("recovered metal","métal récupéré"):T("metal stock","métal"))+"\n"+T("Build beside your yard, at plot ","Construire près de votre cour, au terrain ")+site+"?",()=>Apply(new Command{Kind=CommandKind.Build,Key=id,Other=site}));return;}}
    entries=new List<MenuEntry>();for(int site=1;site<60;site++)if(site%10+b.Width<=10&&!engine.State.Assets.Any(a=>a.Site/10==site/10&&a.Site<site+b.Width&&a.Site+Catalog.Building[a.Kind].Width>site))entries.Add(new MenuEntry(T("District ","Secteur ")+(site/10+1)+" / "+site,T("District ","Secteur ")+(site/10+1)+" / "+site,"site:"+id+":"+site));details=true;DescriptionText.Text=(french?b.Fr:b.En)+" · "+Money(b.Cost)+" + "+b.Material+" kg "+b.MaterialId;selected=0;PresentRows();return;}
   if(action.StartsWith("site:")){var p=action.Split(':');Confirm(T("Build at site ","Construire au site ")+p[2]+"?",()=>Apply(new Command{Kind=CommandKind.Build,Key=p[1],Other=int.Parse(p[2])}));return;}
   if(action.StartsWith("research:")){var n=TechnologyTree.ById[action.Substring(9)];Confirm((french?n.Fr:n.En)+" · "+Money(n.Funding)+"\n"+(french?n.TradeoffFr:n.Tradeoff)+"\n"+TechnologyOperations.Detail(n,french),()=>Apply(new Command{Kind=CommandKind.FundResearch,Key=n.Id}));return;}
   switch(action){
    case "locked":feedback=T("Managed by autonomous operations. Real Options and exit remain available.","Gestion autonome. Options et sortie réelles toujours accessibles.");ShowDetails();break;
    case "new":Confirm(T("Archive the current campaign and start on an empty plot? Legacy saves are untouched.","Archiver la campagne et commencer sur un terrain vide? Sauvegarde d'origine conservée."),async()=>{await store.ArchiveAsync();engine=new CampaignEngine(CampaignState.NewDirect());title=false;tab=0;assetId=0;presentedGuide=-1;Array.Clear(selections,0,selections.Length);Array.Clear(scrolls,0,scrolls.Length);FitWorld();await store.SaveAsync(engine.State);BuildMenu();});break;
    case "continue":var saved=await store.LoadAsync();if(saved!=null){engine=new CampaignEngine(saved);title=false;options=false;FitWorld();simulationClock.Reset();previous=clock.Elapsed.TotalSeconds;BuildMenu();}else feedback=T("No readable campaign. Original files retained. Start a new campaign to archive them.","Aucune campagne lisible. Fichiers conservés. Nouvelle campagne pour les archiver.");break;
    case "legacy":Stop();Window.Current.Content=new MainPage();break;
    case "options":options=!options;BuildMenu();break;
    case "language":french=!french;StoreOptions();BuildMenu();break;
    case "readable":readable=!readable;StoreOptions();BuildMenu();break;
    case "fullmenus":fullMenus=!fullMenus;StoreOptions();BuildMenu();break;
    case "customers":ShowCustomers();break;
    case "diagnose":ShowDiagnosis();break;
    case "exceptions":ShowExceptions();break;
    case "authorityhistory":ShowReport(engine.AuthorityText(french)+"\n\n"+engine.AutonomyRequirements(french)+"\n\n"+engine.DecisionHistory(french));break;
    case "endingreport":ShowReport(engine.EndingReport(french));break;
    case "plans":ShowPlans();break;
    case "strategies":ShowBusinessChoices();break;
    case "peoplehistory":ShowReport(engine.WorkforceStory(french));break;
    case "staffpolicy":ShowPolicy("staff");break;
    case "repairpolicy":ShowPolicy("repair");break;
    case "decisionfinance":ShowReport(engine.DecisionFinance(french));break;
    case "sellclips":decimal sell=CampaignMenus.ClipsToSell(engine);if(sell<=0){feedback=engine.PromisedClips>0?T("These clips are promised. Choose Deliver when the order is ready.","Ces trombones sont promis. Choisissez Livrer quand la commande est prête."):T("No clips ready for a quick sale. Plan production or compare a customer order.","Aucun trombone pour une vente rapide. Prévoyez la production ou comparez une commande.");break;}Apply(new Command{Kind=CommandKind.Sell,Key="clips",Amount=sell});break;
    case "observer-speed":observerSpeed=observerSpeed==1?4:observerSpeed==4?16:1;StoreOptions();BuildMenu();break;
    case "sound":sound=!sound;if(!sound)foreach(var p in audio.Values)p.Pause();StoreOptions();BuildMenu();break;
    case "volume":soundVolume=soundVolume>=1?.25:soundVolume+.25;StoreOptions();BuildMenu();break;
    case "motion":motion=!motion;StoreOptions();BuildMenu();break;
    case "opaque":opaque=!opaque;StoreOptions();BuildMenu();break;
    case "quality":lowQuality=!lowQuality;StoreOptions();BuildMenu();break;
    case "save":if(engine!=null)await store.SaveAsync(engine.State);feedback=store.Status;break;
    case "title":if(engine!=null)await store.SaveAsync(engine.State);if(store.ReadOnly){store.ReadOnly=false;engine=null;validationScene="";ReadOptions();}title=true;options=false;BuildMenu();break;
    case "exit":if(engine!=null)await store.SaveAsync(engine.State);Application.Current.Exit();break;
    case "checkpoint":if(store.ReadOnly){feedback=T("Return to title before loading a saved campaign.","Revenez au titre avant de charger une campagne sauvegardée.");break;}Confirm(T("Archive this campaign and restore the preserved pre-takeover checkpoint?","Archiver cette campagne et restaurer le point avant la prise de contrôle?"),async()=>{var cp=await store.LoadAsync(true);if(cp==null){feedback=store.Status;return;}if(!CampaignCodec.SameCampaign(cp,engine?.State)){feedback=T("This checkpoint belongs to another archived campaign.","Ce point appartient à une autre campagne archivée.");return;}await store.ArchiveAsync();engine=new CampaignEngine(cp);title=false;options=false;await store.SaveAsync(cp);BuildMenu();});break;
    case "confirm":confirming=false;options=false;var callback=confirmAction;confirmAction=null;if(engine!=null)engine.Paused=false;BuildMenu();callback?.Invoke();break;
    case "cancel":confirming=false;BuildMenu();break;
    case "asset":details=true;entries=engine.State.Assets.OrderBy(a=>a.Site).Select(a=>new MenuEntry("#"+a.Site+" "+Catalog.Building[a.Kind].En+" · "+CampaignMenus.Status(a.Status,false),"#"+a.Site+" "+Catalog.Building[a.Kind].Fr+" · "+CampaignMenus.Status(a.Status,true),"selectasset:"+a.Id)).ToList();DescriptionText.Text=T("Select a site. X selects; B returns.","Choisissez un site. X sélectionne; B revient.");selected=0;PresentRows();break;
    case "pausefactory":engine.State.StrategicPause=!engine.State.StrategicPause;feedback=T("Strategic pause: ","Pause stratégique : ")+engine.State.StrategicPause;break;
    case "shipping":Apply(new Command{Kind=CommandKind.ToggleDispatch});break;
    case "tree":ShowTree();break;
    case "branch":treeBranch++;ShowTree();break;
    case "journal":ShowReport(engine.EndingReport(french)+"\n\n"+string.Join("\n",engine.State.Journal));break;
    case "accounts":ShowReport(engine.FinancialReport(french));break;
    case "period":ShowReport(engine.FinancialReport(french,true));break;
    case "maintenance":ShowReport(string.Join("\n",engine.State.Maintenance.Select(m=>"#"+m.AssetId+" "+m.Mode+" / "+m.Trade+" / "+m.Part+" / "+m.Remaining.ToString("0")+" s / "+m.Status)));break;
    case "recommend":ShowAdvice();break;
    case "commit":Confirm(T("POINT OF NO RETURN. Preserve a separate checkpoint, then grant an irreversible autonomous mandate? Real pause, save, options and exit always remain available.","POINT DE NON-RETOUR. Préserver un point distinct, puis accorder un mandat autonome irréversible? Pause, sauvegarde, options et sortie restent disponibles."),async()=>{if(!engine.AutonomousReady||engine.State.Phase<3||engine.State.Delegated<3){feedback=T("The autonomous infrastructure is not ready. No checkpoint was replaced.","Infrastructure autonome non prête. Aucun point remplacé.");return;}engine.Paused=true;bool ok=await store.SaveAsync(engine.State,true);engine.Paused=false;if(ok){engine.State.CheckpointReady=true;Apply(new Command{Kind=CommandKind.Commit});}else feedback=store.Status;});break;
    case "back":Back();break;
   }
   Sound("menu");
  }
  void Apply(Command command){if(engine==null)return;engine.Paused=options||title||confirming;var result=engine.Execute(command);feedback=french?result.Fr:result.En;Sound(result.Ok?(command.Kind==CommandKind.Tactile&&command.Key=="clip"?"clip":"purchase"):"error");if(command.Kind==CommandKind.Tactile&&command.Key=="clip"){if(result.Ok)clipFlashUntil=clock.Elapsed.TotalSeconds+.16;RefreshStatus();return;}if(advising)ShowAdvice();else if(policyView!="")ShowPolicy(policyView);else if(planning)ShowPlans();else if(!details&&!tree)BuildMenu();RefreshStatus();}
  void Confirm(string prompt,Action action){confirming=true;confirmAction=action;DescriptionText.Text=prompt;selected=0;BuildMenu();pad.Reset();}
  void ShowReport(string text){advising=false;policyView="";planning=false;customers=false;TechnologyWindow.Visibility=Visibility.Collapsed;MenuWindow.Visibility=Visibility.Visible;tree=false;details=true;report=true;MenuTitle.Text=T("REPORT / B BACK","RAPPORT / B RETOUR");DescriptionText.Text=T("Scroll to inspect. B returns to management; the factory continues unless paused.","Défilez pour consulter. B revient à la gestion; l’usine continue sauf en pause.");entries=new List<MenuEntry>{new MenuEntry("Back","Retour","back")};selected=0;PresentRows();ActionsPanel.Children.Add(new TextBlock{Text=text,TextWrapping=TextWrapping.Wrap,FontSize=30,FontFamily=BodyFont,Margin=new Thickness(0,8,0,16)});MenuScroll.ChangeView(null,0,null,true);RefreshDesktop();}
  void ShowDetails(){if(selected<0||selected>=entries.Count)return;var e=entries[selected];ShowReport((french?e.Fr:e.En)+"\n"+(french?e.DetailFr:e.DetailEn)+(engine!=null&&!options&&!title?"\n\n"+engine.MetricExplanation(french):""));}
  public void Back(){if(confirming){confirming=false;BuildMenu();}else if(details||tree){BuildMenu();}else if(options){options=false;BuildMenu();}else if(CameraAvailable){SetDocked(!dock.IsDocked);}else{options=true;BuildMenu();}pad.Reset();}
  async void VisibilityChanged(object sender,VisibilityChangedEventArgs e){if(e.Visible)Resume();else await SuspendAsync();}
  void Activated(object sender,WindowActivatedEventArgs e){active=e.WindowActivationState!=CoreWindowActivationState.Deactivated;pad.Reset();previous=clock.Elapsed.TotalSeconds;}
  public async Task SuspendAsync(){suspended=true;previousPresentation=0;pad.Reset();simulationClock.Reset();foreach(var p in audio.Values)p.Pause();renderer?.Trim();if(engine!=null&&!title)await store.SaveAsync(engine.State);}
  public void Resume(){suspended=false;previousPresentation=0;pad.Reset();simulationClock.Reset();previous=clock.Elapsed.TotalSeconds;}
  void Stop(){if(stopped)return;stopped=true;suspended=true;uiTimer.Stop();CompositionTarget.Rendering-=Render;Window.Current.VisibilityChanged-=VisibilityChanged;Window.Current.Activated-=Activated;pad.Dispose();renderer?.Dispose();foreach(var p in audio.Values)p.Dispose();}
 }
}
