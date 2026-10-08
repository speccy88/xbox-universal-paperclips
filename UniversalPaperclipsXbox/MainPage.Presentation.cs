using System;
using System.Globalization;
using Windows.Storage;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Media.Animation;
using Windows.Media.Core;
using Windows.Media.Playback;

namespace UniversalPaperclipsXbox
{
    public sealed partial class MainPage
    {
        private Button selectedControl;
        private bool french, soundOn = true, motionOn = true, movingFocus;
        private readonly System.Collections.Generic.Dictionary<string, MediaPlayer> sounds = new System.Collections.Generic.Dictionary<string, MediaPlayer>();
        private readonly System.Collections.Generic.Dictionary<UIElement, Storyboard> animations = new System.Collections.Generic.Dictionary<UIElement, Storyboard>();
        private CultureInfo Locale => CultureInfo.GetCultureInfo(french ? "fr-CA" : "en-US");
        private string T(string en, string fr) => french ? fr : en;
        private string Money(decimal value) => value.ToString("C2", Locale);
        private void InitializePresentation()
        {
            var settings = ApplicationData.Current.LocalSettings.Values;
            french = settings.ContainsKey("Language") && (string)settings["Language"] == "fr";
            soundOn = !settings.ContainsKey("Sound") || (bool)settings["Sound"];
            motionOn = !settings.ContainsKey("Motion") || (bool)settings["Motion"];
            foreach (string name in new[] { "clip", "move", "purchase", "error", "menu" })
            {
                var player = new MediaPlayer { AudioCategory = MediaPlayerAudioCategory.GameEffects, Volume = .28 };
                player.CommandManager.IsEnabled = false;
                player.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///Assets/" + name + ".wav"));
                sounds.Add(name, player);
            }
            // Xbox XY navigation runs independently of routed keys. Cancel its focus changes;
            // our polled controller is the sole navigation owner.
            GettingFocus += (sender, args) =>
            {
                if (gamepad.Connected && !movingFocus &&
                    (args.InputDevice == FocusInputDeviceKind.GameController || args.InputDevice == FocusInputDeviceKind.Keyboard)) args.Cancel = true;
            };
            ApplyLanguage();
        }
        private void ApplyLanguage()
        {
            TaglineText.Text = T("Factory 1.2 / Universal Paperclips", "Usine 1.2 / Universal Paperclips");
            ClipsLabel.Text = T("TOTAL CLIPS", "TROMBONES PRODUITS");
            FundsLabel.Text = T("AVAILABLE FUNDS", "FONDS DISPONIBLES");
            InventoryLabel.Text = T("UNSOLD INVENTORY", "STOCK INVENDU");
            MakeKeyText.Text = T("A / SPACE", "A / ESPACE");
            MakeLabel.Text = T("MAKE PAPERCLIP", "CRÉER UN TROMBONE");
            Windows.UI.Xaml.Automation.AutomationProperties.SetName(MakeButton, MakeLabel.Text);
            ProductionLabel.Text = T("01 / PRODUCTION", "01 / PRODUCTION");
            MarketLabel.Text = T("02 / MARKET", "02 / MARCHÉ");
            WireButton.Content = T("BUY WIRE", "ACHETER DU FIL") + " · " + Money(Game.Economy.WireCost);
            LowerButton.Content = T("− LOWER 1¢", "− BAISSER 1¢");
            RaiseButton.Content = T("+ RAISE 1¢", "+ HAUSSER 1¢");
            OptionsButton.Content = "Options";
            PauseTitle.Text = T("OPTIONS / FACTORY PAUSED", "OPTIONS / USINE EN PAUSE");
            PauseDescription.Text = T("Take a breath. Your factory will wait.", "Prenez une pause. Votre usine vous attend.");
            ResumeButton.Content = T("RESUME", "REPRENDRE");
            SaveButton.Content = T("SAVE NOW", "SAUVEGARDER");
            TitleButton.Content = T("RETURN TO TITLE", "RETOUR AU TITRE");
            LanguageButton.Content = "LANGUAGE / LANGUE : " + (french ? "FRANÇAIS" : "ENGLISH");
            SoundButton.Content = T("SOUND : ", "SON : ") + (soundOn ? T("ON", "ACTIVÉ") : T("OFF", "DÉSACTIVÉ"));
            MotionButton.Content = T("ANIMATIONS : ", "ANIMATIONS : ") + (motionOn ? T("ON", "ACTIVÉES") : T("OFF", "DÉSACTIVÉES"));
            ResetButton.Content = T("RESET SAVE · DEVELOPMENT", "EFFACER LA PARTIE · DÉVELOPPEMENT");
            PauseStatusText.Text = T("A / X / Enter Select    B / Escape Back", "A / X / Entrée Choisir    B / Échap Retour");
            ControlsText.Text = T("A Make  ·  D-pad / Stick Navigate  ·  X Select  ·  Menu Options  ·  View Stats",
                "A Créer · Croix / Stick Naviguer · X Choisir · Menu Options · View Stats");
            feedbackUntil = 0;
            Refresh();
        }
        private string SaveStatus()
        {
            string status = saves.Status;
            if (!french) return status;
            if (status.StartsWith("Saved ")) return "Sauvegardé à " + status.Substring(6);
            if (status.StartsWith("Save failed")) return "Échec de sauvegarde";
            if (status == "Save restored") return "Partie restaurée";
            if (status == "Recovered backup save") return "Copie de secours restaurée";
            if (status.StartsWith("Save unreadable")) return "Sauvegarde illisible ; nouvelle partie";
            if (status.StartsWith("New session")) return "Nouvelle partie · sauvegarde auto toutes les 15 s";
            return "Pas encore sauvegardé";
        }
        private void StoreOptions()
        {
#if DEBUG
            resetArmed = false;
#endif
            var settings = ApplicationData.Current.LocalSettings.Values;
            settings["Language"] = french ? "fr" : "en";
            settings["Sound"] = soundOn;
            settings["Motion"] = motionOn;
            ApplyLanguage();
        }
        private void LanguageClick(object sender, RoutedEventArgs e) { french = !french; StoreOptions(); Play("menu"); }
        private void SoundClick(object sender, RoutedEventArgs e)
        {
            soundOn = !soundOn;
            if (!soundOn) foreach (var player in sounds.Values) player.Pause();
            StoreOptions(); Play("menu");
        }
        private void MotionClick(object sender, RoutedEventArgs e)
        {
            motionOn = !motionOn;
            if (!motionOn) { foreach (var animation in animations.Values) animation.Stop(); animations.Clear(); }
            StoreOptions();
        }
        private void Play(string name)
        {
            if (!soundOn || !visible || !active) return;
            var player = sounds[name];
            player.PlaybackSession.Position = TimeSpan.Zero;
            player.Play();
        }
        private void Animate(UIElement element, bool entrance = false)
        {
            if (!motionOn) return;
            if (animations.TryGetValue(element, out var old)) old.Stop();
            var transform = new TranslateTransform();
            element.RenderTransform = transform;
            var storyboard = new Storyboard();
            var movement = new DoubleAnimation { From = entrance ? 18 : 4, To = 0,
                Duration = TimeSpan.FromMilliseconds(entrance ? 280 : 160),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } };
            Storyboard.SetTarget(movement, transform); Storyboard.SetTargetProperty(movement, "Y");
            storyboard.Children.Add(movement);
            animations[element] = storyboard;
            storyboard.Completed += (s, e) => { if (animations.TryGetValue(element, out var current) && current == storyboard) animations.Remove(element); };
            storyboard.Begin();
        }
        private void FocusControl(Button button)
        {
            selectedControl = button;
            movingFocus = true;
            try { button.Focus(FocusState.Keyboard); }
            finally { movingFocus = false; }
            Animate(button); Play("move");
        }
        private void MoveHorizontal(int direction)
        {
            if (paused) { MoveFocus(direction); return; }
            var selected = gamepad.Connected ? selectedControl : FocusManager.GetFocusedElement();
            Button target;
            if (direction > 0) target = selected == WireButton ? LowerButton : selected == ClipperButton || selected == LowerButton ? RaiseButton : OptionsButton;
            else target = selected == RaiseButton ? LowerButton : selected == LowerButton ? WireButton : selected == OptionsButton ? MakeButton : WireButton;
            FocusControl(target);
        }
    }
}
