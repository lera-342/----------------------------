using System.Windows.Controls;
using WpfApp2.ViewModel;
using Ninject;

namespace WpfApp2
{
    public partial class Catalog : Page
    {
        public Catalog()
        {
            InitializeComponent();
            DataContext = App.Kernel.Get<CatalogViewModel>();
        }
    }
}