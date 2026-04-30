using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TournamentBracketManager.Models;

namespace TournamentBracketManager.Services
{
    public class PlayerService
    {
        public async Task<List<Player>> GetByTeamAsync(string teamId)
        {
            var client = await SupabaseClientProvider.GetClientAsync();
            var response = await client.From<Player>()
                .Filter("team_id", Supabase.Postgrest.Constants.Operator.Equals, teamId)
                .Get();
            return response?.Models ?? new List<Player>();
        }

        public async Task CreateAsync(Player player)
        {
            var client = await SupabaseClientProvider.GetClientAsync();
            await client.From<Player>().Insert(player);
        }

        public async Task DeleteAsync(string id)
        {
            var client = await SupabaseClientProvider.GetClientAsync();
            await client.From<Player>()
                .Filter("id", Supabase.Postgrest.Constants.Operator.Equals, id)
                .Delete();
        }
    }
}
