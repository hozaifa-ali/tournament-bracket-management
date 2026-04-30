using TournamentBracketManager.Models;

namespace TournamentBracketManager.Helpers
{
    public static class SessionManager
    {
        private static AppUser? _currentUser;

        public static AppUser? CurrentUser
        {
            get { return _currentUser; }
            set { _currentUser = value; }
        }

        public static AppUser? GetCurrentUser() { return _currentUser; }
        public static void SetCurrentUser(AppUser? user) { _currentUser = user; }

        public static bool IsAdmin()
        {
            if (_currentUser == null || string.IsNullOrEmpty(_currentUser.Role)) return false;
            return _currentUser.Role.Equals("Admin", System.StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsReferee()
        {
            if (_currentUser == null || string.IsNullOrEmpty(_currentUser.Role)) return false;
            return _currentUser.Role.Equals("Referee", System.StringComparison.OrdinalIgnoreCase) || IsAdmin();
        }

        public static bool IsCaptain()
        {
            if (_currentUser == null || string.IsNullOrEmpty(_currentUser.Role)) return false;
            return _currentUser.Role.Equals("TeamCaptain", System.StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsLoggedIn()
        {
            return _currentUser != null;
        }

        public static void Logout()
        {
            _currentUser = null;
        }
    }
}
