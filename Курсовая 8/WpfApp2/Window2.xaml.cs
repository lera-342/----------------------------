using System.Windows;
using WpfApp2.ViewModel;
using BLL; 

namespace WpfApp2
{
    public partial class Window2 : Window
    {
        public Window2()
        {
            InitializeComponent();
            DataContext = new RegisterViewModel();
        }

        
    }
}