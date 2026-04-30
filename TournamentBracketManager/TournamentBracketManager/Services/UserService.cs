using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TournamentBracketManager.Helpers;
using TournamentBracketManager.Models;

namespace TournamentBracketManager.Services
{
    public class UserService
    {
        public async Task<AppUser?> LoginAsync(string username, string password)
        {
            try
            {
                var client = await SupabaseClientProvider.GetClientAsync();
                var response = await client.From<AppUser>()
                    .Filter("username", Supabase.Postgrest.Constants.Operator.Equals, username)
                    .Get();

                if (response?.Models == null) return null;

                foreach (var user in response.Models)
                {
                    if (user.Password == password)
                    {
                        return user;
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                AppLogger.Log.Error(ex, "UserService.LoginAsync failed for username: {Username}", username);
                throw;
            }
        }

        public async Task<List<AppUser>> GetAllAsync()
        {
            try
            {
                var client = await SupabaseClientProvider.GetClientAsync();
                var response = await client.From<AppUser>().Get();
                return response?.Models ?? new List<AppUser>();
            }
            catch (Exception ex)
            {
                AppLogger.Log.Error(ex, "UserService.GetAllAsync failed");
                throw;
            }
        }
    }
}
