using System.Configuration;
using System.Windows;
using BLL;
using Ninject;

namespace WpfApp2
{
    public partial class App : Application
    {
        public static IKernel Kernel { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            

            var connection = ConfigurationManager
                .ConnectionStrings["StContext"].ConnectionString;

            Kernel = new StandardKernel(
                new ReposModule(connection),
                new ServiceModule()
            );
            base.OnStartup(e);
        }
    }
}