using System.Windows;
using WpfApp2.ViewModel;

namespace WpfApp2
{
    public partial class ConstructorWindow : Window
    {
        public ConstructorWindow(int plantId)
        {
            InitializeComponent();
            DataContext = new ConstructorViewModel(plantId);
        }

        
        public ConstructorWindow(int plantId, int potId)
        {
            InitializeComponent();
            DataContext = new ConstructorViewModel(plantId, potId);
        }
    }
}