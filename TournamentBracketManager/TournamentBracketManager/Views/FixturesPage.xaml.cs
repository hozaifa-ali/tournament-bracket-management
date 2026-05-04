using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using TournamentBracketManager.Helpers;
using TournamentBracketManager.Models;
using TournamentBracketManager.Services;
using System;
using System.Collections.Generic;

namespace TournamentBracketManager.Views
{
    public sealed partial class FixturesPage : Page
    {
        private List<Tournament> _tournaments = new List<Tournament>();
        private List<Team> _teams = new List<Team>();

        public FixturesPage()
        {
            InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (SessionManager.IsAdmin())
            {
                AdminGenerationPanel.Visibility = Visibility.Visible;
                StartDatePicker.Date = DateTimeOffset.Now;
            }

            LoadTournaments();
        }

        private void ShowNotification(string title, string message, InfoBarSeverity severity)
        {
            NotificationBar.Title = title;
            NotificationBar.Message = message;
            NotificationBar.Severity = severity;
            NotificationBar.IsOpen = true;
        }

        private async void LoadTournaments()
        {
            try
            {
                var service = new TournamentService();
                _tournaments = await service.GetAllAsync();
                TournamentCombo.ItemsSource = _tournaments;

                if (_tournaments.Count > 0)
                {
                    TournamentCombo.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                ShowNotification("Error", ex.Message, InfoBarSeverity.Error);
            }
        }

        private void TournamentCombo_Changed(object sender, SelectionChangedEventArgs e)
        {
            var selected = TournamentCombo.SelectedItem as Tournament;
            if (selected != null && !string.IsNullOrEmpty(selected.StartDate))
            {
                if (DateTimeOffset.TryParse(selected.StartDate, out DateTimeOffset dto))
                {
                    StartDatePicker.Date = dto;
                }
            }
            LoadFixtures();
        }

        private bool _isLoading = false;

        private async void LoadFixtures()
        {
            if (_isLoading) return;
            _isLoading = true;

            var selected = TournamentCombo.SelectedItem as Tournament;
            if (selected == null)
            {
                _isLoading = false;
                return;
            }

            try
            {
                LoadingRing.IsActive = true;

                // Load teams for name lookup
                var teamService = new TeamService();
                _teams = await teamService.GetByTournamentAsync(selected.Id!);

                var fixtureService = new FixtureService();
                List<Fixture> fixtures = await fixtureService.GetByTournamentAsync(selected.Id!);

                // Resolve names
                foreach (var f in fixtures)
                {
                    foreach (var t in _teams)
                    {
                        if (t.Id == f.TeamAId) f.TeamAName = t.Name ?? "Team A";
                        if (t.Id == f.TeamBId) f.TeamBName = t.Name ?? "Team B";
                    }
                    f.SportName = selected.Sport ?? "Sport";
                }

                FixtureList.ItemsSource = fixtures;
            }
            catch (Exception ex)
            {
                ShowNotification("Error", ex.Message, InfoBarSeverity.Error);
            }
            finally
            {
                LoadingRing.IsActive = false;
                _isLoading = false;
            }
        }

        private async void GenerateButton_Click(object sender, RoutedEventArgs e)
        {
            if (_isLoading) return;
            _isLoading = true;

            var selected = TournamentCombo.SelectedItem as Tournament;
            if (selected == null)
            {
                _isLoading = false;
                return;
            }

            try
            {
                LoadingRing.IsActive = true;

                var teamService = new TeamService();
                List<Team> teams = await teamService.GetByTournamentAsync(selected.Id!);

                if (teams.Count < 2)
                {
                    ShowNotification("Warning", "Need at least 2 teams to generate fixtures.", InfoBarSeverity.Warning);
                    LoadingRing.IsActive = false;
                    _isLoading = false;
                    return;
                }

                // Get date and interval from UI
                DateTimeOffset startDate = StartDatePicker.Date ?? DateTimeOffset.Now;
                int interval = 1;
                if (IntervalCombo.SelectedItem is ComboBoxItem item && item.Tag != null)
                {
                    int.TryParse(item.Tag.ToString(), out interval);
                }

                List<Fixture> fixtures;
                if (selected.Format == "RoundRobin")
                {
                    fixtures = FormatHelper.GenerateRoundRobin(selected.Id!, teams, startDate, interval);
                }
                else
                {
                    fixtures = FormatHelper.GenerateSingleElimination(selected.Id!, teams, startDate, interval);
                }

                var fixtureService = new FixtureService();
                foreach (var fixture in fixtures)
                {
                    await fixtureService.CreateAsync(fixture);
                }

                LoadFixtures();
            }
            catch (Exception ex)
            {
                ShowNotification("Error", ex.Message, InfoBarSeverity.Error);
            }
            finally
            {
                LoadingRing.IsActive = false;
                _isLoading = false;
            }
        }

        private async void FixtureList_ItemClick(object sender, ItemClickEventArgs e)
        {
            // Only admin/referee can enter results
            if (!SessionManager.IsReferee()) return;

            var fixture = e.ClickedItem as Fixture;
            if (fixture == null) return;
            if (fixture.IsBye) return;

            var selected = TournamentCombo.SelectedItem as Tournament;
            if (selected == null) return;

            // List to hold player stats entered in sub-dialog
            var playerStatService = new PlayerStatService();
            List<PlayerStat> matchPlayerStats = await playerStatService.GetByFixtureAsync(fixture.Id!);

            // Build sport-specific result dialog
            var panel = new StackPanel { Spacing = 12, Padding = new Thickness(0, 0, 24, 0) };

            // Find team names
            string teamAName = fixture.TeamAId ?? "Team A";
            string teamBName = fixture.TeamBId ?? "Team B";
            foreach (var t in _teams)
            {
                if (t.Id == fixture.TeamAId) teamAName = t.Name ?? teamAName;
                if (t.Id == fixture.TeamBId) teamBName = t.Name ?? teamBName;
            }

            panel.Children.Add(new TextBlock
            {
                Text = teamAName + " vs " + teamBName,
                Style = (Style)Application.Current.Resources["SubtitleTextBlockStyle"]
            });

            // Sport-specific fields
            NumberBox? fieldA1 = null, fieldA2 = null, fieldB1 = null, fieldB2 = null;

            // Fetch existing result if completed
            Result? existingResult = null;
            if (fixture.Id != null)
            {
                var resultService = new ResultService();
                existingResult = await resultService.GetByFixtureAsync(fixture.Id);
            }

            if (selected.Sport == "Football")
            {
                fieldA1 = new NumberBox { Header = teamAName + " — Goals", Value = existingResult?.GoalsA ?? 0, Minimum = 0 };
                fieldB1 = new NumberBox { Header = teamBName + " — Goals", Value = existingResult?.GoalsB ?? 0, Minimum = 0 };
                fieldA2 = new NumberBox { Header = teamAName + " — Cards", Value = existingResult?.CardsA ?? 0, Minimum = 0 };
                fieldB2 = new NumberBox { Header = teamBName + " — Cards", Value = existingResult?.CardsB ?? 0, Minimum = 0 };
            }
            else if (selected.Sport == "Cricket")
            {
                fieldA1 = new NumberBox { Header = teamAName + " — Runs", Value = existingResult?.RunsA ?? 0, Minimum = 0 };
                fieldB1 = new NumberBox { Header = teamBName + " — Runs", Value = existingResult?.RunsB ?? 0, Minimum = 0 };
                fieldA2 = new NumberBox { Header = teamAName + " — Wickets", Value = existingResult?.WicketsA ?? 0, Minimum = 0 };
                fieldB2 = new NumberBox { Header = teamBName + " — Wickets", Value = existingResult?.WicketsB ?? 0, Minimum = 0 };
            }
            else // Esports
            {
                fieldA1 = new NumberBox { Header = teamAName + " — Kills", Value = existingResult?.KillsA ?? 0, Minimum = 0 };
                fieldB1 = new NumberBox { Header = teamBName + " — Kills", Value = existingResult?.KillsB ?? 0, Minimum = 0 };
                fieldA2 = new NumberBox { Header = teamAName + " — Score", Value = existingResult?.EscoreA ?? 0, Minimum = 0 };
                fieldB2 = new NumberBox { Header = teamBName + " — Score", Value = existingResult?.EscoreB ?? 0, Minimum = 0 };
            }

            panel.Children.Add(fieldA1);
            panel.Children.Add(fieldB1);
            panel.Children.Add(fieldA2);
            panel.Children.Add(fieldB2);

            // Fetch players for both teams
            var playerService = new PlayerService();
            var teamA_Players = await playerService.GetByTeamAsync(fixture.TeamAId!);
            var teamB_Players = await playerService.GetByTeamAsync(fixture.TeamBId!);

            // Function to build player stat rows
            var buildPlayerRows = new Func<List<Player>, StackPanel>((players) =>
            {
                var pPanel = new StackPanel { Spacing = 8 };
                foreach (var player in players)
                {
                    var row = new Grid();
                    row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(70) });
                    row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(70) });
                    row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                    row.ColumnSpacing = 8;

                    var name = new TextBlock { Text = player.Name, VerticalAlignment = VerticalAlignment.Center, FontSize = 12 };
                    Grid.SetColumn(name, 0);

                    PlayerStat? existing = null;
                    foreach (var s in matchPlayerStats) if (s.PlayerId == player.Id) existing = s;

                    NumberBox nb1 = new NumberBox { Value = 0, SmallChange = 1, FontSize = 12 };
                    NumberBox nb2 = new NumberBox { Value = 0, SmallChange = 1, FontSize = 12 };

                    if (selected.Sport == "Football") { nb1.Value = existing?.GoalsScored ?? 0; nb2.Value = existing?.Assists ?? 0; }
                    else if (selected.Sport == "Cricket") { nb1.Value = existing?.RunsScored ?? 0; nb2.Value = existing?.WicketsTaken ?? 0; }
                    else { nb1.Value = existing?.Kills ?? 0; nb2.Value = existing?.Deaths ?? 0; }

                    Grid.SetColumn(nb1, 1); Grid.SetColumn(nb2, 2);
                    var mvpCheck = new CheckBox { IsChecked = existing?.IsMvp ?? false, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetColumn(mvpCheck, 3);

                    row.Children.Add(name); row.Children.Add(nb1); row.Children.Add(nb2); row.Children.Add(mvpCheck);
                    row.Tag = player.Id;
                    pPanel.Children.Add(row);
                }
                return pPanel;
            });

            // Add Player Stats Expanders
            var expanderA = new Expander { Header = teamAName + " — Player Stats", HorizontalAlignment = HorizontalAlignment.Stretch };
            var scrollA = new ScrollViewer { Content = buildPlayerRows(teamA_Players), MaxHeight = 200 };
            expanderA.Content = scrollA;
            panel.Children.Add(expanderA);

            var expanderB = new Expander { Header = teamBName + " — Player Stats", HorizontalAlignment = HorizontalAlignment.Stretch };
            var scrollB = new ScrollViewer { Content = buildPlayerRows(teamB_Players), MaxHeight = 200 };
            expanderB.Content = scrollB;
            panel.Children.Add(expanderB);

            // Winner selection
            var winnerRadio = new RadioButtons { Header = "Winner" };
            winnerRadio.Items.Add(teamAName + " Wins");
            winnerRadio.Items.Add(teamBName + " Wins");
            winnerRadio.Items.Add("Draw");
            winnerRadio.SelectedIndex = 0;
            if (existingResult != null)
            {
                if (existingResult.WinnerId == fixture.TeamAId) winnerRadio.SelectedIndex = 0;
                else if (existingResult.WinnerId == fixture.TeamBId) winnerRadio.SelectedIndex = 1;
                else winnerRadio.SelectedIndex = 2;
            }
            panel.Children.Add(winnerRadio);

            // Dispute checkbox
            var disputeCheck = new CheckBox { Content = "Flag as Disputed", IsChecked = existingResult?.IsDisputed ?? false };
            panel.Children.Add(disputeCheck);

            var dialog = new ContentDialog
            {
                Title = "Enter Result",
                Content = new ScrollViewer { Content = panel, MaxHeight = 600, MinWidth = 450 },
                PrimaryButtonText = "Submit",
                CloseButtonText = "Cancel",
                DefaultButton = ContentDialogButton.Primary,
                XamlRoot = this.XamlRoot
            };

            var dialogResult = await dialog.ShowAsync();

            if (dialogResult == ContentDialogResult.Primary)
            {
                var result = existingResult ?? new Result();
                result.FixtureId = fixture.Id;

                // Set winner
                int winnerIndex = winnerRadio.SelectedIndex;
                if (winnerIndex == 0)
                {
                    result.WinnerId = fixture.TeamAId;
                    result.IsDraw = false;
                }
                else if (winnerIndex == 1)
                {
                    result.WinnerId = fixture.TeamBId;
                    result.IsDraw = false;
                }
                else
                {
                    result.WinnerId = null;
                    result.IsDraw = true;
                }

                // Set sport-specific values
                if (selected.Sport == "Football")
                {
                    result.GoalsA = (int)fieldA1!.Value;
                    result.GoalsB = (int)fieldB1!.Value;
                    result.CardsA = (int)fieldA2!.Value;
                    result.CardsB = (int)fieldB2!.Value;
                }
                else if (selected.Sport == "Cricket")
                {
                    result.RunsA = (int)fieldA1!.Value;
                    result.RunsB = (int)fieldB1!.Value;
                    result.WicketsA = (int)fieldA2!.Value;
                    result.WicketsB = (int)fieldB2!.Value;
                }
                else
                {
                    result.KillsA = (int)fieldA1!.Value;
                    result.KillsB = (int)fieldB1!.Value;
                    result.EscoreA = (int)fieldA2!.Value;
                    result.EscoreB = (int)fieldB2!.Value;
                }

                result.IsDisputed = disputeCheck.IsChecked == true;

                var user = SessionManager.GetCurrentUser();
                if (user != null) result.EnteredBy = user.Id;

                try
                {
                    var resultService = new ResultService();
                    if (existingResult != null)
                    {
                        await resultService.UpdateAsync(result);
                    }
                    else
                    {
                        await resultService.InsertAsync(result);
                    }

                    // Save player stats (Gathered from the Expanders in the panel)
                    var allStatsToSave = new List<PlayerStat>();
                    var processExpander = new Action<Expander>((ex) =>
                    {
                        var scroll = ex.Content as ScrollViewer;
                        var pPanel = scroll?.Content as StackPanel;
                        if (pPanel != null)
                        {
                            foreach (var child in pPanel.Children)
                            {
                                if (child is Grid row && row.Tag is string playerId)
                                {
                                    var stat = new PlayerStat { FixtureId = fixture.Id, PlayerId = playerId };
                                    var n1 = row.Children[1] as NumberBox;
                                    var n2 = row.Children[2] as NumberBox;
                                    var mvp = row.Children[3] as CheckBox;

                                    if (selected.Sport == "Football") { stat.GoalsScored = (int)n1!.Value; stat.Assists = (int)n2!.Value; }
                                    else if (selected.Sport == "Cricket") { stat.RunsScored = (int)n1!.Value; stat.WicketsTaken = (int)n2!.Value; }
                                    else { stat.Kills = (int)n1!.Value; stat.Deaths = (int)n2!.Value; }
                                    stat.IsMvp = mvp!.IsChecked == true;
                                    allStatsToSave.Add(stat);
                                }
                            }
                        }
                    });

                    processExpander(expanderA);
                    processExpander(expanderB);

                    foreach (var ps in allStatsToSave)
                    {
                        await playerStatService.UpsertAsync(ps);
                    }

                    ShowNotification("Success", "Result and player stats saved successfully.", InfoBarSeverity.Success);
                    LoadFixtures();
                }
                catch (Exception ex)
                {
                    ShowNotification("Error", ex.Message, InfoBarSeverity.Error);
                }
            }
        }
    }
}
