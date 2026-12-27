using System.Windows;
using System.Windows.Controls;
using WpfApp2.ViewModel;

namespace WpfApp2
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }

        
        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            
            if (MainFrame == null) return;

            var tabControl = sender as TabControl;
            if (tabControl == null) return;

            
            var vm = DataContext as MainViewModel;
            if (vm == null) return;

            
            switch (tabControl.SelectedIndex)
            {
                case 0: 
                    MainFrame.Navigate(new HomePage());
                    break;
                case 1: // Каталог
                    vm.NavigateCatalogCommand?.Execute(null);
                    break;
                case 2: // О нас
                    MainFrame.Navigate(new AboutPage());
                    break;
            }
        }
    }
}