using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace TournamentBracketManager.Models
{
    [Table("results")]
    public class Result : BaseModel
    {
        private string? _id;
        private string? _fixtureId;
        private string? _winnerId;
        private bool _isDraw;
        private int? _goalsA;
        private int? _goalsB;
        private int? _cardsA;
        private int? _cardsB;
        private int? _runsA;
        private int? _runsB;
        private int? _wicketsA;
        private int? _wicketsB;
        private int? _killsA;
        private int? _killsB;
        private int? _escoreA;
        private int? _escoreB;
        private string? _notes;
        private bool _isDisputed;
        private string? _enteredBy;

        [PrimaryKey("id", false)]
        public string? Id { get { return _id; } set { _id = value; } }

        [Column("fixture_id")]
        public string? FixtureId { get { return _fixtureId; } set { _fixtureId = value; } }

        [Column("winner_id")]
        public string? WinnerId { get { return _winnerId; } set { _winnerId = value; } }

        [Column("is_draw")]
        public bool IsDraw { get { return _isDraw; } set { _isDraw = value; } }

        // ── Football fields ──
        [Column("goals_a")]
        public int? GoalsA { get { return _goalsA; } set { _goalsA = value; } }

        [Column("goals_b")]
        public int? GoalsB { get { return _goalsB; } set { _goalsB = value; } }

        [Column("cards_a")]
        public int? CardsA { get { return _cardsA; } set { _cardsA = value; } }

        [Column("cards_b")]
        public int? CardsB { get { return _cardsB; } set { _cardsB = value; } }

        // ── Cricket fields ──
        [Column("runs_a")]
        public int? RunsA { get { return _runsA; } set { _runsA = value; } }

        [Column("runs_b")]
        public int? RunsB { get { return _runsB; } set { _runsB = value; } }

        [Column("wickets_a")]
        public int? WicketsA { get { return _wicketsA; } set { _wicketsA = value; } }

        [Column("wickets_b")]
        public int? WicketsB { get { return _wicketsB; } set { _wicketsB = value; } }

        // ── Esports fields ──
        [Column("kills_a")]
        public int? KillsA { get { return _killsA; } set { _killsA = value; } }

        [Column("kills_b")]
        public int? KillsB { get { return _killsB; } set { _killsB = value; } }

        [Column("escore_a")]
        public int? EscoreA { get { return _escoreA; } set { _escoreA = value; } }

        [Column("escore_b")]
        public int? EscoreB { get { return _escoreB; } set { _escoreB = value; } }

        // ── Shared fields ──
        [Column("notes")]
        public string? Notes { get { return _notes; } set { _notes = value; } }

        [Column("is_disputed")]
        public bool IsDisputed { get { return _isDisputed; } set { _isDisputed = value; } }

        [Column("entered_by")]
        public string? EnteredBy { get { return _enteredBy; } set { _enteredBy = value; } }

        // ── Getter / Setter methods ──

        public string? GetId() { return _id; }
        public void SetId(string? value) { _id = value; }

        public string? GetFixtureId() { return _fixtureId; }
        public void SetFixtureId(string? value) { _fixtureId = value; }

        public string? GetWinnerId() { return _winnerId; }
        public void SetWinnerId(string? value) { _winnerId = value; }

        public bool GetIsDraw() { return _isDraw; }
        public void SetIsDraw(bool value) { _isDraw = value; }

        public int? GetGoalsA() { return _goalsA; }
        public void SetGoalsA(int? value) { _goalsA = value; }

        public int? GetGoalsB() { return _goalsB; }
        public void SetGoalsB(int? value) { _goalsB = value; }

        public int? GetCardsA() { return _cardsA; }
        public void SetCardsA(int? value) { _cardsA = value; }

        public int? GetCardsB() { return _cardsB; }
        public void SetCardsB(int? value) { _cardsB = value; }

        public int? GetRunsA() { return _runsA; }
        public void SetRunsA(int? value) { _runsA = value; }

        public int? GetRunsB() { return _runsB; }
        public void SetRunsB(int? value) { _runsB = value; }

        public int? GetWicketsA() { return _wicketsA; }
        public void SetWicketsA(int? value) { _wicketsA = value; }

        public int? GetWicketsB() { return _wicketsB; }
        public void SetWicketsB(int? value) { _wicketsB = value; }

        public int? GetKillsA() { return _killsA; }
        public void SetKillsA(int? value) { _killsA = value; }

        public int? GetKillsB() { return _killsB; }
        public void SetKillsB(int? value) { _killsB = value; }

        public int? GetEscoreA() { return _escoreA; }
        public void SetEscoreA(int? value) { _escoreA = value; }

        public int? GetEscoreB() { return _escoreB; }
        public void SetEscoreB(int? value) { _escoreB = value; }

        public string? GetNotes() { return _notes; }
        public void SetNotes(string? value) { _notes = value; }

        public bool GetIsDisputed() { return _isDisputed; }
        public void SetIsDisputed(bool value) { _isDisputed = value; }

        public string? GetEnteredBy() { return _enteredBy; }
        public void SetEnteredBy(string? value) { _enteredBy = value; }
    }
}
