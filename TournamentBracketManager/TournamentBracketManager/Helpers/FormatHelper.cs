using System.Collections.Generic;
using TournamentBracketManager.Models;

namespace TournamentBracketManager.Helpers
{
    public static class FormatHelper
    {
        // Single Elimination — pairs teams by seed, handles odd-team byes
        public static List<Fixture> GenerateSingleElimination(string tournamentId, List<Team> teams)
        {
            var fixtures = new List<Fixture>();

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
                    fixtures.Add(fixture);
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
                    fixtures.Add(fixture);
                }
            }

            return fixtures;
        }

        // Round Robin — every team plays every other team
        public static List<Fixture> GenerateRoundRobin(string tournamentId, List<Team> teams)
        {
            var fixtures = new List<Fixture>();
            int round = 1;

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
                    fixtures.Add(fixture);
                    round++;
                }
            }

            return fixtures;
        }
    }
}
