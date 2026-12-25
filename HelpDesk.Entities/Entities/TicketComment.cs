using HelpDesk.Entities.Entities;

namespace HelpDesk.Entities.Concrete;

public class TicketComment : BaseEntity
{
    public string Content { get; set; } = string.Empty;
    public int TicketId { get; set; }
    public Ticket Ticket { get; set; } = null!;

    public string UserId { get; set; } = string.Empty;
    public AppUser User { get; set; } = null!;
}
