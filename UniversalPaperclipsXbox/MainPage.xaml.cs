using System;
using System.Diagnostics;
using System.Globalization;
using System.Threading.Tasks;
using Windows.System;
using Windows.UI.Core;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Input;
using UniversalPaperclipsXbox.Game;
using UniversalPaperclipsXbox.Input;
using UniversalPaperclipsXbox.Persistence;

namespace UniversalPaperclipsXbox
{
    public sealed partial class MainPage : Page
    {
        private readonly SaveManager saves = new SaveManager();
        private readonly GamepadManager gamepad = new GamepadManager();
        private readonly Stopwatch clock = new Stopwatch();
        private readonly DispatcherTimer tick = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
        private GameEngine engine;
        private Button[] playControls, pauseControls;
        private bool ready, visible = true, active = true, paused, saving;
#if DEBUG
        private bool resetArmed;
#endif
        private double previousTime, lastUi, lastSave, feedbackUntil, sampleTime;
        private int uiUpdates;
        private double uiHz;
        private string feedback = "Make your first clip. Sales happen automatically.";


        public MainPage()
        {
            InitializeComponent();
            playControls = new[] { MakeButton, WireButton, ClipperButton, LowerButton, RaiseButton, OptionsButton };
#if DEBUG
            pauseControls = new[] { ResumeButton, LanguageButton, SoundButton, MotionButton, SaveButton, TitleButton, ResetButton };
#else
            ResetButton.Visibility = Visibility.Collapsed;
            pauseControls = new[] { ResumeButton, LanguageButton, SoundButton, MotionButton, SaveButton, TitleButton };
#endif
            InitializePresentation();
            AddHandler(PreviewKeyDownEvent, new KeyEventHandler(OnKeyDown), true);
            AddHandler(PreviewKeyUpEvent, new KeyEventHandler(OnKeyUp), true);
            gamepad.Action += OnAction;
            tick.Tick += Tick;
            Window.Current.VisibilityChanged += VisibilityChanged;
            Window.Current.Activated += LegacyActivated;
            Unloaded += (s,e) => { tick.Stop(); Window.Current.VisibilityChanged-=VisibilityChanged;Window.Current.Activated-=LegacyActivated;gamepad.Dispose();foreach(var sound in sounds.Values)sound.Dispose(); };
        }
        private void LegacyActivated(object sender,WindowActivatedEventArgs e){active=e.WindowActivationState!=CoreWindowActivationState.Deactivated;gamepad.Reset();}
        private async void TitleClick(object sender,RoutedEventArgs e){await SuspendAsync();Window.Current.Content=new CampaignPage();}
        private async void PageLoaded(object sender, RoutedEventArgs e)
        {
            if (ready) return;
            engine = new GameEngine(await saves.LoadAsync());
            ready = true;
            clock.Start();
            tick.Start();
            FocusControl(MakeButton);
            Animate(Dashboard, true);
            Refresh();
        }
        private async void Tick(object sender, object args)
        {
            if (!ready) return;
            double now = clock.Elapsed.TotalSeconds;
            double dt = now - previousTime;
            previousTime = now;
            if (active) gamepad.Poll(now);
            engine.Advance(dt);
            if (now - lastUi >= .1)
            {
                lastUi = now;
                uiUpdates++;
                if (now - sampleTime >= 1) { uiHz = uiUpdates / (now - sampleTime); uiUpdates = 0; sampleTime = now; }
                Refresh();
            }
            if (now - lastSave >= 15 && !saving)
            {
                lastSave = now;
                await SaveAsync();
            }
        }
        private void Refresh()
        {
            if (!ready) return;
            var s = engine.State;
            ClipsText.Text = s.Clips.ToString("N0", Locale);
            FundsText.Text = Money(s.Funds);
            InventoryText.Text = s.Inventory.ToString("N0", Locale);
            WireText.Text = T("Wire  ", "Fil  ") + s.Wire.ToString("N0", Locale);
            RateText.Text = engine.ClipsPerSecond.ToString("0.0", Locale) + T(" clips/s", " /s");
            PriceText.Text = Money(s.Price) + T(" / clip", " / unité");
            DemandText.Text = T("Demand  ", "Demande  ") + engine.Demand.ToString("0.0", Locale) + "%";
            SalesText.Text = T("Sales capacity  ", "Capacité de vente  ") + engine.MarketCapacity.ToString("0.00", Locale) + T(" clips/s", " /s");
            AutoText.Text = s.AutoClippers + T(" AUTOCLIPPERS · +1/s EACH", " MACHINES · +1/s CHACUNE");
            ClipperButton.Content = T("BUY AUTOCLIPPER · ", "ACHETER UNE MACHINE · ") + Money(engine.ClipperCost);
            // Keep unaffordable controls focusable, with clear visual and spoken feedback.
            WireButton.Opacity = s.Funds >= Economy.WireCost ? 1 : .65;
            ClipperButton.Opacity = s.Funds >= engine.ClipperCost ? 1 : .65;
            MakeHintText.Text = s.Wire > 0 ? T("1 wire → 1 paperclip", "1 fil → 1 trombone") : T("Out of wire · buy a new spool", "Plus de fil · achetez une bobine");
            ModeText.Text = paused ? T("PAUSED", "EN PAUSE") : s.Wire == 0 ? T("WIRE REQUIRED", "FIL REQUIS") : T("ONLINE", "EN MARCHE");
            StatusText.Text = clock.Elapsed.TotalSeconds < feedbackUntil ? feedback : SaveStatus();
            if (DiagnosticPanel.Visibility == Visibility.Visible)
                DiagnosticText.Text = T("FACTORY OS · v1.1", "USINE OS · v1.1") + "\nUI " + uiHz.ToString("0.0", Locale) + " Hz\n" +
                    T("Controller: ", "Manette : ") + (gamepad.Connected ? T("connected", "connectée") : T("none", "aucune")) + "\n" + SaveStatus() + "\n" +
                    T("Active time ", "Temps actif ") + TimeSpan.FromSeconds(s.ElapsedSeconds).ToString(@"hh\:mm\:ss");
        }
        private void Message(string text) { feedback = text; feedbackUntil = clock.Elapsed.TotalSeconds + 4; Refresh(); }
        private void Make()
        {
            if (!ready || paused) return;
            if (engine.MakePaperclip()) { Animate(MakeButton); Animate(ClipsText); Play("clip"); Refresh(); }
            else { Play("error"); Message(T("Out of wire. Buy a spool to restart production.", "Plus de fil. Achetez une bobine pour reprendre.")); }
        }
        private void BuyWire()
        {
            if (!ready || paused) return;
            bool bought = engine.BuyWire(); Play(bought ? "purchase" : "error");
            if (bought) Animate(WireText);
            Message(bought ? T("+1,000 wire. Production supplied.", "+1 000 fils. Production approvisionnée.") : T("Wire costs $20.00. Keep selling clips.", "Le fil coûte 20,00 $. Continuez à vendre."));
        }
        private void BuyClipper()
        {
            if (!ready || paused) return;
            bool bought = engine.BuyClipper(); Play(bought ? "purchase" : "error");
            if (bought) Animate(AutoText);
            Message(bought ? T("AutoClipper installed. +1 clip per second.", "Machine installée. +1 trombone par seconde.") : T("Not enough funds for an AutoClipper.", "Fonds insuffisants pour une machine."));
        }
        private void Price(int direction) { if (ready && !paused) { engine.AdjustPrice(direction); Play("move"); Animate(PriceText); Refresh(); } }
        private void OnAction(GameAction action)
        {
            if (!ready) return;
            switch (action)
            {
                case GameAction.Make: if (paused) ActivateSelected(); else Make(); break;
                case GameAction.Activate: ActivateSelected(); break;
                case GameAction.Pause: SetPaused(!paused); break;
                case GameAction.Back: Back(); break;
                case GameAction.Diagnostics: ToggleDiagnostics(); break;
                case GameAction.Previous: MoveFocus(-1); break;
                case GameAction.Next: MoveFocus(1); break;
                case GameAction.Left: MoveHorizontal(-1); break;
                case GameAction.Right: MoveHorizontal(1); break;
            }
        }
        private void MoveFocus(int direction)
        {
            var focused = gamepad.Connected ? selectedControl : FocusManager.GetFocusedElement() as Button;
            var controls = paused ? pauseControls : (focused == LowerButton || focused == RaiseButton || focused == OptionsButton)
                ? new[] { OptionsButton, LowerButton, RaiseButton } : new[] { MakeButton, WireButton, ClipperButton };
            int index = Array.IndexOf(controls, focused);
            int next = Math.Max(0, Math.Min(controls.Length - 1, index + direction));
            if (controls[next] != focused) FocusControl(controls[next]);
        }

        private async void ActivateSelected()
        {
            var focused = gamepad.Connected ? selectedControl : FocusManager.GetFocusedElement();
            if (paused)
            {
                if (focused == SaveButton) { await SaveAsync(); PauseStatusText.Text = SaveStatus(); }
                else if (focused == ResetButton) await ResetAsync();
                else if (focused == TitleButton) TitleClick(null,null);
                else if (focused == LanguageButton) LanguageClick(null, null);
                else if (focused == SoundButton) SoundClick(null, null);
                else if (focused == MotionButton) MotionClick(null, null);
                else SetPaused(false);
            }
            else if (focused == WireButton) BuyWire();
            else if (focused == ClipperButton) BuyClipper();
            else if (focused == LowerButton) Price(-1);
            else if (focused == RaiseButton) Price(1);
            else if (focused == OptionsButton) SetPaused(true);
            else Make();
        }
        private static bool IsGamepad(VirtualKey key) => (int)key >= 195 && (int)key <= 218;
        private void OnKeyUp(object sender, KeyRoutedEventArgs e) { if (IsGamepad(e.Key) || e.Key == VirtualKey.Space) e.Handled = true; }
        private void OnKeyDown(object sender, KeyRoutedEventArgs e)
        {
            if (IsGamepad(e.Key)) { e.Handled = true; return; }
            if (!ready) return;
            // Xbox can synthesize ordinary arrow keys as well as Gamepad virtual keys.
            // They must never navigate in parallel with Windows.Gaming.Input polling.
            if (gamepad.Connected && (e.Key == VirtualKey.Up || e.Key == VirtualKey.Down || e.Key == VirtualKey.Left || e.Key == VirtualKey.Right))
            { e.Handled = true; return; }
            switch (e.Key)
            {
                case VirtualKey.Space: e.Handled = true; if (!e.KeyStatus.WasKeyDown && !paused) Make(); break;
                case VirtualKey.Escape: e.Handled = true; if (!e.KeyStatus.WasKeyDown) SetPaused(!paused); break;
                case VirtualKey.F3: e.Handled = true; if (!e.KeyStatus.WasKeyDown) ToggleDiagnostics(); break;
                case VirtualKey.Left: e.Handled = true; if (!e.KeyStatus.WasKeyDown) MoveHorizontal(-1); break;
                case VirtualKey.Right: e.Handled = true; if (!e.KeyStatus.WasKeyDown) MoveHorizontal(1); break;
                case VirtualKey.Up: e.Handled = true; if (!e.KeyStatus.WasKeyDown) MoveFocus(-1); break;
                case VirtualKey.Down: e.Handled = true; if (!e.KeyStatus.WasKeyDown) MoveFocus(1); break;
            }
        }
        public void Back() { if (paused) SetPaused(false); else if (DiagnosticPanel.Visibility == Visibility.Visible) ToggleDiagnostics(); else FocusControl(MakeButton); }
        private void ToggleDiagnostics() { DiagnosticPanel.Visibility = DiagnosticPanel.Visibility == Visibility.Visible ? Visibility.Collapsed : Visibility.Visible; Refresh(); }
        private void SetPaused(bool value)
        {
            if (!ready) return;
            paused = value;
            engine.Paused = value;
#if DEBUG
            resetArmed = false;
#endif
            ResetButton.Content = T("RESET SAVE · DEVELOPMENT", "EFFACER LA PARTIE · DÉVELOPPEMENT");
            PauseStatusText.Text = T("A / X / Enter Select    B / Escape Back", "A / X / Entrée Choisir    B / Échap Retour");
            PausePanel.Visibility = value ? Visibility.Visible : Visibility.Collapsed;
            foreach (var control in playControls) control.IsTabStop = !value;
            if (value) { FocusControl(ResumeButton); Animate(PausePanel, true); } else FocusControl(MakeButton);
            Play("menu");
            Refresh();
        }
        private async Task ResetAsync()
        {
#if DEBUG
            if (!resetArmed) { resetArmed = true; ResetButton.Content = T("CONFIRM RESET", "CONFIRMER LA SUPPRESSION"); PauseStatusText.Text = T("Press again to replace this save. B cancels.", "Appuyez encore pour effacer. B annule."); return; }
            engine = new GameEngine { Paused = true };
            resetArmed = false;
            await SaveAsync();
            ResetButton.Content = T("RESET SAVE · DEVELOPMENT", "EFFACER LA PARTIE · DÉVELOPPEMENT");
            PauseStatusText.Text = SaveStatus();
            Refresh();
#else
            await Task.CompletedTask;
#endif
        }
        private async Task SaveAsync()
        {
            saving = true;
            try { await saves.SaveAsync(engine.State); }
            finally { saving = false; }
        }
        public async Task SuspendAsync()
        {
            tick.Stop();
            foreach (var player in sounds.Values) player.Pause();
            gamepad.Reset();
            if (ready) await SaveAsync();
        }
        public void Resume()
        {
            if (!ready || !visible) return;
            previousTime = lastUi = clock.Elapsed.TotalSeconds;
            gamepad.Reset();
            tick.Start();
        }
        private async void VisibilityChanged(object sender, VisibilityChangedEventArgs e)
        {
            visible = e.Visible;
            if (visible) Resume(); else await SuspendAsync();
        }
        private void MakeClick(object sender, RoutedEventArgs e) => Make();
        private void WireClick(object sender, RoutedEventArgs e) => BuyWire();
        private void ClipperClick(object sender, RoutedEventArgs e) => BuyClipper();
        private void LowerClick(object sender, RoutedEventArgs e) => Price(-1);
        private void RaiseClick(object sender, RoutedEventArgs e) => Price(1);
        private void OptionsClick(object sender, RoutedEventArgs e) => SetPaused(true);
        private void ResumeClick(object sender, RoutedEventArgs e) => SetPaused(false);
        private async void SaveClick(object sender, RoutedEventArgs e) { await SaveAsync(); PauseStatusText.Text = SaveStatus(); }
        private async void ResetClick(object sender, RoutedEventArgs e) => await ResetAsync();
    }
}
