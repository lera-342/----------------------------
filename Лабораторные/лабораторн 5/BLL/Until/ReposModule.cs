using Interfaces;
using Ninject.Modules;
using DAL;
using Microsoft.EntityFrameworkCore; // Обязательно!

namespace BLL // или BLL.Util, в зависимости от того, где лежит файл
{
    public class ReposModule : NinjectModule
    {
        private readonly string _connectionString;

        public ReposModule(string connectionString)
        {
            _connectionString = connectionString;
        }

        public override void Load()
        {
            // 1. Учим Ninject создавать DbContext для EF Core
            Bind<basegEntities>().ToMethod(ctx =>
            {
                var optionsBuilder = new DbContextOptionsBuilder<basegEntities>();
                optionsBuilder.UseNpgsql(_connectionString); // Провайдер PostgreSQL
                return new basegEntities(optionsBuilder.Options);
            }).InSingletonScope();

            // 2. Учим Ninject создавать UnitOfWork
            Bind<IUnitOfWork>().To<UnitOfWork>().InSingletonScope();
        }
    }
}