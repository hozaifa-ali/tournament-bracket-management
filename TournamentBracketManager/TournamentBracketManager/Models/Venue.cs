using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace TournamentBracketManager.Models
{
    [Table("venues")]
    public class Venue : BaseModel
    {
        private string? _id;
        private string? _name;
        private string? _location;
        private int _capacity;

        [PrimaryKey("id", false)]
        public string? Id { get { return _id; } set { _id = value; } }

        [Column("name")]
        public string? Name { get { return _name; } set { _name = value; } }

        [Column("location")]
        public string? Location { get { return _location; } set { _location = value; } }

        [Column("capacity")]
        public int Capacity { get { return _capacity; } set { _capacity = value; } }

        // ── Getter / Setter methods ──
        public string? GetId() { return _id; }
        public void SetId(string? value) { _id = value; }
        public string? GetName() { return _name; }
        public void SetName(string? value) { _name = value; }
        public string? GetLocation() { return _location; }
        public void SetLocation(string? value) { _location = value; }
        public int GetCapacity() { return _capacity; }
        public void SetCapacity(int value) { _capacity = value; }
    }
}
