using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Data.Repositories;

public interface IRepository<T> where T : class
{
    IQueryable<T> Query();
    Task<T?> GetByIdAsync(int id);
    Task AddAsync(T entity);
    void Update(T entity);
    void Remove(T entity);
    Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);
    Task<int> SaveAsync();
}

public class Repository<T> : IRepository<T> where T : class
{
    private readonly AppDbContext _db;
    public Repository(AppDbContext db) => _db = db;

    public IQueryable<T> Query() => _db.Set<T>();
    public async Task<T?> GetByIdAsync(int id) => await _db.Set<T>().FindAsync(id);
    public async Task AddAsync(T entity) => await _db.Set<T>().AddAsync(entity);
    public void Update(T entity) => _db.Set<T>().Update(entity);
    public void Remove(T entity) => _db.Set<T>().Remove(entity);
    public Task<bool> AnyAsync(Expression<Func<T, bool>> p) => _db.Set<T>().AnyAsync(p);
    public Task<int> SaveAsync() => _db.SaveChangesAsync();
}
