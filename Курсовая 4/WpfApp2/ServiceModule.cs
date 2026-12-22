// WpfApp2/ServiceModule.cs
using BLL;
using Interfaces;
using Ninject.Modules;
using WpfApp2.ViewModel;

namespace WpfApp2
{
    public class ServiceModule : NinjectModule
    {
        public override void Load()
        {
            Bind<IProductService>().To<ProductService>();
            Bind<ICartService>().To<CartService>();
            Bind<IAuthService>().To<AuthService>();
            Bind<IOrderService>().To<OrderService>();
            Bind<CartViewModel>().ToSelf();
            Bind<CatalogViewModel>().ToSelf();
        }
    }
}