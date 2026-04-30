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
    public sealed partial class TeamsPage : Page
    {
        public static Team? SelectedTeam { get; set; }
        private Tournament? _tournament;
        private List<Tournament> _allTournaments = new List<Tournament>();

        public TeamsPage()
        {
            InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            _tournament = TournamentsPage.SelectedTournament;

            if (_tournament != null)
            {
                HeaderText.Text = _tournament.Name + " — Teams";
                SubHeaderText.Text = _tournament.Sport + " · " + _tournament.Format;
            }
            else
            {
                HeaderText.Text = "Teams";
                SubHeaderText.Text = "Select a tournament first";
            }

            if (SessionManager.IsAdmin())
            {
                AddButton.Visibility = Visibility.Visible;
            }

            LoadTournamentSelector();
            LoadData();
        }

        private async void LoadTournamentSelector()
        {
            try
            {
                var service = new TournamentService();
                _allTournaments = await service.GetAllAsync();
                TournamentCombo.ItemsSource = _allTournaments;

                // Auto-select the current tournament if one was already picked
                if (_tournament != null)
                {
                    for (int i = 0; i < _allTournaments.Count; i++)
                    {
                        if (_allTournaments[i].Id == _tournament.Id)
                        {
                            TournamentCombo.SelectedIndex = i;
                            break;
                        }
                    }
                }
                else if (_allTournaments.Count > 0)
                {
                    TournamentCombo.SelectedIndex = 0;
                }
            }
            catch (Exception) { }
        }

        private void TournamentCombo_Changed(object sender, SelectionChangedEventArgs e)
        {
            var selected = TournamentCombo.SelectedItem as Tournament;
            if (selected != null)
            {
                _tournament = selected;
                TournamentsPage.SelectedTournament = selected;
                HeaderText.Text = selected.Name + " — Teams";
                SubHeaderText.Text = selected.Sport + " · " + selected.Format;
                LoadData();
            }
        }

        private void ShowNotification(string title, string message, InfoBarSeverity severity)
        {
            NotificationBar.Title = title;
            NotificationBar.Message = message;
            NotificationBar.Severity = severity;
            NotificationBar.IsOpen = true;
        }

        private async void LoadData()
        {
            if (_tournament == null) return;

            try
            {
                LoadingRing.IsActive = true;
                NotificationBar.IsOpen = false;
                var service = new TeamService();
                List<Team> list = await service.GetByTournamentAsync(_tournament.Id!);
                TeamList.ItemsSource = list;
            }
            catch (Exception ex)
            {
                ShowNotification("Error", ex.Message, InfoBarSeverity.Error);
            }
            finally
            {
                LoadingRing.IsActive = false;
            }
        }

        private void TeamList_ItemClick(object sender, ItemClickEventArgs e)
        {
            var team = e.ClickedItem as Team;
            if (team != null)
            {
                SelectedTeam = team;

                // Prepare connected animation
                var container = TeamList.ContainerFromItem(e.ClickedItem) as ListViewItem;
                if (container != null)
                {
                    Microsoft.UI.Xaml.Media.Animation.ConnectedAnimationService.GetForCurrentView()
                        .PrepareToAnimate("ForwardConnectedAnimation", container);
                }

                Frame.Navigate(typeof(PlayersPage));
            }
        }

        private async void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (_tournament == null)
            {
                ShowNotification("Warning", "Please select a tournament first.", InfoBarSeverity.Warning);
                return;
            }

            var panel = new StackPanel { Spacing = 12 };
            var nameBox = new TextBox { Header = "Team Name", PlaceholderText = "e.g. Thunderbolts" };
            var seedBox = new NumberBox { Header = "Seed Rank", Value = 1, Minimum = 0, SpinButtonPlacementMode = NumberBoxSpinButtonPlacementMode.Compact };

            panel.Children.Add(nameBox);
            panel.Children.Add(seedBox);

            var dialog = new ContentDialog
            {
                Title = "Add Team to " + _tournament.Name,
                Content = panel,
                PrimaryButtonText = "Add",
                CloseButtonText = "Cancel",
                DefaultButton = ContentDialogButton.Primary,
                XamlRoot = this.XamlRoot
            };

            var result = await dialog.ShowAsync();

            if (result == ContentDialogResult.Primary && !string.IsNullOrEmpty(nameBox.Text))
            {
                var team = new Team();
                team.TournamentId = _tournament.Id;
                team.Name = nameBox.Text;
                team.SeedRank = (int)seedBox.Value;

                try
                {
                    var service = new TeamService();
                    await service.CreateAsync(team);
                    ShowNotification("Success", $"Added team {team.Name} successfully.", InfoBarSeverity.Success);
                    LoadData();
                }
                catch (Exception ex)
                {
                    ShowNotification("Error", ex.Message, InfoBarSeverity.Error);
                }
            }
        }

        private async void DeleteTeam_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            string? teamId = btn?.Tag?.ToString();
            if (string.IsNullOrEmpty(teamId)) return;

            var confirm = new ContentDialog
            {
                Title = "Delete Team",
                Content = "Are you sure? This will also delete all players and fixtures for this team.",
                PrimaryButtonText = "Delete",
                CloseButtonText = "Cancel",
                DefaultButton = ContentDialogButton.Close,
                XamlRoot = this.XamlRoot
            };

            var result = await confirm.ShowAsync();
            if (result == ContentDialogResult.Primary)
            {
                try
                {
                    LoadingRing.IsActive = true;
                    var service = new TeamService();
                    await service.DeleteAsync(teamId);
                    ShowNotification("Success", "Team deleted successfully.", InfoBarSeverity.Success);
                    AppLogger.Log.Information("Deleted team {Id}", teamId);
                    LoadData();
                }
                catch (Exception ex)
                {
                    AppLogger.Log.Error(ex, "DeleteTeam failed for {Id}", teamId);
                    ShowNotification("Delete failed", ex.Message, InfoBarSeverity.Error);
                }
                finally
                {
                    LoadingRing.IsActive = false;
                }
            }
        }

        private void DeleteTeamButton_Loaded(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            {
                btn.Visibility = SessionManager.IsAdmin() ? Visibility.Visible : Visibility.Collapsed;
            }
        }
    }
}

