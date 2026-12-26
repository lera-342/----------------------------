using System.Windows;
using WpfApp2.ViewModel;

namespace WpfApp2
{
    public partial class Window1 : Window
    {
        public Window1()
        {
            InitializeComponent();
            DataContext = new LoginViewModel();
        }

        

        
    }
}