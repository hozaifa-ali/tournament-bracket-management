using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TournamentBracketManager.Models;

namespace TournamentBracketManager.Services
{
    public class FixtureService
    {
        public async Task<List<Fixture>> GetByTournamentAsync(string tournamentId)
        {
            var client = await SupabaseClientProvider.GetClientAsync();
            var response = await client.From<Fixture>()
                .Filter("tournament_id", Supabase.Postgrest.Constants.Operator.Equals, tournamentId)
                .Order("round_number", Supabase.Postgrest.Constants.Ordering.Ascending)
                .Get();
            return response?.Models ?? new List<Fixture>();
        }

        public async Task CreateAsync(Fixture fixture)
        {
            var client = await SupabaseClientProvider.GetClientAsync();
            await client.From<Fixture>().Insert(fixture);
        }

        public async Task UpdateStatusAsync(string id, string status)
        {
            var client = await SupabaseClientProvider.GetClientAsync();
            var response = await client.From<Fixture>()
                .Filter("id", Supabase.Postgrest.Constants.Operator.Equals, id)
                .Get();

            if (response?.Models != null)
            {
                foreach (var f in response.Models)
                {
                    f.Status = status;
                    await f.Update<Fixture>();
                }
            }
        }

        public async Task<List<Fixture>> GetUpcomingAsync(int limit = 5)
        {
            var client = await SupabaseClientProvider.GetClientAsync();
            var response = await client.From<Fixture>()
                .Filter("status", Supabase.Postgrest.Constants.Operator.Equals, "Scheduled")
                .Order("match_date", Supabase.Postgrest.Constants.Ordering.Ascending)
                .Limit(limit)
                .Get();
            return response?.Models ?? new List<Fixture>();
        }
    }
}
