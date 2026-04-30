using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace TournamentBracketManager.Models
{
    [Table("standings")]
    public class Standing : BaseModel
    {
        private string? _id;
        private string? _tournamentId;
        private string? _teamId;
        private int _played;
        private int _wins;
        private int _draws;
        private int _losses;
        private int _points;
        private int _goalDiff;

        [PrimaryKey("id", false)]
        public string? Id { get { return _id; } set { _id = value; } }

        [Column("tournament_id")]
        public string? TournamentId { get { return _tournamentId; } set { _tournamentId = value; } }

        [Column("team_id")]
        public string? TeamId { get { return _teamId; } set { _teamId = value; } }

        [Column("played")]
        public int Played { get { return _played; } set { _played = value; } }

        [Column("wins")]
        public int Wins { get { return _wins; } set { _wins = value; } }

        [Column("draws")]
        public int Draws { get { return _draws; } set { _draws = value; } }

        [Column("losses")]
        public int Losses { get { return _losses; } set { _losses = value; } }

        [Column("points")]
        public int Points { get { return _points; } set { _points = value; } }

        [Column("goal_diff")]
        public int GoalDiff { get { return _goalDiff; } set { _goalDiff = value; } }

        // ── Getter / Setter methods ──

        public string? GetId() { return _id; }
        public void SetId(string? value) { _id = value; }

        public string? GetTournamentId() { return _tournamentId; }
        public void SetTournamentId(string? value) { _tournamentId = value; }

        public string? GetTeamId() { return _teamId; }
        public void SetTeamId(string? value) { _teamId = value; }

        public int GetPlayed() { return _played; }
        public void SetPlayed(int value) { _played = value; }

        public int GetWins() { return _wins; }
        public void SetWins(int value) { _wins = value; }

        public int GetDraws() { return _draws; }
        public void SetDraws(int value) { _draws = value; }

        public int GetLosses() { return _losses; }
        public void SetLosses(int value) { _losses = value; }

        public int GetPoints() { return _points; }
        public void SetPoints(int value) { _points = value; }

        public int GetGoalDiff() { return _goalDiff; }
        public void SetGoalDiff(int value) { _goalDiff = value; }
    }
}
