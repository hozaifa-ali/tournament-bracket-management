using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace TournamentBracketManager.Models
{
    [Table("tournaments")]
    public class Tournament : BaseModel
    {
        // ── Private backing fields ──
        private string? _id;
        private string? _name;
        private string? _sport;
        private string? _format;
        private string? _status;
        private string? _startDate;
        private string? _endDate;

        // ── Supabase ORM properties (bound to columns) ──

        [PrimaryKey("id", false)]
        public string? Id { get { return _id; } set { _id = value; } }

        [Column("name")]
        public string? Name { get { return _name; } set { _name = value; } }

        [Column("sport")]
        public string? Sport { get { return _sport; } set { _sport = value; } }

        [Column("format")]
        public string? Format { get { return _format; } set { _format = value; } }

        [Column("status")]
        public string? Status { get { return _status; } set { _status = value; } }

        [Column("start_date")]
        public string? StartDate { get { return _startDate; } set { _startDate = value; } }

        [Column("end_date")]
        public string? EndDate { get { return _endDate; } set { _endDate = value; } }

        // ── Getter / Setter methods (encapsulation) ──

        public string? GetId() { return _id; }
        public void SetId(string? value) { _id = value; }

        public string? GetName() { return _name; }
        public void SetName(string? value) { _name = value; }

        public string? GetSport() { return _sport; }
        public void SetSport(string? value) { _sport = value; }

        public string? GetFormat() { return _format; }
        public void SetFormat(string? value) { _format = value; }

        public string? GetStatus() { return _status; }
        public void SetStatus(string? value) { _status = value; }

        public string? GetStartDate() { return _startDate; }
        public void SetStartDate(string? value) { _startDate = value; }

        public string? GetEndDate() { return _endDate; }
        public void SetEndDate(string? value) { _endDate = value; }
    }
}
