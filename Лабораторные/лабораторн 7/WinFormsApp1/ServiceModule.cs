using Interfaces;
using Ninject.Modules;
using BLL;
namespace WindowsFormsApp4
{
    public class ServiceModule : NinjectModule
    {
        public override void Load()
        {
            Bind<IClientService>().To<clientservices>();
            Bind<ISubscriptionService>().To<subscriptionservices>();
        }
    }
}