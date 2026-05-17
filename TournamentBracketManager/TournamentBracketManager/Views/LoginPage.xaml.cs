using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using TournamentBracketManager.Helpers;
using TournamentBracketManager.Services;

namespace TournamentBracketManager.Views
{
    public sealed partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            // Fire the premium reveal animation
            LoginLogoRevealStoryboard.Begin();
            LoginLogoBreathStoryboard.Begin();
        }

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            ErrorBar.IsOpen = false;

            string username = UsernameBox.Text.Trim();
            string password = PasswordBox.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ErrorBar.Message = "Please enter both username and password.";
                ErrorBar.IsOpen = true;
                return;
            }

            try
            {
                LoadingRing.IsActive = true;
                LoginButton.IsEnabled = false;
                SignupLink.IsEnabled = false;

                AppLogger.Log.Information("Login attempt for user: {Username}", username);

                var userService = new UserService();
                var user = await userService.LoginAsync(username, password);

                if (user != null)
                {
                    AppLogger.Log.Information("Login SUCCESS — user: {Username}, role: {Role}", username, user.Role);
                    SessionManager.SetCurrentUser(user);

                    var mainWindow = App.CurrentWindow;
                    if (mainWindow != null)
                    {
                        mainWindow.ShowNavigation();
                    }
                }
                else
                {
                    AppLogger.Log.Warning("Login FAILED — invalid credentials for: {Username}", username);
                    ErrorBar.Message = "Invalid username or password.";
                    ErrorBar.IsOpen = true;
                }
            }
            catch (System.Exception ex)
            {
                AppLogger.Log.Error(ex, "Login error for user: {Username}", username);
                ErrorBar.Message = "Connection error: " + ex.Message;
                ErrorBar.IsOpen = true;
            }
            finally
            {
                LoadingRing.IsActive = false;
                LoginButton.IsEnabled = true;
                SignupLink.IsEnabled = true;
            }
        }

        private void SignupLink_Click(object sender, RoutedEventArgs e)
        {
            AppLogger.Log.Information("Navigating to SignupPage");
            Frame.Navigate(typeof(SignupPage));
        }
    }
}
