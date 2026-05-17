using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.UI.Xaml;
using TournamentBracketManager.Helpers;
using TournamentBracketManager.Services;
using TournamentBracketManager.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TournamentBracketManager.Views
{
    public class ResultViewModel
    {
        public string TeamAName { get; set; } = "";
        public string TeamBName { get; set; } = "";
        public string TeamAScore { get; set; } = "";
        public string TeamBScore { get; set; } = "";
    }

    public class FixtureViewModel
    {
        public string MatchName { get; set; } = "";
        public string MatchDate { get; set; } = "";
    }

    public sealed partial class DashboardPage : Page
    {
        private DispatcherTimer _refreshTimer;
        private Dictionary<string, string> _teamNames = new Dictionary<string, string>();

        public DashboardPage()
        {
            InitializeComponent();
            _refreshTimer = new DispatcherTimer();
            _refreshTimer.Interval = TimeSpan.FromSeconds(30);
            _refreshTimer.Tick += RefreshTimer_Tick;
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            var user = SessionManager.GetCurrentUser();
            if (user != null)
            {
                WelcomeSubText.Text = "Welcome back, " + user.Username + "!";
                RoleText.Text = "Logged in as";
                RoleBadgeText.Text = user.Role ?? "User";
            }

            // Fire the premium reveal animation
            LogoRevealStoryboard.Begin();
            LogoBreathStoryboard.Begin();

            LoadData();
            _refreshTimer.Start();
        }

        protected override void OnNavigatedFrom(NavigationEventArgs e)
        {
            base.OnNavigatedFrom(e);
            _refreshTimer.Stop();
        }

        private bool _isRefreshing = false;

        private async void RefreshTimer_Tick(object? sender, object e)
        {
            if (_isRefreshing) return;
            _isRefreshing = true;
            try
            {
                await LoadScoreboards();
            }
            finally
            {
                _isRefreshing = false;
            }
        }

        private async void LoadData()
        {
            try
            {
                SkeletonGrid.Visibility = Visibility.Visible;
                ContentPanel.Visibility = Visibility.Collapsed;

                var tourneyService = new TournamentService();
                var list = await tourneyService.GetAllAsync();

                int total = 0, ongoing = 0, upcoming = 0;
                foreach (var t in list)
                {
                    total++;
                    if (t.Status == "Ongoing") ongoing++;
                    if (t.Status == "Upcoming") upcoming++;
                }

                DispatcherQueue.TryEnqueue(() =>
                {
                    TotalCount.Text = total.ToString();
                    OngoingCount.Text = ongoing.ToString();
                    UpcomingCount.Text = upcoming.ToString();
                });

                // Load team names for mapping UUIDs
                var client = await SupabaseClientProvider.GetClientAsync();
                var teamsResp = await client.From<Team>().Get();
                if (teamsResp?.Models != null)
                {
                    foreach (var t in teamsResp.Models)
                    {
                        if (t.Id != null) _teamNames[t.Id] = t.Name ?? "Unknown";
                    }
                }

                await LoadScoreboards();
            }
            catch (Exception ex)
            {
                ErrorText.Text = "Error: " + ex.Message;
                ErrorText.Visibility = Visibility.Visible;
            }
            finally
            {
                DispatcherQueue.TryEnqueue(() =>
                {
                    SkeletonGrid.Visibility = Visibility.Collapsed;
                    ContentPanel.Visibility = Visibility.Visible;
                });
            }
        }

        private async Task LoadScoreboards()
        {
            try
            {
                var resultService = new ResultService();
                var fixtureService = new FixtureService();

                var recentResults = await resultService.GetRecentAsync(5);
                var upcomingFixtures = await fixtureService.GetUpcomingAsync(5);

                var resultVMs = new List<ResultViewModel>();
                foreach (var r in recentResults)
                {
                    // To get names, we actually need to look up the fixture.
                    // Let's do a quick lookup on fixture_id to get team IDs.
                    var client = await SupabaseClientProvider.GetClientAsync();
                    var fResp = await client.From<Fixture>()
                        .Filter("id", Supabase.Postgrest.Constants.Operator.Equals, r.FixtureId)
                        .Get();
                    
                    string taName = "Team A";
                    string tbName = "Team B";

                    if (fResp?.Models != null && fResp.Models.Count > 0)
                    {
                        var fix = fResp.Models[0];
                        if (fix.TeamAId != null && _teamNames.ContainsKey(fix.TeamAId)) taName = _teamNames[fix.TeamAId];
                        if (fix.TeamBId != null && _teamNames.ContainsKey(fix.TeamBId)) tbName = _teamNames[fix.TeamBId];
                    }

                    string scoreA = "0";
                    string scoreB = "0";

                    if (r.RunsA.HasValue)
                    {
                        scoreA = $"{r.RunsA}/{r.WicketsA ?? 0}";
                        scoreB = $"{r.RunsB}/{r.WicketsB ?? 0}";
                    }
                    else if (r.GoalsA.HasValue)
                    {
                        scoreA = r.GoalsA.ToString() ?? "0";
                        scoreB = r.GoalsB.ToString() ?? "0";
                    }
                    else if (r.EscoreA.HasValue)
                    {
                        scoreA = r.EscoreA.ToString() ?? "0";
                        scoreB = r.EscoreB.ToString() ?? "0";
                    }

                    resultVMs.Add(new ResultViewModel
                    {
                        TeamAName = taName,
                        TeamBName = tbName,
                        TeamAScore = scoreA,
                        TeamBScore = scoreB
                    });
                }
                
                DispatcherQueue.TryEnqueue(() =>
                {
                    RecentResultsList.ItemsSource = resultVMs;
                });

                var fixtureVMs = new List<FixtureViewModel>();
                foreach (var f in upcomingFixtures)
                {
                    string taName = f.TeamAId != null && _teamNames.ContainsKey(f.TeamAId) ? _teamNames[f.TeamAId] : "TBD";
                    string tbName = f.TeamBId != null && _teamNames.ContainsKey(f.TeamBId) ? _teamNames[f.TeamBId] : "TBD";
                    
                    fixtureVMs.Add(new FixtureViewModel
                    {
                        MatchName = $"{taName} vs {tbName}",
                        MatchDate = f.MatchDate ?? "TBD"
                    });
                }

                DispatcherQueue.TryEnqueue(() =>
                {
                    UpcomingMatchesList.ItemsSource = fixtureVMs;
                });
            }
            catch (Exception ex)
            {
                AppLogger.Log.Warning("Scoreboard auto-refresh failed: " + ex.Message);
            }
        }
    }
}
