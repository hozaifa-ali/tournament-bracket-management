using System;
using System.Collections.Generic;
using TournamentBracketManager.Models;

namespace TournamentBracketManager.Helpers
{
    public static class FormatHelper
    {
        // Single Elimination — pairs teams by seed, handles odd-team byes
        public static List<Fixture> GenerateSingleElimination(string tournamentId, List<Team> teams, DateTimeOffset startDate, int daysInterval)
        {
            var fixtures = new List<Fixture>();
            DateTimeOffset currentDate = startDate;

            // Sort by seed_rank ascending using simple bubble sort (no LINQ)
            for (int a = 0; a < teams.Count - 1; a++)
            {
                for (int b = a + 1; b < teams.Count; b++)
                {
                    if (teams[b].SeedRank < teams[a].SeedRank)
                    {
                        Team temp = teams[a];
                        teams[a] = teams[b];
                        teams[b] = temp;
                    }
                }
            }

            int round = 1;
            int i = 0;

            while (i < teams.Count)
            {
                Team teamA = teams[i];
                i++;

                if (i < teams.Count)
                {
                    Team teamB = teams[i];
                    i++;

                    var fixture = new Fixture();
                    fixture.TournamentId = tournamentId;
                    fixture.TeamAId = teamA.Id;
                    fixture.TeamBId = teamB.Id;
                    fixture.RoundNumber = round;
                    fixture.Status = "Scheduled";
                    fixture.IsBye = false;
                    fixture.MatchDate = currentDate.ToString("yyyy-MM-dd");
                    fixtures.Add(fixture);

                    // For single elimination round 1, we might want multiple matches on same day?
                    // But if user chose "interval of match", let's apply it per match/set.
                    // Simple approach: increment date after each "round" of pairing.
                    // But here we're pairing in one loop. Let's increment per match if it's a "schedule".
                    currentDate = currentDate.AddDays(daysInterval);
                }
                else
                {
                    // Odd team gets a bye
                    var fixture = new Fixture();
                    fixture.TournamentId = tournamentId;
                    fixture.TeamAId = teamA.Id;
                    fixture.TeamBId = null;
                    fixture.RoundNumber = round;
                    fixture.Status = "Bye";
                    fixture.IsBye = true;
                    fixture.MatchDate = currentDate.ToString("yyyy-MM-dd");
                    fixtures.Add(fixture);
                    currentDate = currentDate.AddDays(daysInterval);
                }
            }

            return fixtures;
        }

        // Round Robin — every team plays every other team
        public static List<Fixture> GenerateRoundRobin(string tournamentId, List<Team> teams, DateTimeOffset startDate, int daysInterval)
        {
            var fixtures = new List<Fixture>();
            int round = 1;
            DateTimeOffset currentDate = startDate;

            for (int i = 0; i < teams.Count; i++)
            {
                for (int j = i + 1; j < teams.Count; j++)
                {
                    var fixture = new Fixture();
                    fixture.TournamentId = tournamentId;
                    fixture.TeamAId = teams[i].Id;
                    fixture.TeamBId = teams[j].Id;
                    fixture.RoundNumber = round;
                    fixture.Status = "Scheduled";
                    fixture.IsBye = false;
                    fixture.MatchDate = currentDate.ToString("yyyy-MM-dd");
                    fixtures.Add(fixture);
                    
                    round++;
                    currentDate = currentDate.AddDays(daysInterval);
                }
            }

            return fixtures;
        }
    }
}
