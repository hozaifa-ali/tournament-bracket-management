using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.UI.Xaml.Shapes;
using TournamentBracketManager.Helpers;
using TournamentBracketManager.Models;
using TournamentBracketManager.Services;
using System;
using System.Collections.Generic;

namespace TournamentBracketManager.Views
{
    // Display wrapper that includes the resolved team name and rank position
    public class StandingRow
    {
        public int Rank { get; set; }
        public string TeamName { get; set; } = "Unknown";
        public int Played { get; set; }
        public int Wins { get; set; }
        public int Draws { get; set; }
        public int Losses { get; set; }
        public int Points { get; set; }
        public int GoalDiff { get; set; }
    }

    public sealed partial class StandingsPage : Page
    {
        public StandingsPage()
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
                AppLogger.Log.Error(ex, "StandingsPage.LoadTournaments failed");
                ErrorText.Text = "Error loading tournaments: " + ex.Message;
                ErrorText.Visibility = Visibility.Visible;
            }
        }

        private void TournamentCombo_Changed(object sender, SelectionChangedEventArgs e)
        {
            LoadStandings();
        }

        private async void LoadStandings()
        {
            var selected = TournamentCombo.SelectedItem as Tournament;
            if (selected == null) return;

            try
            {
                LoadingRing.IsActive = true;
                ErrorText.Visibility = Visibility.Collapsed;
                StandingsList.ItemsSource = null;
                WinsChart.Children.Clear();

                // Load teams and standings in parallel
                var teamService = new TeamService();
                var standingService = new StandingService();

                var teamsTask = teamService.GetByTournamentAsync(selected.Id!);
                var standingsTask = standingService.GetByTournamentAsync(selected.Id!);

                var teams = await teamsTask;
                var standings = await standingsTask;

                // Build a TeamId → TeamName lookup (no LINQ)
                var teamNames = new Dictionary<string, string>();
                foreach (var t in teams)
                {
                    if (t.Id != null && t.Name != null)
                        teamNames[t.Id] = t.Name;
                }

                // Build display rows with rank and resolved name
                var rows = new List<StandingRow>();
                int rank = 1;
                foreach (var s in standings)
                {
                    string name = "Unknown Team";
                    if (s.TeamId != null && teamNames.ContainsKey(s.TeamId))
                        name = teamNames[s.TeamId];

                    rows.Add(new StandingRow
                    {
                        Rank     = rank++,
                        TeamName = name,
                        Played   = s.Played,
                        Wins     = s.Wins,
                        Draws    = s.Draws,
                        Losses   = s.Losses,
                        Points   = s.Points,
                        GoalDiff = s.GoalDiff
                    });
                }

                StandingsList.ItemsSource = rows;

                // Draw bar chart with team names
                DrawWinsChart(rows);
            }
            catch (Exception ex)
            {
                AppLogger.Log.Error(ex, "StandingsPage.LoadStandings failed for tournament: {Id}", selected.Id);
                ErrorText.Text = "Error: " + ex.Message;
                ErrorText.Visibility = Visibility.Visible;
            }
            finally
            {
                LoadingRing.IsActive = false;
            }
        }

        private void DrawWinsChart(List<StandingRow> rows)
        {
            WinsChart.Children.Clear();
            if (rows.Count == 0) return;

            int maxWins = 1;
            foreach (var r in rows)
                if (r.Wins > maxWins) maxWins = r.Wins;

            double chartHeight = 100.0;
            double barWidth    = 48.0;
            double barSpacing  = 16.0;
            double totalWidth  = rows.Count * (barWidth + barSpacing) + barSpacing;

            WinsChart.Width = totalWidth < 400 ? 400 : totalWidth;

            var accentBrush = new SolidColorBrush(Microsoft.UI.ColorHelper.FromArgb(255, 108, 92, 231));
            var dimBrush    = new SolidColorBrush(Microsoft.UI.ColorHelper.FromArgb(50, 150, 150, 150));
            var textBrush   = new SolidColorBrush(Microsoft.UI.ColorHelper.FromArgb(180, 200, 200, 200));

            int index = 0;
            foreach (var row in rows)
            {
                double x    = barSpacing + index * (barWidth + barSpacing);
                double barH = maxWins > 0 ? (row.Wins / (double)maxWins) * chartHeight : 4;
                if (barH < 4) barH = 4;
                double y = chartHeight - barH;

                // Bar
                var bar = new Rectangle
                {
                    Width = barWidth, Height = barH,
                    Fill = row.Wins > 0 ? accentBrush : dimBrush,
                    RadiusX = 4, RadiusY = 4
                };
                Canvas.SetLeft(bar, x);
                Canvas.SetTop(bar, y);
                WinsChart.Children.Add(bar);

                // Win count above bar
                var winLabel = new TextBlock
                {
                    Text = row.Wins.ToString(),
                    FontSize = 12,
                    FontWeight = Microsoft.UI.Text.FontWeights.Bold,
                    Foreground = accentBrush,
                    Width = barWidth,
                    TextAlignment = TextAlignment.Center
                };
                Canvas.SetLeft(winLabel, x);
                Canvas.SetTop(winLabel, y - 20);
                WinsChart.Children.Add(winLabel);

                // Team name below bar — truncate if long
                string label = row.TeamName;
                if (label.Length > 10) label = label.Substring(0, 9) + "…";

                var teamLabel = new TextBlock
                {
                    Text = label,
                    FontSize = 10,
                    Foreground = textBrush,
                    Width = barWidth,
                    TextAlignment = TextAlignment.Center,
                    TextWrapping = TextWrapping.NoWrap
                };
                Canvas.SetLeft(teamLabel, x);
                Canvas.SetTop(teamLabel, chartHeight + 4);
                WinsChart.Children.Add(teamLabel);

                index++;
            }

            // Baseline
            var baseline = new Line
            {
                X1 = 0, Y1 = chartHeight,
                X2 = WinsChart.Width, Y2 = chartHeight,
                Stroke = new SolidColorBrush(Microsoft.UI.ColorHelper.FromArgb(50, 200, 200, 200)),
                StrokeThickness = 1
            };
            WinsChart.Children.Add(baseline);
        }
    }
}
