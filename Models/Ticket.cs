using System.Text.Json.Serialization;

namespace IssueTrackerAPI.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = "ToDo";
        [JsonIgnore]
        public User? AssignedTo { get; set; }
        public int AssignedToId { get; set; }
        [JsonIgnore]
        public Project? Project { get; set; }
        public int ProjectId { get; set; }
        public List<TicketComment> Comments { get; set; } = new();
    }
}