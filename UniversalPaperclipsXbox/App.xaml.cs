using Windows.ApplicationModel;
using Windows.ApplicationModel.Activation;
using Windows.UI.Core;
using Windows.UI.ViewManagement;
using Windows.UI.Xaml;

namespace UniversalPaperclipsXbox
{
    sealed partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            UnhandledException += (sender, args) =>
            {
                try
                {
                    System.IO.File.WriteAllText(System.IO.Path.Combine(Windows.Storage.ApplicationData.Current.LocalFolder.Path,
                        "last-error.txt"), System.DateTime.UtcNow.ToString("o") + " " + Package.Current.Id.FullName + "\n" + args.Exception.ToString() + "\n" + args.Message);
                }
                catch { /* Preserve the original failure if diagnostics cannot be written. */ }
            };
            RequiresPointerMode = ApplicationRequiresPointerMode.WhenRequested;
            Suspending += OnSuspending;
            Resuming += (s, e) => { TraceLifecycle("resuming"); (Window.Current.Content as MainPage)?.Resume(); (Window.Current.Content as CampaignPage)?.Resume(); };
        }
        [System.Diagnostics.Conditional("DEBUG"), System.Diagnostics.Conditional("ASCENT_VALIDATION")]
        private static void TraceLifecycle(string message)
        {
            try
            {
                var path = System.IO.Path.Combine(Windows.Storage.ApplicationData.Current.LocalFolder.Path, "ascent-lifecycle.txt");
                var lines = new System.Collections.Generic.List<string>();
                if (System.IO.File.Exists(path)) lines.AddRange(System.IO.File.ReadAllLines(path));
                lines.Add(System.DateTime.UtcNow.ToString("o") + " " + Package.Current.Id.FullName + " " + message);
                if (lines.Count > 32) lines.RemoveRange(0, lines.Count - 32);
                System.IO.File.WriteAllLines(path, lines);
            }
            catch { /* Diagnostic failure must not change lifecycle behavior. */ }
        }
        protected override void OnLaunched(LaunchActivatedEventArgs e)
        {
            TraceLifecycle("launched previous=" + e.PreviousExecutionState);
            ApplicationView.GetForCurrentView().SetPreferredMinSize(new Windows.Foundation.Size(800, 450));
            ApplicationView.GetForCurrentView().SetDesiredBoundsMode(ApplicationViewBoundsMode.UseVisible);
            if (Window.Current.Content == null) Window.Current.Content = new CampaignPage();
            Window.Current.Activate();
            SystemNavigationManager.GetForCurrentView().BackRequested += (s, args) =>
            {
                args.Handled = true;
                (Window.Current.Content as MainPage)?.Back();
                (Window.Current.Content as CampaignPage)?.Back();
            };
        }
        private async void OnSuspending(object sender, SuspendingEventArgs e)
        {
            var deferral = e.SuspendingOperation.GetDeferral();
            TraceLifecycle("suspending");
            try { if (Window.Current.Content is MainPage page) await page.SuspendAsync(); if(Window.Current.Content is CampaignPage campaign) await campaign.SuspendAsync(); }
            finally { TraceLifecycle("suspend deferral completed"); deferral.Complete(); }
        }
    }
}
