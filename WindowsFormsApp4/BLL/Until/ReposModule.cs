using Interfaces;
using Ninject.Modules;
using DAL;

namespace BLL
{
    public class ReposModule : NinjectModule
    {
        private readonly string connectionString;

        public ReposModule(string connection)
        {
            connectionString = connection;
        }

        public override void Load()
        {
            Bind<IUnitOfWork>()
                .To<UnitOfWork>()
                .InSingletonScope()
                .WithConstructorArgument(connectionString);
        }
    }
}