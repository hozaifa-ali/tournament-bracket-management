using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using TournamentBracketManager.Helpers;
using TournamentBracketManager.Models;

namespace TournamentBracketManager.Views
{
    public sealed partial class SignupPage : Page
    {
        public SignupPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            // Fire the premium reveal animation
            SignupLogoRevealStoryboard.Begin();
            SignupLogoBreathStoryboard.Begin();
        }

        private async void CreateAccountButton_Click(object sender, RoutedEventArgs e)
        {
            StatusBar.IsOpen = false;

            string username = UsernameBox.Text.Trim();
            string password = PasswordBox.Password;
            string confirm = ConfirmPasswordBox.Password;

            // --- Validation ---
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                StatusBar.Severity = InfoBarSeverity.Error;
                StatusBar.Title = "Sign Up Failed";
                StatusBar.Message = "Username and password cannot be empty.";
                StatusBar.IsOpen = true;
                return;
            }

            if (username.Length < 3)
            {
                StatusBar.Severity = InfoBarSeverity.Error;
                StatusBar.Title = "Sign Up Failed";
                StatusBar.Message = "Username must be at least 3 characters.";
                StatusBar.IsOpen = true;
                return;
            }

            if (password.Length < 4)
            {
                StatusBar.Severity = InfoBarSeverity.Error;
                StatusBar.Title = "Sign Up Failed";
                StatusBar.Message = "Password must be at least 4 characters.";
                StatusBar.IsOpen = true;
                return;
            }

            if (password != confirm)
            {
                StatusBar.Severity = InfoBarSeverity.Error;
                StatusBar.Title = "Sign Up Failed";
                StatusBar.Message = "Passwords do not match.";
                StatusBar.IsOpen = true;
                return;
            }

            try
            {
                LoadingRing.IsActive = true;
                CreateAccountButton.IsEnabled = false;
                BackToLoginButton.IsEnabled = false;

                var client = await SupabaseClientProvider.GetClientAsync();

                // Check if username already taken
                var existing = await client.From<AppUser>()
                    .Filter("username", Supabase.Postgrest.Constants.Operator.Equals, username)
                    .Get();

                if (existing?.Models != null && existing.Models.Count > 0)
                {
                    StatusBar.Severity = InfoBarSeverity.Error;
                    StatusBar.Title = "Sign Up Failed";
                    StatusBar.Message = "That username is already taken. Please choose another.";
                    StatusBar.IsOpen = true;
                    return;
                }

                // Create new Viewer account in Supabase
                var newUser = new AppUser
                {
                    Username = username,
                    Password = password,
                    Role = "Viewer"
                };

                var response = await client.From<AppUser>().Insert(newUser);

                if (response?.Models != null && response.Models.Count > 0)
                {
                    // Success — auto-login and navigate to dashboard
                    SessionManager.SetCurrentUser(response.Models[0]);

                    var mainWindow = App.CurrentWindow;
                    if (mainWindow != null)
                    {
                        mainWindow.ShowNavigation();
                    }
                }
                else
                {
                    StatusBar.Severity = InfoBarSeverity.Error;
                    StatusBar.Title = "Sign Up Failed";
                    StatusBar.Message = "Could not create account. Please try again.";
                    StatusBar.IsOpen = true;
                }
            }
            catch (System.Exception ex)
            {
                StatusBar.Severity = InfoBarSeverity.Error;
                StatusBar.Title = "Connection Error";
                StatusBar.Message = ex.Message;
                StatusBar.IsOpen = true;
            }
            finally
            {
                LoadingRing.IsActive = false;
                CreateAccountButton.IsEnabled = true;
                BackToLoginButton.IsEnabled = true;
            }
        }

        private void BackToLoginButton_Click(object sender, RoutedEventArgs e)
        {
            // Navigate back to LoginPage inside the same LoginFrame
            Frame.Navigate(typeof(LoginPage));
        }
    }
}
