// DAL/Repository.cs

using Microsoft.EntityFrameworkCore;
using Interfaces;
public class Repository<T> : IRepository<T> where T : class 
{
    private readonly DbContext _db;
    private readonly DbSet<T> _set;

    public Repository(DbContext db)
    {
        _db = db;
        _set = db.Set<T>();
    }

    public IEnumerable<T> GetAll() => _set.ToList();
    public T Get(int id) => _set.Find(id);
    public void Create(T item) => _set.Add(item);
    public void Update(T item) => _db.Entry(item).State = EntityState.Modified;
    public void Delete(int id)
    {
        var e = _set.Find(id);
        if (e != null) _set.Remove(e);
    }
}

