using FoodFlow.Application.Abstractions;
using FoodFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FoodFlow.Infrastructure.Repositories;

public sealed class EfRepository<T> : IRepository<T> where T : class
{
    private readonly FoodFlowDbContext _db;
    private readonly DbSet<T> _set;

    public EfRepository(FoodFlowDbContext db)
    {
        _db = db;
        _set = db.Set<T>();
    }

    public IQueryable<T> Query()
    {
        return _set.AsQueryable();
    }

    public async Task<T?> FindAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _set.FindAsync([id], cancellationToken);
    }

    public void Add(T entity)
    {
        _set.Add(entity);
    }

    public void Remove(T entity)
    {
        _set.Remove(entity);
    }
}
