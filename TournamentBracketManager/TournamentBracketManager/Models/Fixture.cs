using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace TournamentBracketManager.Models
{
    [Table("fixtures")]
    public class Fixture : BaseModel
    {
        private string? _id;
        private string? _tournamentId;
        private string? _teamAId;
        private string? _teamBId;
        private int _roundNumber;
        private string? _matchDate;
        private string? _venueId;
        private string? _status;
        private bool _isBye;

        [PrimaryKey("id", false)]
        public string? Id { get { return _id; } set { _id = value; } }

        [Column("tournament_id")]
        public string? TournamentId { get { return _tournamentId; } set { _tournamentId = value; } }

        [Column("team_a_id")]
        public string? TeamAId { get { return _teamAId; } set { _teamAId = value; } }

        [Column("team_b_id")]
        public string? TeamBId { get { return _teamBId; } set { _teamBId = value; } }

        [Column("round_number")]
        public int RoundNumber { get { return _roundNumber; } set { _roundNumber = value; } }

        [Column("match_date")]
        public string? MatchDate { get { return _matchDate; } set { _matchDate = value; } }

        [Column("venue_id")]
        public string? VenueId { get { return _venueId; } set { _venueId = value; } }

        [Column("status")]
        public string? Status { get { return _status; } set { _status = value; } }

        [Column("is_bye")]
        public bool IsBye { get { return _isBye; } set { _isBye = value; } }

        // ── Getter / Setter methods ──

        public string? GetId() { return _id; }
        public void SetId(string? value) { _id = value; }

        public string? GetTournamentId() { return _tournamentId; }
        public void SetTournamentId(string? value) { _tournamentId = value; }

        public string? GetTeamAId() { return _teamAId; }
        public void SetTeamAId(string? value) { _teamAId = value; }

        public string? GetTeamBId() { return _teamBId; }
        public void SetTeamBId(string? value) { _teamBId = value; }

        public int GetRoundNumber() { return _roundNumber; }
        public void SetRoundNumber(int value) { _roundNumber = value; }

        public string? GetMatchDate() { return _matchDate; }
        public void SetMatchDate(string? value) { _matchDate = value; }

        public string? GetVenueId() { return _venueId; }
        public void SetVenueId(string? value) { _venueId = value; }

        public string? GetStatus() { return _status; }
        public void SetStatus(string? value) { _status = value; }

        public bool GetIsBye() { return _isBye; }
        public void SetIsBye(bool value) { _isBye = value; }

        // UI Display Helpers (Not stored in DB)
        public string TeamAName { get; set; } = "Team A";
        public string TeamBName { get; set; } = "Team B";
        public string SportName { get; set; } = "Cricket";
        public string DisplayName => IsBye ? $"{TeamAName} (BYE)" : $"{TeamAName} VS {TeamBName}";

        public string FormattedDate
        {
            get
            {
                if (string.IsNullOrEmpty(MatchDate)) return "TBD";
                if (DateTime.TryParse(MatchDate, out DateTime dt))
                {
                    return dt.ToString("ddd, MMM d, yyyy");
                }
                return MatchDate;
            }
        }
    }
}
