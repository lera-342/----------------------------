using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;
using Interfaces;

namespace DAL
{
    public class MongoUnitOfWork : IUnitOfWork
    {
        private readonly MongoContext _context;
        private IRepository<client> _clients;
        private IRepository<subscription> _subscriptions;

        public MongoUnitOfWork(MongoContext context)
        {
            _context = context;
        }

        public IRepository<client> Clients =>
            _clients ??= new MongoRepository<client>(_context.Clients, "client_id");

        public IRepository<subscription> Subscriptions =>
            _subscriptions ??= new MongoRepository<subscription>(_context.Subscriptions, "subscription_id");
        public void Save()
        {
           
        }

        public void Dispose()
        {
            
        }

    }
}
