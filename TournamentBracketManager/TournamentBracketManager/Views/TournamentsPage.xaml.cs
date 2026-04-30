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
    public sealed partial class TournamentsPage : Page
    {
        // Static field to pass selected tournament to TeamsPage
        public static Tournament? SelectedTournament { get; set; }

        public TournamentsPage()
        {
            InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            // Role-based visibility
            if (SessionManager.IsAdmin())
            {
                AddButton.Visibility = Visibility.Visible;
            }

            LoadData();
        }

        private async void LoadData()
        {
            try
            {
                LoadingRing.IsActive = true;
                var service = new TournamentService();
                List<Tournament> list = await service.GetAllAsync();
                TournamentList.ItemsSource = list;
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

        private void TournamentList_ItemClick(object sender, ItemClickEventArgs e)
        {
            var tournament = e.ClickedItem as Tournament;
            if (tournament != null)
            {
                SelectedTournament = tournament;
                Frame.Navigate(typeof(TeamsPage));
            }
        }

        private async void AddButton_Click(object sender, RoutedEventArgs e)
        {
            // Build the dialog content
            var panel = new StackPanel { Spacing = 12 };

            var nameBox = new TextBox { Header = "Tournament Name", PlaceholderText = "e.g. Spring Cup 2025" };

            var sportBox = new ComboBox { Header = "Sport", HorizontalAlignment = HorizontalAlignment.Stretch };
            sportBox.Items.Add("Cricket");
            sportBox.Items.Add("Football");
            sportBox.Items.Add("Esports");
            sportBox.SelectedIndex = 0;

            var formatBox = new ComboBox { Header = "Format", HorizontalAlignment = HorizontalAlignment.Stretch };
            formatBox.Items.Add("SingleElimination");
            formatBox.Items.Add("DoubleElimination");
            formatBox.Items.Add("RoundRobin");
            formatBox.Items.Add("GroupStageKnockout");
            formatBox.SelectedIndex = 0;

            var startDate = new DatePicker { Header = "Start Date" };
            var endDate = new DatePicker { Header = "End Date" };

            panel.Children.Add(nameBox);
            panel.Children.Add(sportBox);
            panel.Children.Add(formatBox);
            panel.Children.Add(startDate);
            panel.Children.Add(endDate);

            var dialog = new ContentDialog
            {
                Title = "New Tournament",
                Content = panel,
                PrimaryButtonText = "Create",
                CloseButtonText = "Cancel",
                DefaultButton = ContentDialogButton.Primary,
                XamlRoot = this.XamlRoot
            };

            var result = await dialog.ShowAsync();

            if (result == ContentDialogResult.Primary)
            {
                if (string.IsNullOrEmpty(nameBox.Text)) return;

                var tournament = new Tournament();
                tournament.Name = nameBox.Text;
                tournament.Sport = sportBox.SelectedItem.ToString();
                tournament.Format = formatBox.SelectedItem.ToString();
                tournament.Status = "Upcoming";
                tournament.StartDate = startDate.Date.ToString("yyyy-MM-dd");
                tournament.EndDate = endDate.Date.ToString("yyyy-MM-dd");

                try
                {
                    var service = new TournamentService();
                    await service.CreateAsync(tournament);
                    LoadData(); // Refresh list
                }
                catch (Exception ex)
                {
                    ErrorText.Text = "Error creating: " + ex.Message;
                    ErrorText.Visibility = Visibility.Visible;
                }
            }
        }
    }
}
