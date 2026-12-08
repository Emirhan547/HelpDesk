

using HelpDesk.DataAccess.Context;
using HelpDesk.DataAccess.Repositories.GenericRepositories;
using HelpDesk.Entities.Concrete;

namespace HelpDesk.DataAccess.Repositories.CategoryRepositories;

public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
{
    public CategoryRepository(AppDbContext _context) : base(_context)
    {
    }
}
