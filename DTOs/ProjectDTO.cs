using IssueTrackerAPI.Models;
using System.ComponentModel.DataAnnotations;

namespace IssueTrackerAPI.DTOs
{
    public class ProjectDTO
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        public List<Ticket> Tickets { get; set; } = new();
    }
}
