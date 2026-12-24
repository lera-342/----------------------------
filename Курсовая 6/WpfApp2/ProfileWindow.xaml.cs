using System.Windows;
using Interfaces;
using Ninject;
using WpfApp2.ViewModel;
namespace WpfApp2
{
    public partial class ProfileWindow : Window
    {
        public ProfileWindow()
        {
            InitializeComponent();
            DataContext = new ProfileViewModel();
        }
    }
}