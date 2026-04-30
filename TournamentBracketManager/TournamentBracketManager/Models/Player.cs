using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace TournamentBracketManager.Models
{
    [Table("players")]
    public class Player : BaseModel
    {
        private string? _id;
        private string? _teamId;
        private string? _name;
        private string? _position;
        private string? _contact;

        [PrimaryKey("id", false)]
        public string? Id { get { return _id; } set { _id = value; } }

        [Column("team_id")]
        public string? TeamId { get { return _teamId; } set { _teamId = value; } }

        [Column("name")]
        public string? Name { get { return _name; } set { _name = value; } }

        [Column("position")]
        public string? Position { get { return _position; } set { _position = value; } }

        [Column("contact")]
        public string? Contact { get { return _contact; } set { _contact = value; } }

        // ── Getter / Setter methods ──

        public string? GetId() { return _id; }
        public void SetId(string? value) { _id = value; }

        public string? GetTeamId() { return _teamId; }
        public void SetTeamId(string? value) { _teamId = value; }

        public string? GetName() { return _name; }
        public void SetName(string? value) { _name = value; }

        public string? GetPosition() { return _position; }
        public void SetPosition(string? value) { _position = value; }

        public string? GetContact() { return _contact; }
        public void SetContact(string? value) { _contact = value; }
    }
}
