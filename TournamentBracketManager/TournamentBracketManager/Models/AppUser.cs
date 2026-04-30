using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace TournamentBracketManager.Models
{
    [Table("app_users")]
    public class AppUser : BaseModel
    {
        private string? _id;
        private string? _username;
        private string? _password;
        private string? _role;
        private string? _teamId;

        [PrimaryKey("id", false)]
        public string? Id { get { return _id; } set { _id = value; } }

        [Column("username")]
        public string? Username { get { return _username; } set { _username = value; } }

        [Column("password")]
        public string? Password { get { return _password; } set { _password = value; } }

        [Column("role")]
        public string? Role { get { return _role; } set { _role = value; } }

        [Column("team_id")]
        public string? TeamId { get { return _teamId; } set { _teamId = value; } }

        // ── Getter / Setter methods ──
        public string? GetId() { return _id; }
        public void SetId(string? value) { _id = value; }
        public string? GetUsername() { return _username; }
        public void SetUsername(string? value) { _username = value; }
        public string? GetPassword() { return _password; }
        public void SetPassword(string? value) { _password = value; }
        public string? GetRole() { return _role; }
        public void SetRole(string? value) { _role = value; }
        public string? GetTeamId() { return _teamId; }
        public void SetTeamId(string? value) { _teamId = value; }
    }
}
