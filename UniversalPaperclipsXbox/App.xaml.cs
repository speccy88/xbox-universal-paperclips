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
                        "last-error.txt"), args.Exception.ToString() + "\n" + args.Message);
                }
                catch { /* Preserve the original failure if diagnostics cannot be written. */ }
            };
            RequiresPointerMode = ApplicationRequiresPointerMode.WhenRequested;
            Suspending += OnSuspending;
            Resuming += (s, e) => (Window.Current.Content as MainPage)?.Resume();
        }
        protected override void OnLaunched(LaunchActivatedEventArgs e)
        {
            ApplicationView.GetForCurrentView().SetPreferredMinSize(new Windows.Foundation.Size(800, 450));
            ApplicationView.GetForCurrentView().SetDesiredBoundsMode(ApplicationViewBoundsMode.UseVisible);
            if (Window.Current.Content == null) Window.Current.Content = new MainPage();
            Window.Current.Activate();
            SystemNavigationManager.GetForCurrentView().BackRequested += (s, args) =>
            {
                args.Handled = true;
                (Window.Current.Content as MainPage)?.Back();
            };
        }
        private async void OnSuspending(object sender, SuspendingEventArgs e)
        {
            var deferral = e.SuspendingOperation.GetDeferral();
            try { if (Window.Current.Content is MainPage page) await page.SuspendAsync(); }
            finally { deferral.Complete(); }
        }
    }
}
