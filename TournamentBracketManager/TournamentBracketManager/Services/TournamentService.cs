using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TournamentBracketManager.Models;

namespace TournamentBracketManager.Services
{
    public class TournamentService
    {
        public async Task<List<Tournament>> GetAllAsync()
        {
            var client = await SupabaseClientProvider.GetClientAsync();
            var response = await client.From<Tournament>().Get();
            return response?.Models ?? new List<Tournament>();
        }

        public async Task<Tournament?> GetByIdAsync(string id)
        {
            var client = await SupabaseClientProvider.GetClientAsync();
            var response = await client.From<Tournament>()
                .Filter("id", Supabase.Postgrest.Constants.Operator.Equals, id)
                .Get();

            if (response?.Models != null)
            {
                foreach (var t in response.Models)
                {
                    return t;
                }
            }
            return null;
        }

        public async Task CreateAsync(Tournament tournament)
        {
            var client = await SupabaseClientProvider.GetClientAsync();
            await client.From<Tournament>().Insert(tournament);
        }

        public async Task UpdateStatusAsync(string id, string status)
        {
            var client = await SupabaseClientProvider.GetClientAsync();
            var response = await client.From<Tournament>()
                .Filter("id", Supabase.Postgrest.Constants.Operator.Equals, id)
                .Get();

            if (response?.Models != null)
            {
                foreach (var t in response.Models)
                {
                    t.Status = status;
                    await t.Update<Tournament>();
                }
            }
        }

        public async Task DeleteAsync(string id)
        {
            var client = await SupabaseClientProvider.GetClientAsync();
            await client.From<Tournament>()
                .Filter("id", Supabase.Postgrest.Constants.Operator.Equals, id)
                .Delete();
        }
    }
}
