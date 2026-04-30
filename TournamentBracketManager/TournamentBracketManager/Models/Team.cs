using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace TournamentBracketManager.Models
{
    [Table("teams")]
    public class Team : BaseModel
    {
        private string? _id;
        private string? _tournamentId;
        private string? _name;
        private int _seedRank;

        [PrimaryKey("id", false)]
        public string? Id { get { return _id; } set { _id = value; } }

        [Column("tournament_id")]
        public string? TournamentId { get { return _tournamentId; } set { _tournamentId = value; } }

        [Column("name")]
        public string? Name { get { return _name; } set { _name = value; } }

        [Column("seed_rank")]
        public int SeedRank { get { return _seedRank; } set { _seedRank = value; } }

        // ── Getter / Setter methods ──

        public string? GetId() { return _id; }
        public void SetId(string? value) { _id = value; }

        public string? GetName() { return _name; }
        public void SetName(string? value) { _name = value; }

        public string? GetTournamentId() { return _tournamentId; }
        public void SetTournamentId(string? value) { _tournamentId = value; }

        public int GetSeedRank() { return _seedRank; }
        public void SetSeedRank(int value) { _seedRank = value; }
    }
}
