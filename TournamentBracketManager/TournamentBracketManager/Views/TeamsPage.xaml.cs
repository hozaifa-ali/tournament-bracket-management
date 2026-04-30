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

        private async void LoadData()
        {
            if (_tournament == null) return;

            try
            {
                LoadingRing.IsActive = true;
                var service = new TeamService();
                List<Team> list = await service.GetByTournamentAsync(_tournament.Id!);
                TeamList.ItemsSource = list;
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

        private void TeamList_ItemClick(object sender, ItemClickEventArgs e)
        {
            var team = e.ClickedItem as Team;
            if (team != null)
            {
                SelectedTeam = team;
                Frame.Navigate(typeof(PlayersPage));
            }
        }

        private async void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (_tournament == null)
            {
                ErrorText.Text = "Please select a tournament first.";
                ErrorText.Visibility = Visibility.Visible;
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
                    LoadData();
                }
                catch (Exception ex)
                {
                    ErrorText.Text = "Error: " + ex.Message;
                    ErrorText.Visibility = Visibility.Visible;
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
                    AppLogger.Log.Information("Deleted team {Id}", teamId);
                    LoadData();
                }
                catch (Exception ex)
                {
                    AppLogger.Log.Error(ex, "DeleteTeam failed for {Id}", teamId);
                    ErrorText.Text = "Delete failed: " + ex.Message;
                    ErrorText.Visibility = Visibility.Visible;
                }
                finally
                {
                    LoadingRing.IsActive = false;
                }
            }
        }

        // Walk the visual tree and show delete buttons for admin users
        private void ShowDeleteButtons()
        {
            if (!SessionManager.IsAdmin()) return;
            ShowDeleteButtonsInPanel(TeamList.ItemsPanelRoot as StackPanel);
        }

        private void ShowDeleteButtonsInPanel(StackPanel? panel)
        {
            if (panel == null) return;
            foreach (var child in panel.Children)
            {
                var container = child as ListViewItem;
                if (container == null) continue;
                FindAndShowDeleteButton(container);
            }
        }

        private void FindAndShowDeleteButton(Microsoft.UI.Xaml.DependencyObject parent)
        {
            int count = Microsoft.UI.Xaml.Media.VisualTreeHelper.GetChildrenCount(parent);
            for (int i = 0; i < count; i++)
            {
                var child = Microsoft.UI.Xaml.Media.VisualTreeHelper.GetChild(parent, i);
                if (child is Button btn && btn.Name == "DeleteTeamButton")
                {
                    btn.Visibility = Visibility.Visible;
                    return;
                }
                FindAndShowDeleteButton(child);
            }
        }
    }
}

