using Serilog;

namespace TournamentBracketManager.Helpers
{
    /// <summary>
    /// Central logger for the application.
    /// Writes to: bin/x64/Debug/.../logs/app-.log (rolling daily files)
    /// </summary>
    public static class AppLogger
    {
        public static ILogger Log { get; private set; } = Serilog.Log.Logger;

        public static void Initialize()
        {
            string logDir;
            try
            {
                // MSIX packaged apps have a writable local folder
                logDir = System.IO.Path.Combine(Windows.Storage.ApplicationData.Current.LocalFolder.Path, "logs");
            }
            catch
            {
                // Fallback for unpackaged apps
                logDir = System.IO.Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData), "TournamentBracketManager", "logs");
            }

            string logFile = System.IO.Path.Combine(logDir, "app-.log");

            Serilog.Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.File(
                    path: logFile,
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 7,
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level:u3}] {Message:lj}{NewLine}{Exception}"
                )
                .CreateLogger();

            Log = Serilog.Log.Logger;
            Log.Information("=== Tournament Bracket Manager started ===");
        }

        public static void Close()
        {
            Log.Information("=== Tournament Bracket Manager shutting down ===");
            Serilog.Log.CloseAndFlush();
        }
    }
}
