using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Windowing;
using TournamentBracketManager.Helpers;
using TournamentBracketManager.Views;

namespace TournamentBracketManager
{
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Extend content into title bar for immersive look
            ExtendsContentIntoTitleBar = true;

            // Set the window icon from Assets\AppIcon.ico
            var hWnd = WinRT.Interop.WindowNative.GetWindowHandle(this);
            var windowId = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(hWnd);
            var appWindow = AppWindow.GetFromWindowId(windowId);
            appWindow.SetIcon("Assets\\AppIcon.ico");

            // Start on the login page
            LoginFrame.Navigate(typeof(LoginPage));
        }

        // Called from LoginPage after successful login
        public void ShowNavigation()
        {
            LoginFrame.Visibility = Visibility.Collapsed;
            NavView.Visibility = Visibility.Visible;
            ContentFrame.Navigate(typeof(DashboardPage));
        }

        // Called on logout
        public void HideNavigation()
        {
            NavView.Visibility = Visibility.Collapsed;
            LoginFrame.Visibility = Visibility.Visible;
            LoginFrame.Navigate(typeof(LoginPage));
        }

        private void NavView_SelectionChanged(NavigationView sender,
            NavigationViewSelectionChangedEventArgs args)
        {
            var item = args.SelectedItem as NavigationViewItem;
            if (item == null) return;

            string tag = item.Tag.ToString() ?? "";

            if (tag == "Logout")
            {
                AppLogger.Log.Information("User logged out");
                SessionManager.Logout();
                HideNavigation();
                return;
            }

            if (tag == "DashboardPage")  ContentFrame.Navigate(typeof(DashboardPage));
            if (tag == "TournamentsPage") ContentFrame.Navigate(typeof(TournamentsPage));
            if (tag == "TeamsPage")      ContentFrame.Navigate(typeof(TeamsPage));
            if (tag == "PlayersPage")    ContentFrame.Navigate(typeof(PlayersPage));
            if (tag == "FixturesPage")   ContentFrame.Navigate(typeof(FixturesPage));
            if (tag == "StandingsPage")  ContentFrame.Navigate(typeof(StandingsPage));
            if (tag == "LeaderboardPage") ContentFrame.Navigate(typeof(LeaderboardPage));
            if (tag == "BracketPage")    ContentFrame.Navigate(typeof(BracketPage));
        }
    }
}
