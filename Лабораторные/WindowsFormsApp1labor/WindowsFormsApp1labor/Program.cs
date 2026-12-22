using System;
using System.Data.Entity;
using System.Windows.Forms;
using WindowsFormsApp1labor;

namespace CoursesCodeFirst
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            
            Database.SetInitializer(new CoursesInitializer());

            
            using (var context = new CoursesContext())
            {
                
                context.Database.Initialize(true);
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}