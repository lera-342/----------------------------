// BLL/ReposModule.cs
using Ninject.Modules;
using Interfaces;
using DAL;

namespace BLL
{
    public class ReposModule : NinjectModule
    {
        private readonly string _connection;

        public ReposModule(string connection)
        {
            _connection = connection;
        }

        public override void Load()
        {
            Bind<IUnitOfWork>()
                .To<UnitOfWork>()
                .InSingletonScope()  
                .WithConstructorArgument(_connection);
        }
    }
}