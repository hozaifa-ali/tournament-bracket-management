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
    public sealed partial class BracketPage : Page
    {
        private List<Team> _teams = new List<Team>();

        public BracketPage()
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
                var allTournaments = await service.GetAllAsync();

                // Show ALL tournaments — bracket handles both formats
                TournamentCombo.ItemsSource = allTournaments;

                if (allTournaments.Count > 0)
                {
                    TournamentCombo.SelectedIndex = 0;
                }
                else
                {
                    InfoText.Text = "No tournaments found. Create one first.";
                    InfoText.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                AppLogger.Log.Error(ex, "BracketPage.LoadTournaments failed");
                ErrorText.Text = "Error: " + ex.Message;
                ErrorText.Visibility = Visibility.Visible;
            }
        }

        private void TournamentCombo_Changed(object sender, SelectionChangedEventArgs e)
        {
            DrawBracket();
        }

        private async void DrawBracket()
        {
            BracketCanvas.Children.Clear();
            InfoText.Visibility = Visibility.Collapsed;
            ErrorText.Visibility = Visibility.Collapsed;

            var selected = TournamentCombo.SelectedItem as Tournament;
            if (selected == null) return;

            try
            {
                LoadingRing.IsActive = true;

                var teamService = new TeamService();
                _teams = await teamService.GetByTournamentAsync(selected.Id!);

                var fixtureService = new FixtureService();
                List<Fixture> fixtures = await fixtureService.GetByTournamentAsync(selected.Id!);

                if (fixtures.Count == 0)
                {
                    InfoText.Text = "No fixtures generated yet. Go to Fixtures page to generate them.";
                    InfoText.Visibility = Visibility.Visible;
                    return;
                }

                // Route to appropriate visualisation
                if (selected.Format == "RoundRobin")
                {
                    DrawRoundRobinSchedule(fixtures);
                }
                else
                {
                    DrawEliminationBracket(fixtures);
                }
            }
            catch (Exception ex)
            {
                AppLogger.Log.Error(ex, "BracketPage.DrawBracket failed");
                ErrorText.Text = "Error: " + ex.Message;
                ErrorText.Visibility = Visibility.Visible;
            }
            finally
            {
                LoadingRing.IsActive = false;
            }
        }

        // ─────────────────────────────────────────────────────────
        // ROUND ROBIN — draw as a match-day schedule grid
        // ─────────────────────────────────────────────────────────
        private void DrawRoundRobinSchedule(List<Fixture> fixtures)
        {
            // Build TeamId -> Name lookup
            var nameMap = new Dictionary<string, string>();
            foreach (var t in _teams)
                if (t.Id != null) nameMap[t.Id] = t.Name ?? "?";

            // Group by round
            var rounds = new Dictionary<int, List<Fixture>>();
            foreach (var f in fixtures)
            {
                if (!rounds.ContainsKey(f.RoundNumber))
                    rounds[f.RoundNumber] = new List<Fixture>();
                rounds[f.RoundNumber].Add(f);
            }

            // Sort rounds
            var roundNums = new List<int>(rounds.Keys);
            roundNums.Sort();

            double cardW = 280;
            double cardH = 64;
            double colSpacing = 20;
            double rowSpacing = 12;
            int cols = 3; // 3 columns of match cards
            int col = 0;
            int row = 0;

            // Accent / status colours
            var completedBg   = Windows.UI.Color.FromArgb(30, 108, 92, 231);
            var completedBrd  = Windows.UI.Color.FromArgb(180, 108, 92, 231);
            var scheduledBg   = Windows.UI.Color.FromArgb(15, 200, 200, 200);
            var scheduledBrd  = Windows.UI.Color.FromArgb(50, 200, 200, 200);
            var successColor  = Windows.UI.Color.FromArgb(255, 0, 184, 148);

            // Expand canvas
            BracketCanvas.Width  = cols * (cardW + colSpacing) + 40;
            BracketCanvas.Height = (roundNums.Count * (cardH + rowSpacing)) + 60;

            // "Match Schedule" heading
            var heading = new TextBlock
            {
                Text = "Round Robin — Match Schedule",
                FontSize = 14,
                FontWeight = Microsoft.UI.Text.FontWeights.Bold,
                Foreground = new SolidColorBrush(Windows.UI.Color.FromArgb(255, 108, 92, 231))
            };
            Canvas.SetLeft(heading, 20);
            Canvas.SetTop(heading, 0);
            BracketCanvas.Children.Add(heading);

            foreach (int roundNum in roundNums)
            {
                List<Fixture> roundFixtures = rounds[roundNum];
                foreach (var fixture in roundFixtures)
                {
                    double x = 20 + col * (cardW + colSpacing);
                    double y = 30 + row * (cardH + rowSpacing);

                    bool done = fixture.Status == "Completed";

                    var bg  = done ? completedBg  : scheduledBg;
                    var brd = done ? completedBrd : scheduledBrd;

                    // Card border
                    var card = new Border
                    {
                        Width = cardW,
                        Height = cardH,
                        CornerRadius = new CornerRadius(8),
                        BorderThickness = new Thickness(1),
                        Background = new SolidColorBrush(bg),
                        BorderBrush = new SolidColorBrush(brd),
                        Padding = new Thickness(12, 6, 12, 6)
                    };

                    string nameA = fixture.TeamAId != null && nameMap.ContainsKey(fixture.TeamAId) ? nameMap[fixture.TeamAId] : "TBD";
                    string nameB = fixture.TeamBId != null && nameMap.ContainsKey(fixture.TeamBId) ? nameMap[fixture.TeamBId] : "TBD";

                    // Round label + status badge
                    var header = new Grid();
                    var rdLabel = new TextBlock
                    {
                        Text = "Match " + roundNum,
                        FontSize = 10,
                        Foreground = new SolidColorBrush(Windows.UI.Color.FromArgb(160, 200, 200, 200))
                    };
                    var statusLabel = new TextBlock
                    {
                        Text = done ? "✓ Completed" : "Scheduled",
                        FontSize = 10,
                        HorizontalAlignment = HorizontalAlignment.Right,
                        Foreground = done
                            ? new SolidColorBrush(successColor)
                            : new SolidColorBrush(Windows.UI.Color.FromArgb(120, 200, 200, 200))
                    };

                    var matchText = new TextBlock
                    {
                        Text = nameA + "  vs  " + nameB,
                        FontSize = 13,
                        FontWeight = Microsoft.UI.Text.FontWeights.SemiBold,
                        TextTrimming = TextTrimming.CharacterEllipsis
                    };

                    var dateText = new TextBlock
                    {
                        Text = fixture.MatchDate ?? "",
                        FontSize = 10,
                        Foreground = new SolidColorBrush(Windows.UI.Color.FromArgb(140, 200, 200, 200))
                    };

                    var stack = new StackPanel { Spacing = 2, VerticalAlignment = VerticalAlignment.Center };

                    var topRow = new Grid();
                    topRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    topRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                    Grid.SetColumn(rdLabel, 0);
                    Grid.SetColumn(statusLabel, 1);
                    topRow.Children.Add(rdLabel);
                    topRow.Children.Add(statusLabel);

                    stack.Children.Add(topRow);
                    stack.Children.Add(matchText);
                    stack.Children.Add(dateText);
                    card.Child = stack;

                    Canvas.SetLeft(card, x);
                    Canvas.SetTop(card, y);
                    BracketCanvas.Children.Add(card);

                    col++;
                    if (col >= cols) { col = 0; row++; }
                }
            }

            // Update canvas height to actual content
            BracketCanvas.Height = 30 + (row + 1) * (cardH + rowSpacing) + 20;
        }

        // ─────────────────────────────────────────────────────────
        // SINGLE ELIMINATION — original tree bracket drawing
        // ─────────────────────────────────────────────────────────
        private void DrawEliminationBracket(List<Fixture> fixtures)
        {
            var nameMap = new Dictionary<string, string>();
            foreach (var t in _teams)
                if (t.Id != null) nameMap[t.Id] = t.Name ?? "?";

            // Group by round
            var rounds = new Dictionary<int, List<Fixture>>();
            foreach (var f in fixtures)
            {
                if (!rounds.ContainsKey(f.RoundNumber))
                    rounds[f.RoundNumber] = new List<Fixture>();
                rounds[f.RoundNumber].Add(f);
            }

            var roundNumbers = new List<int>(rounds.Keys);
            roundNumbers.Sort();

            double cardWidth  = 200;
            double cardHeight = 60;
            double colSpacing = 80;
            double rowSpacing = 20;

            int colIndex = 0;
            var prevPositions = new List<double>();

            foreach (int roundNum in roundNumbers)
            {
                List<Fixture> roundFixtures = rounds[roundNum];
                double x = colIndex * (cardWidth + colSpacing) + 20;

                double totalHeight = roundFixtures.Count * (cardHeight + rowSpacing) - rowSpacing;
                double startY = (800 - totalHeight) / 2;
                if (startY < 20) startY = 20;

                var currentPositions = new List<double>();
                int matchIndex = 0;

                foreach (var fixture in roundFixtures)
                {
                    double y = startY + matchIndex * (cardHeight + rowSpacing);

                    string teamAName = "TBD";
                    string teamBName = fixture.IsBye ? "BYE" : "TBD";
                    if (fixture.TeamAId != null && nameMap.ContainsKey(fixture.TeamAId)) teamAName = nameMap[fixture.TeamAId];
                    if (fixture.TeamBId != null && nameMap.ContainsKey(fixture.TeamBId)) teamBName = nameMap[fixture.TeamBId];

                    bool isCompleted = fixture.Status == "Completed";

                    var border = new Border
                    {
                        Width = cardWidth,
                        Height = cardHeight,
                        CornerRadius = new CornerRadius(6),
                        BorderThickness = new Thickness(1),
                        Padding = new Thickness(10, 4, 10, 4),
                        Background = new SolidColorBrush(isCompleted
                            ? Windows.UI.Color.FromArgb(30, 108, 92, 231)
                            : Windows.UI.Color.FromArgb(20, 200, 200, 200)),
                        BorderBrush = new SolidColorBrush(isCompleted
                            ? Windows.UI.Color.FromArgb(255, 108, 92, 231)
                            : Windows.UI.Color.FromArgb(60, 200, 200, 200))
                    };

                    var stack = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
                    stack.Children.Add(new TextBlock { Text = teamAName, FontSize = 13, FontWeight = Microsoft.UI.Text.FontWeights.SemiBold });
                    stack.Children.Add(new TextBlock { Text = teamBName, FontSize = 13, Foreground = new SolidColorBrush(Colors.Gray) });
                    border.Child = stack;

                    Canvas.SetLeft(border, x);
                    Canvas.SetTop(border, y);
                    BracketCanvas.Children.Add(border);

                    double midY = y + cardHeight / 2;
                    currentPositions.Add(midY);

                    // Connector lines from previous round
                    if (colIndex > 0 && prevPositions.Count > matchIndex * 2 + 1)
                    {
                        double prevY1 = prevPositions[matchIndex * 2];
                        double prevY2 = prevPositions[matchIndex * 2 + 1];
                        double prevX  = (colIndex - 1) * (cardWidth + colSpacing) + 20 + cardWidth;
                        double midX   = prevX + colSpacing / 2;

                        AddLine(prevX, prevY1, midX, prevY1);
                        AddLine(prevX, prevY2, midX, prevY2);
                        AddLine(midX, prevY1, midX, prevY2);
                        AddLine(midX, midY, x, midY);
                    }

                    matchIndex++;
                }

                prevPositions = currentPositions;
                colIndex++;
            }

            // Round labels
            colIndex = 0;
            foreach (int roundNum in roundNumbers)
            {
                double x = colIndex * (cardWidth + colSpacing) + 20;
                string label = roundNum == roundNumbers[roundNumbers.Count - 1] ? "Final" :
                               roundNum == roundNumbers[roundNumbers.Count - 2] ? "Semi-Final" :
                               roundNum == 1 ? "Quarter-Final" : "Round " + roundNum;

                var lbl = new TextBlock
                {
                    Text = label,
                    FontWeight = Microsoft.UI.Text.FontWeights.Bold,
                    FontSize = 13,
                    Foreground = new SolidColorBrush(Windows.UI.Color.FromArgb(255, 108, 92, 231))
                };
                Canvas.SetLeft(lbl, x);
                Canvas.SetTop(lbl, 0);
                BracketCanvas.Children.Add(lbl);
                colIndex++;
            }
        }

        private void AddLine(double x1, double y1, double x2, double y2)
        {
            var line = new Line
            {
                X1 = x1, Y1 = y1, X2 = x2, Y2 = y2,
                Stroke = new SolidColorBrush(Colors.Gray),
                StrokeThickness = 1.5
            };
            BracketCanvas.Children.Add(line);
        }
    }
}
