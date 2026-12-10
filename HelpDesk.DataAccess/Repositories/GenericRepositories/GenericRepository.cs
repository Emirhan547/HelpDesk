using HelpDesk.DataAccess.Context;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.DataAccess.Repositories.GenericRepositories;

public class GenericRepository<TEntity> (AppDbContext _context): IGenericRepository<TEntity> where TEntity : class
{
    public async Task CreateAsync(TEntity entity)
    {
         _context.Add(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(TEntity entity)
    {
       _context.Remove(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<List<TEntity>> GetAllAsync()
    {
        return await _context.Set<TEntity>().AsNoTracking().ToListAsync();
    }

    public async Task<TEntity> GetByIdAsync(int id)
    {
       return await _context.Set<TEntity>().FindAsync(id);
    }

    public async Task UpdateAsync(TEntity entity)
    {
        _context.Update(entity);
        await _context.SaveChangesAsync();
    }
}
