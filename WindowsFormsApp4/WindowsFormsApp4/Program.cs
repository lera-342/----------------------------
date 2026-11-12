using System;
using System.Windows.Forms;
using Ninject;
using BLL;
using Interfaces;

namespace WindowsFormsApp4
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            
            var kernel = new StandardKernel(
                new ServiceModule(),
                new ReposModule("basegEntities")   
            );

            IClientService client_serv = kernel.Get<IClientService>();
            ISubscriptionService sub_serv = kernel.Get<ISubscriptionService>();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1(client_serv, sub_serv));
        }
    }
}