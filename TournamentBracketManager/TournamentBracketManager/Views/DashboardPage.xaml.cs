using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using TournamentBracketManager.Helpers;
using TournamentBracketManager.Services;
using TournamentBracketManager.Models;
using System;
using System.Collections.Generic;

namespace TournamentBracketManager.Views
{
    public sealed partial class DashboardPage : Page
    {
        public DashboardPage()
        {
            InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            // Set welcome text
            var user = SessionManager.GetCurrentUser();
            if (user != null)
            {
                WelcomeText.Text = "Hello, " + user.Username + "!";
                RoleText.Text = "Logged in as";
                RoleBadgeText.Text = user.Role ?? "User";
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

                int total = 0;
                int ongoing = 0;
                int upcoming = 0;

                foreach (var t in list)
                {
                    total++;
                    if (t.Status == "Ongoing") ongoing++;
                    if (t.Status == "Upcoming") upcoming++;
                }

                TotalCount.Text = total.ToString();
                OngoingCount.Text = ongoing.ToString();
                UpcomingCount.Text = upcoming.ToString();
            }
            catch (Exception ex)
            {
                ErrorText.Text = "Error: " + ex.Message;
                ErrorText.Visibility = Microsoft.UI.Xaml.Visibility.Visible;
            }
            finally
            {
                LoadingRing.IsActive = false;
            }
        }
    }
}
