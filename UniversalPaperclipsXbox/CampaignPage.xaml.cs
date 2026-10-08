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
  readonly Stopwatch clock=Stopwatch.StartNew();readonly List<Button> buttons=new List<Button>();readonly int[] selections=new int[10];readonly double[] scrolls=new double[10];
  List<MenuEntry> entries=new List<MenuEntry>();readonly Dictionary<string,MediaPlayer> audio=new Dictionary<string,MediaPlayer>();
  bool suspended,active=true,options,title=true,details,movingFocus,tree,french,sound,motion,opaque,lowQuality,saving,loaded,confirming,diagnostics;
  Action confirmAction;int tab,selected,assetId,treeBranch;double previous,lastUi,lastSave,lastFrame,totalFrame;int frameCount;string feedback="";
  string T(string en,string fr)=>french?fr:en;string Money(decimal n)=>n.ToString("C2",CultureInfo.GetCultureInfo(french?"fr-CA":"en-US"));
  public CampaignPage()
  {
   InitializeComponent();ReadOptions();Loaded+=LoadedPage;Unloaded+=(s,e)=>Stop();pad.Action+=Input;
   AddHandler(PreviewKeyDownEvent,new KeyEventHandler(HandleKeyDown),true);AddHandler(PreviewKeyUpEvent,new KeyEventHandler((s,e)=>{if((int)e.Key>=195&&(int)e.Key<=218||e.Key==VirtualKey.Space)e.Handled=true;}),true);
   GettingFocus+=(s,e)=>{if(pad.Connected&&!movingFocus&&(e.InputDevice==FocusInputDeviceKind.GameController||e.InputDevice==FocusInputDeviceKind.Keyboard))e.Cancel=true;};
   Window.Current.VisibilityChanged+=VisibilityChanged;Window.Current.Activated+=Activated;
  }
  void ReadOptions(){var v=ApplicationData.Current.LocalSettings.Values;french=v.ContainsKey("Language")&&(string)v["Language"]=="fr";sound=!v.ContainsKey("Sound")||(bool)v["Sound"];motion=!v.ContainsKey("Motion")||(bool)v["Motion"];opaque=v.ContainsKey("Opaque")&&(bool)v["Opaque"];lowQuality=v.ContainsKey("LowQuality")&&(bool)v["LowQuality"];}
  void StoreOptions(){var v=ApplicationData.Current.LocalSettings.Values;v["Language"]=french?"fr":"en";v["Sound"]=sound;v["Motion"]=motion;v["Opaque"]=opaque;v["LowQuality"]=lowQuality;MenuWindow.Background=new SolidColorBrush(Color.FromArgb(opaque?(byte)255:(byte)237,227,227,227));}
  void LoadedPage(object sender,RoutedEventArgs args)
  {
   if(loaded)return;loaded=true;renderer=new WorldRenderer(WorldPanel);renderer.CameraX=8;renderer.CameraZ=2;
   foreach(string id in new[]{"clip","move","purchase","error","menu"}){var p=new MediaPlayer{Volume=.22,AudioCategory=MediaPlayerAudioCategory.GameEffects};p.CommandManager.IsEnabled=false;p.Source=MediaSource.CreateFromUri(new Uri("ms-appx:///Assets/"+id+".wav"));audio[id]=p;}
   StoreOptions();BuildMenu();previous=clock.Elapsed.TotalSeconds;CompositionTarget.Rendering+=Render;
  }
  void Sound(string id){if(sound&&active&&!suspended&&audio.TryGetValue(id,out var p)){p.PlaybackSession.Position=TimeSpan.Zero;p.Play();}}
  async void Render(object sender,object args)
  {
   if(suspended||renderer==null)return;double now=clock.Elapsed.TotalSeconds,dt=now-previous;previous=now;if(active)pad.Poll(now);
   if(engine!=null){engine.Paused=title||options||confirming;simulationClock.Advance(dt,engine.Paused,engine.Tick);}
   if(!options&&!confirming&&!title&&!tree&&renderer!=null){renderer.CameraX+=(float)(pad.CameraX*Math.Min(.05,dt)*7);renderer.CameraZ-=(float)(pad.CameraY*Math.Min(.05,dt)*7);renderer.Zoom=Math.Max(10,Math.Min(65,renderer.Zoom+(float)(pad.Zoom*dt*15)));}
   if(now-lastFrame>=(lowQuality?1.0/30:1.0/60)-.001){lastFrame=now;var sw=Stopwatch.StartNew();SceneBuilder.Build(renderer,engine?.State,engine==null?0:engine.State.Ticks*.25,motion&&!options&&!title);if(engine?.State.Phase>=6&&!options)renderer.Zoom=Math.Min(65,renderer.Zoom+(float)(dt*1.2));renderer.Draw(lowQuality);totalFrame+=sw.Elapsed.TotalMilliseconds;frameCount++;}
   if(now-lastUi>.25){lastUi=now;RefreshStatus();}
   if(engine!=null&&!title&&now-lastSave>=15&&!saving){lastSave=now;saving=true;try{await store.SaveAsync(engine.State);}finally{saving=false;}}
  }
  void RefreshStatus()
  {
   if(engine==null){StatusText.Text=T("Choose a separate campaign or your preserved original factory.","Choisissez une campagne distincte ou votre usine d'origine.");return;}
   var s=engine.State;var a=engine.Find(assetId)??engine.Depot;
   StatusText.Text=Money(s.Cash)+"  · "+T("Era ","Ère ")+s.Tech+" / 8  · "+s.Workers.Count+" / "+engine.Housing+T(" people"," personnes")+"  · "+CampaignEngine.Get(engine.Depot.Stock,"wire").ToString("0.0")+T(" kg wire"," kg fil")+"  · "+engine.UsedKW.ToString("0.0")+" / "+engine.AvailableKW.ToString("0.0")+" kW";
   if(!title&&!options&&!confirming&&!details&&!tree)DescriptionText.Text=(french?Catalog.Building[a.Kind].Fr:Catalog.Building[a.Kind].En)+" #"+a.Site+" · "+CampaignMenus.Status(a.Status,french)+"\n"+T("Local store ","Stock local ")+Catalog.Mass(a.Stock).ToString("0.0")+" / "+Catalog.Building[a.Kind].Capacity+" kg · "+T("Condition ","État ")+a.Condition.ToString("0.0")+"%\n"+(tab==0?NextGoal():tab==8?engine.ResearchNeeds(french):T("Queue ","File ")+a.Queue+" · "+T("Time ","Temps ")+(a.Progress).ToString("0")+" s");
   FeedbackText.Text=diagnostics?renderer.Status+" · "+(totalFrame/Math.Max(1,frameCount)).ToString("0.00")+" ms CPU submit · "+renderer.Count+" instances · "+(MemoryManager.AppMemoryUsage/1048576)+" / "+(MemoryManager.AppMemoryUsageLimit/1048576)+" MiB\n"+store.Status:feedback;
   if(s.Phase>=6&&!options&&!title&&!confirming){FeedbackText.Text=T("HUMAN INPUT IS NO LONGER REQUIRED.  Menu: statistics, checkpoint, title, exit.","L'INTERVENTION HUMAINE N'EST PLUS NÉCESSAIRE.  Menu : statistiques, point de contrôle, titre, quitter.");}
  }
  string NextGoal(){if(!engine.Has("bench"))return T("Recover materials, make and sell clips. Build a $12 workbench with 6 kg scrap.","Récupérez, fabriquez et vendez. Établi : 12 $ et 6 kg de rebuts.");if(engine.State.Workers.Count==0)return T("Hire a laborer. Assign them to the workbench and queue clips.","Recrutez un manœuvre, affectez-le à l'établi et lancez des lots.");return engine.ResearchNeeds(french);}
  void BuildMenu()
  {
   tree=false;details=false;entries.Clear();
   if(confirming){MenuTitle.Text=T("CONFIRM","CONFIRMER");entries.Add(new MenuEntry("Confirm","Confirmer","confirm"));entries.Add(new MenuEntry("Cancel","Annuler","cancel"));}
   else if(options){MenuTitle.Text=T("OPTIONS / PAUSED","OPTIONS / EN PAUSE");DescriptionText.Text=T("Real controls remain yours, even during autonomous operations.","Vous gardez ces commandes, même pendant les opérations autonomes.");entries.Add(new MenuEntry("Resume","Reprendre","options"));entries.Add(new MenuEntry("Language: "+(french?"French":"English"),"Langue : "+(french?"Français":"Anglais"),"language"));entries.Add(new MenuEntry("Sound: "+sound,"Son : "+sound,"sound"));entries.Add(new MenuEntry("Animations: "+motion,"Animations : "+motion,"motion"));entries.Add(new MenuEntry("Opaque panels: "+opaque,"Panneaux opaques : "+opaque,"opaque"));entries.Add(new MenuEntry("Low graphics quality: "+lowQuality,"Qualité graphique réduite : "+lowQuality,"quality"));if(engine!=null){entries.Add(new MenuEntry("Save now","Sauvegarder","save"));entries.Add(new MenuEntry("Load pre-takeover checkpoint","Charger le point avant la prise de contrôle","checkpoint"));entries.Add(new MenuEntry("Journey / statistics","Parcours / statistiques","journal"));}entries.Add(new MenuEntry("Return to title","Retour au titre","title"));entries.Add(new MenuEntry("Exit game","Quitter le jeu","exit"));}
   else if(title){MenuTitle.Text="INDUSTRIAL ASCENT / 2.0";DescriptionText.Text=T("Connected development campaign. A separate save. The original factory is preserved. Campaign pacing and console graphics are not yet validated.","Campagne en développement. Sauvegarde distincte. Usine d'origine conservée. Durée et graphismes Xbox non validés.");entries.Add(new MenuEntry("Continue campaign","Continuer la campagne","continue"));entries.Add(new MenuEntry("New campaign (archive existing)","Nouvelle campagne (archiver l'actuelle)","new"));entries.Add(new MenuEntry("Original paperclip factory","Usine de trombones d'origine","legacy"));entries.Add(new MenuEntry("Options / accessibility","Options / accessibilité","options"));entries.Add(new MenuEntry("Exit","Quitter","exit"));}
   else{MenuTitle.Text="LB  ‹  "+(french?CampaignMenus.French[tab]:CampaignMenus.English[tab])+"  ›  RB";entries=CampaignMenus.Rows(engine,tab,assetId);selected=selections[tab];}
   PresentRows();
   HintText.Text=T("LB/RB or Q/E: menus · A/Space: personal work · X/Enter: select · Y/F1: details · Menu/Esc: options", "LB/RB ou Q/E : menus · A/Espace : travail · X/Entrée : choisir · Y/F1 : détails · Menu/Échap : options");
  }
  void PresentRows()
  {
   ActionsPanel.Children.Clear();buttons.Clear();for(int i=0;i<entries.Count;i++){int index=i;var b=new Button{Content=new TextBlock{Text=french?entries[i].Fr:entries[i].En,TextWrapping=TextWrapping.Wrap,FontSize=21},HorizontalAlignment=HorizontalAlignment.Stretch,HorizontalContentAlignment=HorizontalAlignment.Left,Padding=new Thickness(10),Margin=new Thickness(0,4,0,4),MinHeight=52,BorderThickness=new Thickness(2),BorderBrush=new SolidColorBrush(Colors.Black),Background=new SolidColorBrush(Color.FromArgb(255,211,211,211)),Foreground=new SolidColorBrush(Colors.Black)};b.Click+=(s,e)=>{selected=index;Activate();};b.GotFocus+=(s,e)=>{if(!pad.Connected)selected=index;};buttons.Add(b);ActionsPanel.Children.Add(b);}selected=Math.Max(0,Math.Min(selected,buttons.Count-1));Focus();
  }
  void Focus(){if(buttons.Count==0)return;for(int i=0;i<buttons.Count;i++){buttons[i].BorderThickness=new Thickness(i==selected?4:2);buttons[i].Background=new SolidColorBrush(i==selected?Colors.White:Color.FromArgb(255,211,211,211));}movingFocus=true;try{buttons[selected].Focus(FocusState.Keyboard);buttons[selected].StartBringIntoView();}finally{movingFocus=false;}if(!title&&!options&&!confirming&&!details&&!tree){selections[tab]=selected;scrolls[tab]=MenuScroll.VerticalOffset;}}
  void Move(int d){selected=Math.Max(0,Math.Min(buttons.Count-1,selected+d));Focus();Sound("move");}
  void CycleTab(int d){if(title||options||confirming)return;tree=false;details=false;tab=(tab+d+10)%10;BuildMenu();MenuScroll.ChangeView(null,scrolls[tab],null,true);Sound("menu");}
  void Input(GameAction action)
  {
   if(action==GameAction.Pause){options=!options;confirming=false;BuildMenu();pad.Reset();return;}
   if(action==GameAction.Back){Back();return;}
   if(action==GameAction.Diagnostics){diagnostics=!diagnostics;return;}
   if(action==GameAction.PreviousTab){CycleTab(-1);return;}if(action==GameAction.NextTab){CycleTab(1);return;}
   if(action==GameAction.Previous||action==GameAction.Left){Move(-1);return;}if(action==GameAction.Next||action==GameAction.Right){Move(1);return;}
   if(action==GameAction.Details){ShowDetails();return;}
   if(action==GameAction.Make){if(title||options||confirming){Activate();return;}if(engine!=null&&!details&&!tree){Apply(new Command{Kind=CommandKind.Work,Key=engine.State.Personal,Amount=5});Sound("clip");}return;}
   if(action==GameAction.Activate)Activate();
  }
  void HandleKeyDown(object sender,KeyRoutedEventArgs e)
  {
   if((int)e.Key>=195&&(int)e.Key<=218){e.Handled=true;return;}
   bool arrows=e.Key==VirtualKey.Up||e.Key==VirtualKey.Down||e.Key==VirtualKey.Left||e.Key==VirtualKey.Right;
   if(arrows&&pad.Connected){e.Handled=true;return;}
   if(e.Key==VirtualKey.Tab)return;e.Handled=true;if(e.KeyStatus.WasKeyDown)return;
   switch(e.Key){case VirtualKey.Space:Input(GameAction.Make);break;case VirtualKey.Enter:Activate();break;case VirtualKey.Escape:Input(GameAction.Pause);break;case VirtualKey.F3:Input(GameAction.Diagnostics);break;case VirtualKey.F1:ShowDetails();break;case VirtualKey.Q:CycleTab(-1);break;case VirtualKey.E:CycleTab(1);break;case VirtualKey.Up:Move(-1);break;case VirtualKey.Down:Move(1);break;case VirtualKey.Left:Move(-1);break;case VirtualKey.Right:Move(1);break;case VirtualKey.J:renderer.CameraX-=2;break;case VirtualKey.L:renderer.CameraX+=2;break;case VirtualKey.I:renderer.CameraZ-=2;break;case VirtualKey.K:renderer.CameraZ+=2;break;case VirtualKey.Add:renderer.Zoom=Math.Max(10,renderer.Zoom-2);break;case VirtualKey.Subtract:renderer.Zoom=Math.Min(65,renderer.Zoom+2);break;default:e.Handled=false;break;}
  }
  async void Activate()
  {
   if(selected<0||selected>=entries.Count)return;var entry=entries[selected];if(entry.Command!=null){Apply(entry.Command);return;}
   string action=entry.Action;
   if(action.StartsWith("build:")){var id=action.Substring(6);entries=new List<MenuEntry>();var b=Catalog.Building[id];for(int site=1;site<60;site++)if(site%10+b.Width<=10&&!engine.State.Assets.Any(a=>a.Site/10==site/10&&a.Site<site+b.Width&&a.Site+Catalog.Building[a.Kind].Width>site))entries.Add(new MenuEntry(T("District ","Secteur ")+(site/10+1)+" / "+site,T("District ","Secteur ")+(site/10+1)+" / "+site,"site:"+id+":"+site));details=true;DescriptionText.Text=(french?b.Fr:b.En)+" · "+Money(b.Cost)+" + "+b.Material+" kg "+b.MaterialId;selected=0;PresentRows();return;}
   if(action.StartsWith("site:")){var p=action.Split(':');Confirm(T("Build at site ","Construire au site ")+p[2]+"?",()=>Apply(new Command{Kind=CommandKind.Build,Key=p[1],Other=int.Parse(p[2])}));return;}
   if(action.StartsWith("research:")){var n=TechnologyTree.ById[action.Substring(9)];Confirm((french?n.Fr:n.En)+" · "+Money(n.Funding)+"\n"+(french?n.TradeoffFr:n.Tradeoff),()=>Apply(new Command{Kind=CommandKind.FundResearch,Key=n.Id}));return;}
   switch(action){
    case "new":Confirm(T("Archive the current campaign and start on an empty plot? Legacy saves are untouched.","Archiver la campagne et commencer sur un terrain vide? Sauvegarde d'origine conservée."),async()=>{await store.ArchiveAsync();engine=new CampaignEngine(CampaignState.New());title=false;tab=0;assetId=0;await store.SaveAsync(engine.State);BuildMenu();});break;
    case "continue":var saved=await store.LoadAsync();if(saved!=null){engine=new CampaignEngine(saved);title=false;options=false;simulationClock.Reset();previous=clock.Elapsed.TotalSeconds;BuildMenu();}else feedback=T("No readable campaign. Original files retained. Start a new campaign to archive them.","Aucune campagne lisible. Fichiers conservés. Nouvelle campagne pour les archiver.");break;
    case "legacy":Stop();Window.Current.Content=new MainPage();break;
    case "options":options=!options;BuildMenu();break;
    case "language":french=!french;StoreOptions();BuildMenu();break;
    case "sound":sound=!sound;if(!sound)foreach(var p in audio.Values)p.Pause();StoreOptions();BuildMenu();break;
    case "motion":motion=!motion;StoreOptions();BuildMenu();break;
    case "opaque":opaque=!opaque;StoreOptions();BuildMenu();break;
    case "quality":lowQuality=!lowQuality;StoreOptions();BuildMenu();break;
    case "save":if(engine!=null)await store.SaveAsync(engine.State);feedback=store.Status;break;
    case "title":if(engine!=null)await store.SaveAsync(engine.State);title=true;options=false;BuildMenu();break;
    case "exit":if(engine!=null)await store.SaveAsync(engine.State);Application.Current.Exit();break;
    case "checkpoint":Confirm(T("Archive this campaign and restore the preserved pre-takeover checkpoint?","Archiver cette campagne et restaurer le point avant la prise de contrôle?"),async()=>{var cp=await store.LoadAsync(true);if(cp==null){feedback=store.Status;return;}await store.ArchiveAsync();engine=new CampaignEngine(cp);title=false;options=false;await store.SaveAsync(cp);BuildMenu();});break;
    case "confirm":confirming=false;options=false;var callback=confirmAction;confirmAction=null;if(engine!=null)engine.Paused=false;BuildMenu();callback?.Invoke();break;
    case "cancel":confirming=false;BuildMenu();break;
    case "asset":var index=engine.State.Assets.FindIndex(a=>a.Id==assetId);assetId=engine.State.Assets[(index+1)%engine.State.Assets.Count].Id;BuildMenu();break;
    case "pausefactory":engine.State.StrategicPause=!engine.State.StrategicPause;feedback=T("Strategic pause: ","Pause stratégique : ")+engine.State.StrategicPause;break;
    case "shipping":engine.State.AutomaticShipping=!engine.State.AutomaticShipping;BuildMenu();break;
    case "tree":ShowTree();break;
    case "branch":treeBranch++;ShowTree();break;
    case "journal":ShowReport(string.Join("\n",engine.State.Journal)+"\n"+T("Active time: ","Temps actif : ")+TimeSpan.FromSeconds(engine.State.Ticks/4)+"\n"+T("Produced: ","Production : ")+string.Join(", ",engine.State.Produced.Select(x=>x.Key+" "+x.Value))+"\n"+T("Credits: Original game — Frank Lantz / Bennett Foddy. Native prototype and procedural assets. VT323: SIL OFL.","Crédits : jeu original — Frank Lantz / Bennett Foddy. Prototype natif et graphismes procéduraux. VT323 : SIL OFL."));break;
    case "maintenance":ShowReport(string.Join("\n",engine.State.Maintenance.Select(m=>"#"+m.AssetId+" "+m.Mode+" / "+m.Trade+" / "+m.Part+" / "+m.Remaining.ToString("0")+" s / "+m.Status)));break;
    case "recommend":ShowReport(engine.State.Tech<8?T("AI coordination is not commissioned. Continue research.","Coordination IA non acquise. Poursuivez la recherche."):T("Priority: ","Priorité : ")+string.Join("\n",engine.State.Assets.Where(a=>a.Status!="running").Select(a=>a.Id+" "+CampaignMenus.Status(a.Status,french)))+"\n"+T("Delegate 1: maintenance; 2: schedules; 3: procurement and sales. Review fuel and spares first.","Délégation 1 : maintenance; 2 : horaires; 3 : achats et ventes. Vérifiez combustible et pièces."));break;
    case "commit":Confirm(T("POINT OF NO RETURN. Preserve a separate checkpoint, then grant an irreversible autonomous mandate? Real pause, save, options and exit always remain available.","POINT DE NON-RETOUR. Préserver un point distinct, puis accorder un mandat autonome irréversible? Pause, sauvegarde, options et sortie restent disponibles."),async()=>{engine.Paused=true;bool ok=await store.SaveAsync(engine.State,true);engine.Paused=false;if(ok){engine.State.CheckpointReady=true;Apply(new Command{Kind=CommandKind.Commit});}else feedback=store.Status;});break;
    case "back":Back();break;
   }
   Sound("menu");
  }
  void Apply(Command command){if(engine==null)return;engine.Paused=options||title||confirming;var result=engine.Execute(command);feedback=french?result.Fr:result.En;Sound(result.Ok?"purchase":"error");if(!details&&!tree)BuildMenu();RefreshStatus();}
  void Confirm(string prompt,Action action){confirming=true;confirmAction=action;DescriptionText.Text=prompt;selected=0;BuildMenu();pad.Reset();}
  void ShowReport(string text){details=true;MenuTitle.Text=T("REPORT / B BACK","RAPPORT / B RETOUR");DescriptionText.Text=text;entries=new List<MenuEntry>{new MenuEntry("Back","Retour","back")};selected=0;PresentRows();}
  void ShowDetails(){if(selected<0||selected>=entries.Count)return;var e=entries[selected];ShowReport((french?e.Fr:e.En)+"\n"+(french?e.DetailFr:e.DetailEn));}
  void ShowTree(){tree=true;details=false;MenuTitle.Text=T("TECHNOLOGY TREE","ARBRE TECHNOLOGIQUE");var branches=TechnologyTree.Nodes.Select(n=>n.Branch).Distinct().ToArray();string branch=branches[treeBranch%branches.Length];DescriptionText.Text=branch+"\n"+T("Prerequisite arrows show branches. Research needs an idle engineer, a qualified scientist and a lab. Funding and wages are separate.","Les flèches indiquent les prérequis. Ingénieur libre, scientifique qualifié et laboratoire requis. Financement et salaires distincts.");entries=new List<MenuEntry>{new MenuEntry("Next branch →","Branche suivante →","branch")};foreach(var n in TechnologyTree.Nodes.Where(n=>n.Branch==branch)){string state=engine.State.Technologies.Contains(n.Id)?"✓":TechnologyTree.Eligible(engine.State,n)?"○":"□";entries.Add(new MenuEntry(state+" "+n.En+" ← "+string.Join(", ",n.Parents),state+" "+n.Fr+" ← "+string.Join(", ",n.Parents),"research:"+n.Id){DetailEn=n.Tradeoff,DetailFr=n.TradeoffFr});}selected=0;PresentRows();}
  public void Back(){if(confirming){confirming=false;BuildMenu();}else if(details||tree){BuildMenu();}else if(options){options=false;BuildMenu();}else{options=true;BuildMenu();}pad.Reset();}
  async void VisibilityChanged(object sender,VisibilityChangedEventArgs e){if(e.Visible)Resume();else await SuspendAsync();}
  void Activated(object sender,WindowActivatedEventArgs e){active=e.WindowActivationState!=CoreWindowActivationState.Deactivated;pad.Reset();previous=clock.Elapsed.TotalSeconds;}
  public async Task SuspendAsync(){suspended=true;pad.Reset();simulationClock.Reset();foreach(var p in audio.Values)p.Pause();renderer?.Trim();if(engine!=null&&!title)await store.SaveAsync(engine.State);}
  public void Resume(){suspended=false;pad.Reset();simulationClock.Reset();previous=clock.Elapsed.TotalSeconds;}
  void Stop(){CompositionTarget.Rendering-=Render;Window.Current.VisibilityChanged-=VisibilityChanged;Window.Current.Activated-=Activated;pad.Dispose();renderer?.Dispose();foreach(var p in audio.Values)p.Dispose();}
 }
}
