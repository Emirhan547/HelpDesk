using HelpDesk.Entities.Entities;

namespace HelpDesk.Entities.Concrete;

public class Category : BaseEntity
{
    public string Name { get; set; } 
    public string Description { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
