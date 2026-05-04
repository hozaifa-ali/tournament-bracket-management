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
            
            // For unpackaged apps, ApplicationData.Current throws an exception.
            // We use the local app data folder directly to avoid unnecessary WinRT calls during startup.
            logDir = System.IO.Path.Combine(
                System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData), 
                "TournamentBracketManager", 
                "logs");

            if (!System.IO.Directory.Exists(logDir))
            {
                System.IO.Directory.CreateDirectory(logDir);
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
