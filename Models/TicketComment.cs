using System.Text.Json.Serialization;

namespace IssueTrackerAPI.Models
{
    public class TicketComment
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        [JsonIgnore]
        public Ticket? Ticket { get; set; }
        public string Content { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

}
