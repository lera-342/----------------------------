using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Domain;
using Interfaces;
using Ninject;

namespace WpfApp2
{
    /// <summary>
    /// Логика взаимодействия для Window3.xaml
    /// </summary>
    public partial class ProductDetailsWindow : Window
    {
        private readonly ProductDto _product; 
        public ProductDetailsWindow(ProductDto product)
        { 

            InitializeComponent();
            
            _product = product;
            DataContext = product; 
        }
        private void Close_Click(object sender, RoutedEventArgs e) => Close();

        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentUser.User == null)
            {
                MessageBox.Show("Сначала войдите");
                return;
            }
            var service = App.Kernel.Get<Interfaces.IProductService>();
            if (service.AddToCart(CurrentUser.User.Id, _product.Id))
            {
                CartEvents.Raise();
                MessageBox.Show($"«{_product.Name}» добавлен в корзину");
            }
            else
                MessageBox.Show("Не удалось добавить (нет в наличии?)");
        }
    }
}
