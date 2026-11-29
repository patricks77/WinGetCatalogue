using Microsoft.UI.Xaml;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

// Hosts the catalogue page in the application window.
namespace WinGetCatalogue
{
    /// <summary>
    /// The application window. This hosts a Frame that displays pages. Add your
    /// UI and logic to MainPage.xaml / MainPage.xaml.cs instead of here so you
    /// can use Page features such as navigation events and the Loaded lifecycle.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            ExtendsContentIntoTitleBar = true;
            SetTitleBar(AppTitleBar);

            // Resolve the icon from the installation directory, regardless of how the app was started.
            AppWindow.SetIcon(Path.Combine(AppContext.BaseDirectory, "Assets", "AppIcon.ico"));

            // Navigate the root frame to the main page on startup.
            ShowCatalogue();
            Activated += async (_, args) =>
            {
                if (args.WindowActivationState != WindowActivationState.Deactivated &&
                    RootFrame.Content is MainPage page)
                    await page.OnWindowActivatedAsync();
            };
        }

        internal void ShowCatalogue()
        {
            RootFrame.Navigate(typeof(MainPage));
            RootFrame.BackStack.Clear();
        }
    }
}
