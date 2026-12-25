

using HelpDesk.DataAccess.Context;
using HelpDesk.DataAccess.Repositories.GenericRepositories;
using HelpDesk.Entities.Concrete;

namespace HelpDesk.DataAccess.Repositories.CategoryRepositories;

public sealed class CategoryRepository : GenericRepository<Category>, ICategoryRepository
{
    public CategoryRepository(AppDbContext context) : base(context)
    {
    }
}
