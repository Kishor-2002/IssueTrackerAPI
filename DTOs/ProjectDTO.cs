using IssueTrackerAPI.Models;
using System.ComponentModel.DataAnnotations;

namespace IssueTrackerAPI.DTOs
{
    public class ProjectDTO
    {
        [Required]
        public string Name;
        public List<Ticket> Tickets;
    }
}
