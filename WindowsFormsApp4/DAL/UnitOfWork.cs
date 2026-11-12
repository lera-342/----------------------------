using Domain;
using Interfaces;

namespace DAL
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly basegEntities _db;
        private IRepository<client> _clients;
        private IRepository<subscription> _subscriptions;

        public UnitOfWork(string connectionString)
        {
            _db = new basegEntities(connectionString);
        }

        public IRepository<client> Clients =>
            _clients ?? (_clients = new Repository<client>(_db));

        public IRepository<subscription> Subscriptions =>
            _subscriptions ?? (_subscriptions = new Repository<subscription>(_db));

        public void Save() => _db.SaveChanges();

        public void Dispose() => _db.Dispose();
    }
}