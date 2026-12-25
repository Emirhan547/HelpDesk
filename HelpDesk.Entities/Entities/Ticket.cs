using HelpDesk.Entities.Entities;
using HelpDesk.Entities.Enums;

namespace HelpDesk.Entities.Concrete;

public class Ticket:BaseEntity
{
   
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TicketStatus Status { get; set; } = TicketStatus.Pending;
    public TicketPriority Priority { get; set; } = TicketPriority.Medium;
    public DateTime? ClosedAt { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public string CreatedByUserId { get; set; } = string.Empty;
    public AppUser CreatedByUser { get; set; } = null!;

    public string? AssignedToUserId { get; set; }
    public AppUser? AssignedToUser { get; set; }

    public ICollection<TicketComment> Comments { get; set; } = new List<TicketComment>();
    public ICollection<TicketHistory> Histories { get; set; } = new List<TicketHistory>();
}
