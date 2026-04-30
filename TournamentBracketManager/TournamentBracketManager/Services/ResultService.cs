using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TournamentBracketManager.Models;

namespace TournamentBracketManager.Services
{
    public class ResultService
    {
        public async Task InsertAsync(Result result)
        {
            var client = await SupabaseClientProvider.GetClientAsync();
            await client.From<Result>().Insert(result);
            // DB trigger auto-updates standings and marks fixture as Completed
        }

        public async Task UpdateAsync(Result result)
        {
            var client = await SupabaseClientProvider.GetClientAsync();
            await result.Update<Result>();
        }

        public async Task<Result?> GetByFixtureAsync(string fixtureId)
        {
            var client = await SupabaseClientProvider.GetClientAsync();
            var response = await client.From<Result>()
                .Filter("fixture_id", Supabase.Postgrest.Constants.Operator.Equals, fixtureId)
                .Get();

            if (response?.Models != null)
            {
                foreach (var r in response.Models)
                {
                    return r;
                }
            }
            return null;
        }

        public async Task<List<Result>> GetRecentAsync(int limit = 5)
        {
            var client = await SupabaseClientProvider.GetClientAsync();
            var response = await client.From<Result>()
                .Order("created_at", Supabase.Postgrest.Constants.Ordering.Descending)
                .Limit(limit)
                .Get();
            return response?.Models ?? new List<Result>();
        }

        public async Task FlagDisputeAsync(string resultId)
        {
            var client = await SupabaseClientProvider.GetClientAsync();
            var response = await client.From<Result>()
                .Filter("id", Supabase.Postgrest.Constants.Operator.Equals, resultId)
                .Get();

            if (response?.Models != null)
            {
                foreach (var r in response.Models)
                {
                    r.IsDisputed = true;
                    await r.Update<Result>();
                }
            }
        }
    }
}
