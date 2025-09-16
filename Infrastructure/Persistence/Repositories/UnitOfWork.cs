using Domain.Contracts;
using Domain.Entities;
using Persistence.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Repositories;
public class UnitOfWork(ApplicationDbContext dbContext) : IUnitOfWork
{
    private readonly Dictionary<string, object> _repositories = new();


    public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
    {
        var typeName = typeof(TEntity).Name;

        if (_repositories.ContainsKey(typeName))
            return (IGenericRepository<TEntity, TKey>)_repositories[typeName];

        var repository = new GenericRepository<TEntity, TKey>(dbContext);
        _repositories[typeName]= repository;
        return repository;
    }

    public async Task<int> SaveChangesAsync() =>
        await dbContext.SaveChangesAsync();
    
}
