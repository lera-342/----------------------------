using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Interfaces;

namespace DAL
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly DbContext _db;
        private readonly DbSet<T> _set;

        public Repository(DbContext context)
        {
            _db = context;
            _set = context.Set<T>();
        }

        public IEnumerable<T> GetAll() => _set.ToList();
        public T Get(int id) => _set.Find(id);
        public void Create(T item) => _set.Add(item);

        public void Update(T item)
        {
            _db.Entry(item).State = EntityState.Modified;
        }

        public void Delete(int id)
        {
            var entity = _set.Find(id);
            if (entity != null)
                _set.Remove(entity);
        }
    }
}