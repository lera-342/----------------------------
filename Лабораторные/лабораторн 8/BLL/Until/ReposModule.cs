using DAL;
using Interfaces;
using Microsoft.EntityFrameworkCore; 
using MongoDB.Driver.Core.Configuration;
using Ninject.Modules;

using Ninject;



namespace BLL 
{
    public class ReposModule : NinjectModule
    {
        private readonly string _connection;

        public ReposModule(string connectionString)
        {
            _connection = connectionString;
        }

        public override void Load()
        {
            Bind<basegEntities>()
                .ToMethod(ctx =>
                {
                    var options = new DbContextOptionsBuilder<basegEntities>()
                        .UseNpgsql(_connection)
                        .Options;
                    return new basegEntities(options);
                })
                .InSingletonScope();

            Bind<IUnitOfWork>()
                .To<UnitOfWork>()
                .InSingletonScope();

            //Bind<MongoContext>()
            //    .ToSelf()
            //    .InSingletonScope()
            //    .WithConstructorArgument("connectionString", _connection);

            //Bind<IUnitOfWork>()
            //    .To<MongoUnitOfWork>()
            //    .InSingletonScope();
        }
    }
}