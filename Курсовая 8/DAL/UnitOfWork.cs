using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Domain;
using Interfaces; 

namespace DAL
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly StContext _db;
        private IRepository<Product> _products;
        private IRepository<CartItem> _cartItems;
        private IRepository<User> _users;
        private IRepository<Order> _orders;

        public UnitOfWork(string connectionString)
        {
            
            _db = new StContext(); 
        }

        public IRepository<Product> Products =>
            _products ??= new Repository<Product>(_db);
        public IRepository<CartItem> CartItems =>
            _cartItems ??= new Repository<CartItem>(_db);
        public IRepository<User> Users =>
            _users ??= new Repository<User>(_db);
        public IRepository<Order> Orders =>
            _orders ??= new Repository<Order>(_db);

        public void Save() => _db.SaveChanges();
        public IEnumerable<Order> GetOrdersWithItems()
        {
            return _db.Set<Order>()
                .Include(o => o.Items)
                .AsNoTracking()
                .ToList();
        }
        public void Dispose() => _db.Dispose();
    }
}
