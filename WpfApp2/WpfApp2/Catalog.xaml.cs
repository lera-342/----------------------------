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
using System.Windows.Navigation;
using System.Windows.Shapes;
using BLL;

namespace WpfApp2
{
    /// <summary>
    /// Логика взаимодействия для Page1.xaml
    /// </summary>
    public partial class Catalog : Page
    {
        public Catalog()
        {
            InitializeComponent();
            LoadData();
        }
        private void LoadData()
        {
            try
            {
                var productService = new ProductService(); 
                var products = productService.GetCatalog();
                
                    Catalogp.Children.Clear();
                    foreach (var pl in products)
                    {

                        Catalogp.Children.Add(Created_plcard(pl));
                        
                    }

                
            }
            catch
            {
                MessageBox.Show("Ошибка загрузки", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);

            }
        }

        private Border Created_plcard(ProductDto product)
        {
            var card = new Border
            {
                Width = 200,
                Height = 320,
                Margin = new Thickness(10),
                Background = Brushes.White,
                CornerRadius = new CornerRadius(10),
                
                Effect = new System.Windows.Media.Effects.DropShadowEffect
                {
                    Color = Colors.Gray,
                    BlurRadius = 10,
                    ShadowDepth = 2,
                    Opacity = 0.3
                }
            };
            var grid = new Grid();
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(150) }); 
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });     //название
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); //описание 
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });     //цена
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            var image = new Image
            {
                Height = 150,
                Stretch = Stretch.Uniform, 
                Margin = new Thickness(0, 10, 0, 10) 
            };

           
            if (!string.IsNullOrEmpty(product.ImagePath))
            {
                try
                {
                    
                    string imageUri = $"pack://application:,,,/Images/{product.ImagePath}";
                    image.Source = new BitmapImage(new Uri(imageUri));
                }
                catch
                {
                   
                }
                Grid.SetRow(image, 0);
                grid.Children.Add(image);
            }
            var nameText = new TextBlock
            {
                Text = product.Name,
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(10, 10, 10, 0),
                TextWrapping = TextWrapping.Wrap,
                MaxHeight = 40, 
                TextTrimming = TextTrimming.CharacterEllipsis
            }; 
            Grid.SetRow(nameText, 1);
    grid.Children.Add(nameText);

            

            var descText = new TextBlock
            {
                Text = product.Description ?? "Описание отсутствует",
                FontSize = 12,
                Foreground = Brushes.Gray,
                Margin = new Thickness(10, 5, 10, 10),
                TextWrapping = TextWrapping.Wrap,
                TextTrimming = TextTrimming.CharacterEllipsis, 
                VerticalAlignment = VerticalAlignment.Top

            };
            Grid.SetRow(descText, 2);
            grid.Children.Add(descText);
            var priceText = new TextBlock
            {
                Text = product.Price.ToString("C"),
                FontSize = 16,
                Foreground = Brushes.Green,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(10, 0, 10, 5)
            };
            Grid.SetRow(priceText, 3);
            grid.Children.Add(priceText);


            var addButton = new Button
            {
                Content = "В корзину",
                Margin = new Thickness(10, 0, 10, 10),
                Padding = new Thickness(5),
                Background = (Brush)Application.Current.Resources["PrimaryHueMidBrush"],
                Foreground = Brushes.Gray,
                BorderThickness = new Thickness(0),
                Tag = product
            };

            addButton.Click += AddToCart_Click;  
            Grid.SetRow(addButton, 4);
            grid.Children.Add(addButton);
            card.Child = grid;

            return card;
        }
        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is ProductDto product)
            {
                var productService = new ProductService();
                bool success = productService.AddToCart(CurrentUser.User.Id, product.Id);

                if (success)
                {
                    MessageBox.Show($"«{product.Name}» добавлен в корзину");

                    
                    var mainWindow = Window.GetWindow(this) as MainWindow;
                    mainWindow?.UpdateCartCount();
                }
                else
                {
                    MessageBox.Show("Товара нет в наличии");
                }
            }
        }
    }
}
