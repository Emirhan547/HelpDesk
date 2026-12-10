
namespace HelpDesk.DataAccess.Repositories.GenericRepositories;

public interface IGenericRepository<TEntity>
{
    Task<List<TEntity>> GetAllAsync();
    Task<TEntity> GetByIdAsync(int id);
    Task CreateAsync(TEntity entity);
    Task UpdateAsync(TEntity entity);
    Task DeleteAsync(TEntity entity);
}
