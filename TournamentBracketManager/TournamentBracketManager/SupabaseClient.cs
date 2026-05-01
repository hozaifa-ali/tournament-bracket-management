using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Supabase;

namespace TournamentBracketManager
{
    public static class SupabaseClientProvider
    {
        private static Supabase.Client? _client;
        private static readonly System.Threading.SemaphoreSlim _semaphore = new System.Threading.SemaphoreSlim(1, 1);

        public static async Task<Supabase.Client> GetClientAsync()
        {
            if (_client != null) return _client;

            await _semaphore.WaitAsync();
            try
            {
                if (_client != null) return _client;

            // Read keys from appsettings.json (not hardcoded in code)
            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            string url = config["Supabase:Url"] ?? "";
            string key = config["Supabase:AnonKey"] ?? "";

            var options = new SupabaseOptions
            {
                AutoRefreshToken = true,
                AutoConnectRealtime = false
            };

            _client = new Supabase.Client(url, key, options);
            await _client.InitializeAsync();
            return _client;
        }
        finally
        {
            _semaphore.Release();
        }
    }
    }
}
