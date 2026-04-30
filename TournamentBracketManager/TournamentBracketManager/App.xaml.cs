using Microsoft.UI.Xaml;
using TournamentBracketManager.Helpers;

namespace TournamentBracketManager
{
    public partial class App : Application
    {
        public static MainWindow? CurrentWindow { get; private set; }

        public App()
        {
            // Initialize file logger before anything else
            AppLogger.Initialize();

            InitializeComponent();
        }

        protected override void OnLaunched(LaunchActivatedEventArgs args)
        {
            AppLogger.Log.Information("Main window launching");
            CurrentWindow = new MainWindow();
            CurrentWindow.Activate();
        }
    }
}
