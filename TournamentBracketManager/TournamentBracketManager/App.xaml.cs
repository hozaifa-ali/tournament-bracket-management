using Microsoft.UI.Xaml;
using System;
using TournamentBracketManager.Helpers;

namespace TournamentBracketManager
{
    public partial class App : Application
    {
        public static MainWindow? CurrentWindow { get; private set; }

        public App()
        {
            InitializeComponent();
        }

        protected override void OnLaunched(LaunchActivatedEventArgs args)
        {
            // Restore logging for production
            AppLogger.Initialize();

            try
            {
                CurrentWindow = new MainWindow();
                CurrentWindow.Activate();
            }
            catch (Exception)
            {
                // Last resort fallback
                throw;
            }
        }
    }
}
