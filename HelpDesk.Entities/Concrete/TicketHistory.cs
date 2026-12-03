namespace HelpDesk.Entities.Concrete;

public class TicketHistory
{
    public int Id { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }
    public string? Description { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

    public int TicketId { get; set; }
    public Ticket Ticket { get; set; } = null!;

    public string ChangedByUserId { get; set; } = string.Empty;
    public AppUser ChangedByUser { get; set; } = null!;
}
