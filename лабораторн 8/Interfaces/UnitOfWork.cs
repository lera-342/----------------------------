using System;
using Domain;

namespace Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<client> Clients { get; }
        IRepository<subscription> Subscriptions { get; }
        void Save();
    }
}