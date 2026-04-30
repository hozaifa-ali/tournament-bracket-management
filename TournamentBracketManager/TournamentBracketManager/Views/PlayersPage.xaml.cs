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
    public sealed partial class PlayersPage : Page
    {
        private Team? _team;
        private List<Tournament> _allTournaments = new List<Tournament>();
        private List<Team> _allTeams = new List<Team>();

        public PlayersPage()
        {
            InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            _team = TeamsPage.SelectedTeam;

            if (_team != null)
            {
                HeaderText.Text = _team.Name + " — Players";
                
                // Play connected animation
                var animation = Microsoft.UI.Xaml.Media.Animation.ConnectedAnimationService.GetForCurrentView()
                    .GetAnimation("ForwardConnectedAnimation");
                if (animation != null)
                {
                    animation.TryStart(HeaderText);
                }
            }

            // Admin can always add; Captain can add to own team only
            if (SessionManager.IsAdmin())
            {
                AddButton.Visibility = Visibility.Visible;
            }
            else if (SessionManager.IsCaptain())
            {
                var user = SessionManager.GetCurrentUser();
                if (user != null && user.TeamId == _team?.Id)
                {
                    AddButton.Visibility = Visibility.Visible;
                }
            }

            LoadTournamentSelector();
        }

        private async void LoadTournamentSelector()
        {
            try
            {
                var service = new TournamentService();
                _allTournaments = await service.GetAllAsync();
                TournamentCombo.ItemsSource = _allTournaments;

                // If a tournament was already selected, pick it
                var currentTournament = TournamentsPage.SelectedTournament;
                if (currentTournament != null)
                {
                    for (int i = 0; i < _allTournaments.Count; i++)
                    {
                        if (_allTournaments[i].Id == currentTournament.Id)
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

        private async void TournamentCombo_Changed(object sender, SelectionChangedEventArgs e)
        {
            var selected = TournamentCombo.SelectedItem as Tournament;
            if (selected == null) return;

            try
            {
                var teamService = new TeamService();
                _allTeams = await teamService.GetByTournamentAsync(selected.Id!);
                TeamCombo.ItemsSource = _allTeams;

                // Auto-select current team if exists
                if (_team != null)
                {
                    for (int i = 0; i < _allTeams.Count; i++)
                    {
                        if (_allTeams[i].Id == _team.Id)
                        {
                            TeamCombo.SelectedIndex = i;
                            break;
                        }
                    }
                }
                else if (_allTeams.Count > 0)
                {
                    TeamCombo.SelectedIndex = 0;
                }
            }
            catch (Exception) { }
        }

        private void TeamCombo_Changed(object sender, SelectionChangedEventArgs e)
        {
            var selected = TeamCombo.SelectedItem as Team;
            if (selected != null)
            {
                _team = selected;
                TeamsPage.SelectedTeam = selected;
                HeaderText.Text = selected.Name + " — Players";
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
            if (_team == null) return;

            try
            {
                LoadingRing.IsActive = true;
                NotificationBar.IsOpen = false;
                var service = new PlayerService();
                List<Player> list = await service.GetByTeamAsync(_team.Id!);
                PlayerList.ItemsSource = list;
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

        private async void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (_team == null)
            {
                ShowNotification("Warning", "Please select a team first.", InfoBarSeverity.Warning);
                return;
            }

            var panel = new StackPanel { Spacing = 12 };
            var nameBox = new TextBox { Header = "Player Name" };
            var posBox = new TextBox { Header = "Position", PlaceholderText = "e.g. Batsman, Striker" };
            var contactBox = new TextBox { Header = "Contact", PlaceholderText = "Phone or email" };

            panel.Children.Add(nameBox);
            panel.Children.Add(posBox);
            panel.Children.Add(contactBox);

            var dialog = new ContentDialog
            {
                Title = "Add Player to " + _team.Name,
                Content = panel,
                PrimaryButtonText = "Add",
                CloseButtonText = "Cancel",
                DefaultButton = ContentDialogButton.Primary,
                XamlRoot = this.XamlRoot
            };

            var result = await dialog.ShowAsync();

            if (result == ContentDialogResult.Primary && !string.IsNullOrEmpty(nameBox.Text))
            {
                var player = new Player();
                player.TeamId = _team.Id;
                player.Name = nameBox.Text;
                player.Position = posBox.Text;
                player.Contact = contactBox.Text;

                try
                {
                    var service = new PlayerService();
                    await service.CreateAsync(player);
                    ShowNotification("Success", $"Added player {player.Name} successfully.", InfoBarSeverity.Success);
                    LoadData();
                }
                catch (Exception ex)
                {
                    ShowNotification("Error", ex.Message, InfoBarSeverity.Error);
                }
            }
        }

        private async void DeletePlayer_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            string? playerId = btn?.Tag?.ToString();
            if (string.IsNullOrEmpty(playerId)) return;

            var confirm = new ContentDialog
            {
                Title = "Delete Player",
                Content = "Remove this player permanently?",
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
                    var service = new PlayerService();
                    await service.DeleteAsync(playerId);
                    ShowNotification("Success", "Player removed successfully.", InfoBarSeverity.Success);
                    AppLogger.Log.Information("Deleted player {Id}", playerId);
                    LoadData();
                }
                catch (Exception ex)
                {
                    AppLogger.Log.Error(ex, "DeletePlayer failed for {Id}", playerId);
                    ShowNotification("Delete failed", ex.Message, InfoBarSeverity.Error);
                }
                finally
                {
                    LoadingRing.IsActive = false;
                }
            }
        }

        private void DeletePlayerButton_Loaded(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            {
                btn.Visibility = SessionManager.IsAdmin() ? Visibility.Visible : Visibility.Collapsed;
            }
        }
    }
}

