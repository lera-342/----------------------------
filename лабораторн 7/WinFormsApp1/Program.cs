using System;
using System.Configuration;
using System.Windows.Forms;
using BLL;
using Interfaces;
using Ninject;
using System.Configuration;
namespace WindowsFormsApp4
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            
            //string connStr = ConfigurationManager.ConnectionStrings["MongoDb"].ConnectionString;
            string connStr = ConfigurationManager.ConnectionStrings["basegEntities"].ConnectionString;

            var kernel = new StandardKernel(
                new ServiceModule(),
                new ReposModule(connStr)   
            );


            IClientService client_serv = kernel.Get<IClientService>();
            ISubscriptionService sub_serv = kernel.Get<ISubscriptionService>();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1(client_serv, sub_serv));
        }
    }
}