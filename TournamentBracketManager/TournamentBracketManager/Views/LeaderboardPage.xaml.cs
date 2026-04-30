using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using TournamentBracketManager.Models;
using TournamentBracketManager.Services;
using System;
using System.Collections.Generic;

namespace TournamentBracketManager.Views
{
    // Helper class for aggregated player stats (used in leaderboard display)
    public class PlayerLeaderboardEntry
    {
        private string _playerName = "";
        private string _stat1Label = "";
        private int _stat1Value;
        private string _stat2Label = "";
        private int _stat2Value;
        private bool _isMvp;

        public string PlayerName { get { return _playerName; } set { _playerName = value; } }
        public string Stat1Label { get { return _stat1Label; } set { _stat1Label = value; } }
        public int Stat1Value { get { return _stat1Value; } set { _stat1Value = value; } }
        public string Stat2Label { get { return _stat2Label; } set { _stat2Label = value; } }
        public int Stat2Value { get { return _stat2Value; } set { _stat2Value = value; } }
        public bool IsMvp { get { return _isMvp; } set { _isMvp = value; } }

        // Display helpers
        public string Stat1Display { get { return _stat1Label + ": " + _stat1Value; } }
        public string Stat2Display { get { return _stat2Label + ": " + _stat2Value; } }
        public string MvpText { get { return _isMvp ? "⭐ MVP" : ""; } }
    }

    public sealed partial class LeaderboardPage : Page
    {
        public LeaderboardPage()
        {
            InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            LoadTournaments();
        }

        private async void LoadTournaments()
        {
            try
            {
                var service = new TournamentService();
                var list = await service.GetAllAsync();
                TournamentCombo.ItemsSource = list;
                if (list.Count > 0) TournamentCombo.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                ErrorText.Text = "Error: " + ex.Message;
                ErrorText.Visibility = Visibility.Visible;
            }
        }

        private void TournamentCombo_Changed(object sender, SelectionChangedEventArgs e)
        {
            LoadLeaderboard();
        }

        private async void LoadLeaderboard()
        {
            var selected = TournamentCombo.SelectedItem as Tournament;
            if (selected == null) return;

            try
            {
                LoadingRing.IsActive = true;

                // Get teams for this tournament
                var teamService = new TeamService();
                List<Team> teams = await teamService.GetByTournamentAsync(selected.Id!);

                // Get players for each team and their stats
                var playerService = new PlayerService();
                var fixtureService = new FixtureService();
                List<Fixture> fixtures = await fixtureService.GetByTournamentAsync(selected.Id!);

                // Collect all player IDs from all teams
                var allPlayers = new List<Player>();
                foreach (var team in teams)
                {
                    List<Player> players = await playerService.GetByTeamAsync(team.Id!);
                    foreach (var p in players)
                    {
                        allPlayers.Add(p);
                    }
                }

                // Get stats from Supabase (player_stats table)
                var client = await SupabaseClientProvider.GetClientAsync();
                var statsResponse = await client.From<PlayerStat>().Get();
                List<PlayerStat> allStats = statsResponse.Models;

                // Aggregate per player using foreach
                var entries = new List<PlayerLeaderboardEntry>();

                foreach (var player in allPlayers)
                {
                    int totalStat1 = 0;
                    int totalStat2 = 0;
                    bool isMvp = false;

                    foreach (var stat in allStats)
                    {
                        if (stat.PlayerId == player.Id)
                        {
                            if (selected.Sport == "Football")
                            {
                                totalStat1 = totalStat1 + stat.GoalsScored;
                                totalStat2 = totalStat2 + stat.Assists;
                            }
                            else if (selected.Sport == "Cricket")
                            {
                                totalStat1 = totalStat1 + stat.RunsScored;
                                totalStat2 = totalStat2 + stat.WicketsTaken;
                            }
                            else
                            {
                                totalStat1 = totalStat1 + stat.Kills;
                                totalStat2 = totalStat2 + stat.Deaths;
                            }

                            if (stat.IsMvp) isMvp = true;
                        }
                    }

                    var entry = new PlayerLeaderboardEntry();
                    entry.PlayerName = player.Name ?? "Unknown";
                    entry.IsMvp = isMvp;

                    if (selected.Sport == "Football")
                    {
                        entry.Stat1Label = "Goals";
                        entry.Stat2Label = "Assists";
                    }
                    else if (selected.Sport == "Cricket")
                    {
                        entry.Stat1Label = "Runs";
                        entry.Stat2Label = "Wickets";
                    }
                    else
                    {
                        entry.Stat1Label = "Kills";
                        entry.Stat2Label = "Deaths";
                    }

                    entry.Stat1Value = totalStat1;
                    entry.Stat2Value = totalStat2;
                    entries.Add(entry);
                }

                // Sort by stat1 descending (bubble sort, no LINQ)
                for (int i = 0; i < entries.Count - 1; i++)
                {
                    for (int j = i + 1; j < entries.Count; j++)
                    {
                        if (entries[j].Stat1Value > entries[i].Stat1Value)
                        {
                            var temp = entries[i];
                            entries[i] = entries[j];
                            entries[j] = temp;
                        }
                    }
                }

                // Build UI items
                LeaderboardList.Items.Clear();
                foreach (var entry in entries)
                {
                    var border = new Border();
                    border.Background = (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["CardBackgroundFillColorDefaultBrush"];
                    border.CornerRadius = new CornerRadius(8);
                    border.Padding = new Thickness(16);
                    border.BorderBrush = (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["CardStrokeColorDefaultBrush"];
                    border.BorderThickness = new Thickness(1);

                    var grid = new Grid();
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                    grid.ColumnSpacing = 16;

                    var nameBlock = new TextBlock();
                    nameBlock.Text = entry.PlayerName;
                    nameBlock.FontWeight = Microsoft.UI.Text.FontWeights.SemiBold;
                    nameBlock.VerticalAlignment = VerticalAlignment.Center;
                    Grid.SetColumn(nameBlock, 0);

                    var stat1Block = new TextBlock();
                    stat1Block.Text = entry.Stat1Display;
                    stat1Block.VerticalAlignment = VerticalAlignment.Center;
                    Grid.SetColumn(stat1Block, 1);

                    var stat2Block = new TextBlock();
                    stat2Block.Text = entry.Stat2Display;
                    stat2Block.VerticalAlignment = VerticalAlignment.Center;
                    Grid.SetColumn(stat2Block, 2);

                    var mvpBlock = new TextBlock();
                    mvpBlock.Text = entry.MvpText;
                    mvpBlock.VerticalAlignment = VerticalAlignment.Center;
                    Grid.SetColumn(mvpBlock, 3);

                    grid.Children.Add(nameBlock);
                    grid.Children.Add(stat1Block);
                    grid.Children.Add(stat2Block);
                    grid.Children.Add(mvpBlock);

                    border.Child = grid;
                    LeaderboardList.Items.Add(border);
                }
            }
            catch (Exception ex)
            {
                ErrorText.Text = "Error: " + ex.Message;
                ErrorText.Visibility = Visibility.Visible;
            }
            finally
            {
                LoadingRing.IsActive = false;
            }
        }
    }
}
