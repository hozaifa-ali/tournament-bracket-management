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
            // Initialize file logger before anything else
            AppLogger.Initialize();

            InitializeComponent();
        }

        protected override void OnLaunched(LaunchActivatedEventArgs args)
        {
            // Catch all unhandled exceptions to prevent silent crashes
            this.UnhandledException += (sender, e) =>
            {
                AppLogger.Log.Fatal(e.Exception, "UNHANDLED EXCEPTION: {Message}", e.Message);
                Serilog.Log.CloseAndFlush();
                e.Handled = true; // Prevents immediate termination so the log can flush
            };

            AppLogger.Log.Information("Main window launching");

            try
            {
                CurrentWindow = new MainWindow();
                CurrentWindow.Activate();
            }
            catch (Exception ex)
            {
                AppLogger.Log.Fatal(ex, "Failed to create/activate MainWindow");
                Serilog.Log.CloseAndFlush();
                throw;
            }
        }
    }
}
