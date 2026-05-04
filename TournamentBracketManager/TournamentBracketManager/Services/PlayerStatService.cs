using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TournamentBracketManager.Models;

namespace TournamentBracketManager.Services
{
    public class PlayerStatService
    {
        public async Task<List<PlayerStat>> GetByFixtureAsync(string fixtureId)
        {
            var client = await SupabaseClientProvider.GetClientAsync();
            var response = await client.From<PlayerStat>()
                .Filter("fixture_id", Supabase.Postgrest.Constants.Operator.Equals, fixtureId)
                .Get();
            return response?.Models ?? new List<PlayerStat>();
        }

        public async Task UpsertAsync(PlayerStat stat)
        {
            var client = await SupabaseClientProvider.GetClientAsync();
            
            // Try to find existing stat for this player and fixture
            var response = await client.From<PlayerStat>()
                .Filter("fixture_id", Supabase.Postgrest.Constants.Operator.Equals, stat.FixtureId!)
                .Filter("player_id", Supabase.Postgrest.Constants.Operator.Equals, stat.PlayerId!)
                .Get();

            if (response?.Models != null && response.Models.Count > 0)
            {
                // Update existing
                var existing = response.Models[0];
                stat.Id = existing.Id;
                await stat.Update<PlayerStat>();
            }
            else
            {
                // Insert new
                await client.From<PlayerStat>().Insert(stat);
            }
        }
    }
}
