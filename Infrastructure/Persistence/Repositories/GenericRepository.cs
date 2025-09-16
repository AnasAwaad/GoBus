using Domain.Contracts;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Persistence.Data;

namespace Persistence.Repositories;
public class GenericRepository<TEntity, TKey>(ApplicationDbContext dbContext) : IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
{

    public async Task AddAsync(TEntity entity) =>
        await dbContext.Set<TEntity>().AddAsync(entity);

    public void Delete(TEntity entity) =>
        dbContext.Set<TEntity>().Remove(entity);

    public async Task<IEnumerable<TEntity>> GetAllAsync() =>
        await dbContext.Set<TEntity>().ToListAsync();

    public async Task<TEntity?> GetByIdAsync(TKey id) =>
        await dbContext.Set<TEntity>().FindAsync(id);

    public void Update(TEntity entity) =>
        dbContext.Set<TEntity>().Update(entity);
}
