using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using BLL;

namespace WpfApp2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            UpdateCartCount();
        }

        public void UpdateCartCount()
        {
            if (CurrentUser.User == null) return;

            var cartService = new CartService();
            int count = cartService.GetCartItemsCount(CurrentUser.User.Id);

            if (count > 0)
            {
                CartCountText.Text = count.ToString();
                CartCountBadge.Visibility = Visibility.Visible;
            }
            else
            {
                CartCountBadge.Visibility = Visibility.Collapsed;
            }
        }
        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MainFrame == null) return;

            var tabControl = sender as TabControl;
            if (tabControl == null) return;

            
            UpdateCartCount();

            switch (tabControl.SelectedIndex)
            {
                case 1:
                    MainFrame.Navigate(new Catalog());
                    break;
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new CartPage());
        } 

    }
}