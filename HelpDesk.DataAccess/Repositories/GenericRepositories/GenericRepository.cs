using HelpDesk.DataAccess.Context;
using HelpDesk.Entities.Entities;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.DataAccess.Repositories.GenericRepositories;

public class GenericRepository<TEntity> (AppDbContext context): IGenericRepository<TEntity> where TEntity : BaseEntity
{
    public async Task CreateAsync(TEntity entity)
    {
        context.Add(entity);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(TEntity entity)
    {
        context.Remove(entity);
        await context.SaveChangesAsync();
    }

    public async Task<List<TEntity>> GetAllAsync()
    {
        return await context.Set<TEntity>().AsNoTracking().ToListAsync();
    }

    public async Task<TEntity> GetByIdAsync(int id)
    {
       return await context.Set<TEntity>().FindAsync(id);
    }

    public async Task UpdateAsync(TEntity entity)
    {
        context.Update(entity);
        await context.SaveChangesAsync();
    }
}
