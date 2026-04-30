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
                    await DrawRoundRobinSchedule(fixtures);
                }
                else
                {
                    await DrawEliminationBracket(fixtures);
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
        private async Task DrawRoundRobinSchedule(List<Fixture> fixtures)
        {
            // Build TeamId -> Name lookup
            var nameMap = new Dictionary<string, string>();
            foreach (var t in _teams)
                if (t.Id != null) nameMap[t.Id] = t.Name ?? "?";

            // Fetch results for all fixtures
            var resultService = new ResultService();
            var resultMap = new Dictionary<string, Result>();
            foreach (var f in fixtures)
            {
                if (f.Id != null)
                {
                    var r = await resultService.GetByFixtureAsync(f.Id);
                    if (r != null) resultMap[f.Id] = r;
                }
            }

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

            double cardWidth = 260;
            double cardHeight = 84;
            double colSpacing = 30;
            double rowSpacing = 30;
            int cols = 3; // 3 columns of match cards
            int col = 0;
            int row = 0;

            var defaultCardBg = new SolidColorBrush(Windows.UI.Color.FromArgb(160, 30, 30, 30));
            if (App.CurrentWindow?.Content is FrameworkElement fe && fe.RequestedTheme == ElementTheme.Light)
            {
                defaultCardBg = new SolidColorBrush(Windows.UI.Color.FromArgb(200, 240, 240, 240));
            }
            var borderBrush = new SolidColorBrush(Windows.UI.Color.FromArgb(50, 150, 150, 150));

            // Expand canvas
            BracketCanvas.Width  = cols * (cardWidth + colSpacing) + 40;
            BracketCanvas.Height = (roundNums.Count * (cardHeight + rowSpacing)) + 60;

            // "Match Schedule" heading
            var heading = new TextBlock
            {
                Text = "Round Robin — Match Schedule",
                FontSize = 16,
                FontWeight = Microsoft.UI.Text.FontWeights.Bold,
                Foreground = new SolidColorBrush((Windows.UI.Color)Application.Current.Resources["SystemAccentColor"])
            };
            Canvas.SetLeft(heading, 20);
            Canvas.SetTop(heading, 0);
            BracketCanvas.Children.Add(heading);

            foreach (int roundNum in roundNums)
            {
                List<Fixture> roundFixtures = rounds[roundNum];
                foreach (var fixture in roundFixtures)
                {
                    double x = 20 + col * (cardWidth + colSpacing);
                    double y = 40 + row * (cardHeight + rowSpacing);

                    bool isCompleted = fixture.Status == "Completed";
                    Result? result = fixture.Id != null && resultMap.ContainsKey(fixture.Id) ? resultMap[fixture.Id] : null;

                    string teamAName = "TBD";
                    string teamBName = fixture.IsBye ? "BYE" : "TBD";
                    if (fixture.TeamAId != null && nameMap.ContainsKey(fixture.TeamAId)) teamAName = nameMap[fixture.TeamAId];
                    if (fixture.TeamBId != null && nameMap.ContainsKey(fixture.TeamBId)) teamBName = nameMap[fixture.TeamBId];

                    string scoreA = result != null && result.EscoreA.HasValue ? result.EscoreA.ToString() : "-";
                    string scoreB = result != null && result.EscoreB.HasValue ? result.EscoreB.ToString() : "-";
                    bool teamAWon = result != null && result.WinnerId == fixture.TeamAId;
                    bool teamBWon = result != null && result.WinnerId == fixture.TeamBId;

                    // Build premium card container
                    var border = new Border
                    {
                        Width = cardWidth,
                        Height = cardHeight,
                        CornerRadius = new CornerRadius(8),
                        BorderThickness = new Thickness(1),
                        Background = defaultCardBg,
                        BorderBrush = isCompleted ? new SolidColorBrush((Windows.UI.Color)Application.Current.Resources["SystemAccentColor"]) : borderBrush,
                        Padding = new Thickness(0)
                    };

                    // Add hover effects
                    border.PointerEntered += (s, e) => {
                        border.BorderThickness = new Thickness(2);
                        var window = Microsoft.UI.Xaml.Window.Current;
                        if (window?.CoreWindow != null) window.CoreWindow.PointerCursor = new Windows.UI.Core.CoreCursor(Windows.UI.Core.CoreCursorType.Hand, 1);
                    };
                    border.PointerExited += (s, e) => {
                        border.BorderThickness = new Thickness(1);
                        var window = Microsoft.UI.Xaml.Window.Current;
                        if (window?.CoreWindow != null) window.CoreWindow.PointerCursor = new Windows.UI.Core.CoreCursor(Windows.UI.Core.CoreCursorType.Arrow, 1);
                    };

                    var cardGrid = new Grid();
                    cardGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
                    cardGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Pixel) }); // separator
                    cardGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

                    // Highlight background for winner
                    if (teamAWon)
                    {
                        var highlight = new Border { Background = new SolidColorBrush(Windows.UI.Color.FromArgb(40, 0, 120, 215)) };
                        Grid.SetRow(highlight, 0);
                        cardGrid.Children.Add(highlight);
                    }
                    if (teamBWon)
                    {
                        var highlight = new Border { Background = new SolidColorBrush(Windows.UI.Color.FromArgb(40, 0, 120, 215)) };
                        Grid.SetRow(highlight, 2);
                        cardGrid.Children.Add(highlight);
                    }

                    // Team A Row
                    var rowA = CreateTeamRow(teamAName, scoreA, teamAWon, isCompleted);
                    Grid.SetRow(rowA, 0);
                    cardGrid.Children.Add(rowA);

                    // Separator
                    var separator = new Border { Background = borderBrush };
                    Grid.SetRow(separator, 1);
                    cardGrid.Children.Add(separator);

                    // Team B Row
                    var rowB = CreateTeamRow(teamBName, scoreB, teamBWon, isCompleted);
                    Grid.SetRow(rowB, 2);
                    cardGrid.Children.Add(rowB);

                    // Add a tiny status badge at the top right (absolute positioned outside the grid)
                    var statusBadge = new TextBlock
                    {
                        Text = isCompleted ? "✓" : "Scheduled",
                        FontSize = 10,
                        Foreground = isCompleted ? new SolidColorBrush((Windows.UI.Color)Application.Current.Resources["SystemAccentColor"]) : new SolidColorBrush(Colors.Gray)
                    };
                    Canvas.SetLeft(statusBadge, x + cardWidth - (isCompleted ? 20 : 60));
                    Canvas.SetTop(statusBadge, y - 16);

                    var roundBadge = new TextBlock
                    {
                        Text = "Match " + roundNum,
                        FontSize = 10,
                        Foreground = new SolidColorBrush(Colors.Gray)
                    };
                    Canvas.SetLeft(roundBadge, x);
                    Canvas.SetTop(roundBadge, y - 16);

                    border.Child = cardGrid;

                    BracketCanvas.Children.Add(roundBadge);
                    BracketCanvas.Children.Add(statusBadge);
                    
                    Canvas.SetLeft(border, x);
                    Canvas.SetTop(border, y);
                    BracketCanvas.Children.Add(border);

                    col++;
                    if (col >= cols) { col = 0; row++; }
                }
            }

            // Update canvas height to actual content
            BracketCanvas.Height = 30 + (row + 1) * (cardHeight + rowSpacing) + 20;
        }

        // ─────────────────────────────────────────────────────────
        // SINGLE ELIMINATION — Premium visual tree bracket
        // ─────────────────────────────────────────────────────────
        private async Task DrawEliminationBracket(List<Fixture> fixtures)
        {
            var nameMap = new Dictionary<string, string>();
            foreach (var t in _teams)
                if (t.Id != null) nameMap[t.Id] = t.Name ?? "?";

            // Fetch results for all fixtures
            var resultService = new ResultService();
            var resultMap = new Dictionary<string, Result>();
            foreach (var f in fixtures)
            {
                if (f.Id != null)
                {
                    var r = await resultService.GetByFixtureAsync(f.Id);
                    if (r != null) resultMap[f.Id] = r;
                }
            }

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

            double cardWidth  = 260;
            double cardHeight = 84;
            double colSpacing = 90;
            double rowSpacing = 24;

            int colIndex = 0;
            var prevPositions = new List<double>();

            var defaultCardBg = new SolidColorBrush(Windows.UI.Color.FromArgb(160, 30, 30, 30));
            if (App.CurrentWindow?.Content is FrameworkElement fe && fe.RequestedTheme == ElementTheme.Light)
            {
                defaultCardBg = new SolidColorBrush(Windows.UI.Color.FromArgb(200, 240, 240, 240));
            }
            var borderBrush = new SolidColorBrush(Windows.UI.Color.FromArgb(50, 150, 150, 150));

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
                    Result? result = fixture.Id != null && resultMap.ContainsKey(fixture.Id) ? resultMap[fixture.Id] : null;

                    string scoreA = result != null && result.EscoreA.HasValue ? result.EscoreA.ToString() : "-";
                    string scoreB = result != null && result.EscoreB.HasValue ? result.EscoreB.ToString() : "-";
                    bool teamAWon = result != null && result.WinnerId == fixture.TeamAId;
                    bool teamBWon = result != null && result.WinnerId == fixture.TeamBId;

                    // Build premium card container
                    var border = new Border
                    {
                        Width = cardWidth,
                        Height = cardHeight,
                        CornerRadius = new CornerRadius(8),
                        BorderThickness = new Thickness(1),
                        Background = defaultCardBg,
                        BorderBrush = isCompleted ? new SolidColorBrush((Windows.UI.Color)Application.Current.Resources["SystemAccentColor"]) : borderBrush,
                        Padding = new Thickness(0)
                    };

                    // Add hover effects
                    border.PointerEntered += (s, e) => {
                        border.BorderThickness = new Thickness(2);
                        var window = Microsoft.UI.Xaml.Window.Current;
                        if (window?.CoreWindow != null) window.CoreWindow.PointerCursor = new Windows.UI.Core.CoreCursor(Windows.UI.Core.CoreCursorType.Hand, 1);
                    };
                    border.PointerExited += (s, e) => {
                        border.BorderThickness = new Thickness(1);
                        var window = Microsoft.UI.Xaml.Window.Current;
                        if (window?.CoreWindow != null) window.CoreWindow.PointerCursor = new Windows.UI.Core.CoreCursor(Windows.UI.Core.CoreCursorType.Arrow, 1);
                    };

                    var cardGrid = new Grid();
                    cardGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
                    cardGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Pixel) }); // separator
                    cardGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

                    // Highlight background for winner
                    if (teamAWon)
                    {
                        var highlight = new Border { Background = new SolidColorBrush(Windows.UI.Color.FromArgb(40, 0, 120, 215)) };
                        Grid.SetRow(highlight, 0);
                        cardGrid.Children.Add(highlight);
                    }
                    if (teamBWon)
                    {
                        var highlight = new Border { Background = new SolidColorBrush(Windows.UI.Color.FromArgb(40, 0, 120, 215)) };
                        Grid.SetRow(highlight, 2);
                        cardGrid.Children.Add(highlight);
                    }

                    // Team A Row
                    var rowA = CreateTeamRow(teamAName, scoreA, teamAWon, isCompleted);
                    Grid.SetRow(rowA, 0);
                    cardGrid.Children.Add(rowA);

                    // Separator
                    var separator = new Border { Background = borderBrush };
                    Grid.SetRow(separator, 1);
                    cardGrid.Children.Add(separator);

                    // Team B Row
                    var rowB = CreateTeamRow(teamBName, scoreB, teamBWon, isCompleted);
                    Grid.SetRow(rowB, 2);
                    cardGrid.Children.Add(rowB);

                    border.Child = cardGrid;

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

                        AddLine(prevX, prevY1, midX, prevY1, isCompleted);
                        AddLine(prevX, prevY2, midX, prevY2, isCompleted);
                        AddLine(midX, prevY1, midX, prevY2, isCompleted);
                        AddLine(midX, midY, x, midY, isCompleted);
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
                    FontSize = 14,
                    Foreground = new SolidColorBrush((Windows.UI.Color)Application.Current.Resources["SystemAccentColor"])
                };
                Canvas.SetLeft(lbl, x);
                Canvas.SetTop(lbl, -10);
                BracketCanvas.Children.Add(lbl);
                colIndex++;
            }
        }

        private FrameworkElement CreateTeamRow(string name, string score, bool isWinner, bool isCompleted)
        {
            var grid = new Grid { Padding = new Thickness(12, 0, 16, 0) };
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var icon = new FontIcon
            {
                Glyph = "&#xE716;",
                FontSize = 14,
                Foreground = isWinner ? new SolidColorBrush((Windows.UI.Color)Application.Current.Resources["SystemAccentColor"]) : new SolidColorBrush(Colors.Gray),
                Margin = new Thickness(0, 0, 12, 0),
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(icon, 0);
            grid.Children.Add(icon);

            var nameBlock = new TextBlock
            {
                Text = name,
                FontSize = 14,
                FontWeight = isWinner ? Microsoft.UI.Text.FontWeights.Bold : Microsoft.UI.Text.FontWeights.Normal,
                Foreground = (isCompleted && !isWinner) ? new SolidColorBrush(Colors.Gray) : new SolidColorBrush(Colors.White),
                VerticalAlignment = VerticalAlignment.Center,
                TextTrimming = TextTrimming.CharacterEllipsis
            };
            
            if (App.CurrentWindow?.Content is FrameworkElement fe && fe.RequestedTheme == ElementTheme.Light)
            {
                nameBlock.Foreground = (isCompleted && !isWinner) ? new SolidColorBrush(Colors.DarkGray) : new SolidColorBrush(Colors.Black);
            }

            Grid.SetColumn(nameBlock, 1);
            grid.Children.Add(nameBlock);

            var scoreBlock = new TextBlock
            {
                Text = score,
                FontSize = 16,
                FontWeight = isWinner ? Microsoft.UI.Text.FontWeights.Bold : Microsoft.UI.Text.FontWeights.SemiBold,
                Foreground = isWinner ? new SolidColorBrush((Windows.UI.Color)Application.Current.Resources["SystemAccentColor"]) : (nameBlock.Foreground),
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(scoreBlock, 2);
            grid.Children.Add(scoreBlock);

            return grid;
        }

        private void AddLine(double x1, double y1, double x2, double y2, bool highlighted)
        {
            var line = new Line
            {
                X1 = x1, Y1 = y1, X2 = x2, Y2 = y2,
                Stroke = highlighted ? new SolidColorBrush((Windows.UI.Color)Application.Current.Resources["SystemAccentColor"]) : new SolidColorBrush(Windows.UI.Color.FromArgb(100, 150, 150, 150)),
                StrokeThickness = highlighted ? 2.5 : 1.5
            };
            BracketCanvas.Children.Add(line);
        }
    }
}
