using HelpDesk.Business.Base;
using HelpDesk.Entities.Concrete;


namespace HelpDesk.Business.Dtos.CategoryDtos;

public class ResultCategoryDto: BaseDto
{
    public string? Name { get; set; }
    public string? Description { get; set; }

    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
