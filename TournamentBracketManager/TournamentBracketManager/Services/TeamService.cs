using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TournamentBracketManager.Models;

namespace TournamentBracketManager.Services
{
    public class TeamService
    {
        public async Task<List<Team>> GetByTournamentAsync(string tournamentId)
        {
            var client = await SupabaseClientProvider.GetClientAsync();
            var response = await client.From<Team>()
                .Filter("tournament_id", Supabase.Postgrest.Constants.Operator.Equals, tournamentId)
                .Get();
            return response?.Models ?? new List<Team>();
        }

        public async Task CreateAsync(Team team)
        {
            var client = await SupabaseClientProvider.GetClientAsync();
            await client.From<Team>().Insert(team);
        }

        public async Task DeleteAsync(string id)
        {
            var client = await SupabaseClientProvider.GetClientAsync();
            await client.From<Team>()
                .Filter("id", Supabase.Postgrest.Constants.Operator.Equals, id)
                .Delete();
        }
    }
}
