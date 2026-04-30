using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TournamentBracketManager.Models;

namespace TournamentBracketManager.Services
{
    public class StandingService
    {
        public async Task<List<Standing>> GetByTournamentAsync(string tournamentId)
        {
            var client = await SupabaseClientProvider.GetClientAsync();
            var response = await client.From<Standing>()
                .Filter("tournament_id", Supabase.Postgrest.Constants.Operator.Equals, tournamentId)
                .Order("points", Supabase.Postgrest.Constants.Ordering.Descending)
                .Get();
            return response?.Models ?? new List<Standing>();
        }
    }
}
