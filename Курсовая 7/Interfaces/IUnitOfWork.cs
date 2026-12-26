using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;

namespace Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Product> Products { get; }
        IRepository<CartItem> CartItems { get; }
        IRepository<User> Users { get; }
        IRepository<Order> Orders { get; }
        IEnumerable<Order> GetOrdersWithItems();

        void Save();
    }
}
