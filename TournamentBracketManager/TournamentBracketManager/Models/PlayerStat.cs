using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace TournamentBracketManager.Models
{
    [Table("player_stats")]
    public class PlayerStat : BaseModel
    {
        private string? _id;
        private string? _fixtureId;
        private string? _playerId;
        private int _goalsScored;
        private int _assists;
        private int _runsScored;
        private int _wicketsTaken;
        private int _kills;
        private int _deaths;
        private bool _isMvp;

        [PrimaryKey("id", false)]
        public string? Id { get { return _id; } set { _id = value; } }

        [Column("fixture_id")]
        public string? FixtureId { get { return _fixtureId; } set { _fixtureId = value; } }

        [Column("player_id")]
        public string? PlayerId { get { return _playerId; } set { _playerId = value; } }

        [Column("goals_scored")]
        public int GoalsScored { get { return _goalsScored; } set { _goalsScored = value; } }

        [Column("assists")]
        public int Assists { get { return _assists; } set { _assists = value; } }

        [Column("runs_scored")]
        public int RunsScored { get { return _runsScored; } set { _runsScored = value; } }

        [Column("wickets_taken")]
        public int WicketsTaken { get { return _wicketsTaken; } set { _wicketsTaken = value; } }

        [Column("kills")]
        public int Kills { get { return _kills; } set { _kills = value; } }

        [Column("deaths")]
        public int Deaths { get { return _deaths; } set { _deaths = value; } }

        [Column("is_mvp")]
        public bool IsMvp { get { return _isMvp; } set { _isMvp = value; } }

        // ── Getter / Setter methods ──

        public string? GetId() { return _id; }
        public void SetId(string? value) { _id = value; }

        public string? GetFixtureId() { return _fixtureId; }
        public void SetFixtureId(string? value) { _fixtureId = value; }

        public string? GetPlayerId() { return _playerId; }
        public void SetPlayerId(string? value) { _playerId = value; }

        public int GetGoalsScored() { return _goalsScored; }
        public void SetGoalsScored(int value) { _goalsScored = value; }

        public int GetAssists() { return _assists; }
        public void SetAssists(int value) { _assists = value; }

        public int GetRunsScored() { return _runsScored; }
        public void SetRunsScored(int value) { _runsScored = value; }

        public int GetWicketsTaken() { return _wicketsTaken; }
        public void SetWicketsTaken(int value) { _wicketsTaken = value; }

        public int GetKills() { return _kills; }
        public void SetKills(int value) { _kills = value; }

        public int GetDeaths() { return _deaths; }
        public void SetDeaths(int value) { _deaths = value; }

        public bool GetIsMvp() { return _isMvp; }
        public void SetIsMvp(bool value) { _isMvp = value; }
    }
}
