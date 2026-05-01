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
                GenerateButton.Visibility = Visibility.Visible;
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

                List<Fixture> fixtures;
                if (selected.Format == "RoundRobin")
                {
                    fixtures = FormatHelper.GenerateRoundRobin(selected.Id!, teams);
                }
                else
                {
                    fixtures = FormatHelper.GenerateSingleElimination(selected.Id!, teams);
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

            // Build sport-specific result dialog
            var panel = new StackPanel { Spacing = 12 };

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
                Content = new ScrollViewer { Content = panel, MaxHeight = 500 },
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
                    ShowNotification("Success", "Result saved successfully.", InfoBarSeverity.Success);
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
