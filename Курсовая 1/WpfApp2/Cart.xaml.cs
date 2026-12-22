using System;
using System.Windows;
using System.Windows.Controls;

using BLL;    


namespace WpfApp2
{
    public partial class CartPage : Page
    {
        public CartPage()
        {
            InitializeComponent();
            LoadCart();
        }

        private void LoadCart()
        {
            
            CartItemsPanel.Children.Clear();
            double totalSum = 0;

            
            try
            {
                
                var cartService = new CartService();

                // получаем список dto 
                var cartItems = cartService.GetCart(CurrentUser.User.Id);

                if (cartItems.Count == 0)
                {
                    CartItemsPanel.Children.Add(new TextBlock
                    {
                        Text = "Корзина пуста",
                        FontSize = 18,
                        Foreground = System.Windows.Media.Brushes.Gray,
                        Margin = new Thickness(10)
                    });
                    TotalPriceText.Text = "Итого: 0 ₽";
                    return;
                }

               
                foreach (var item in cartItems)
                {
                    totalSum += item.LineTotal; 

                    
                    var itemBorder = new Border
                    {
                        Background = System.Windows.Media.Brushes.White,
                        CornerRadius = new CornerRadius(8),
                        Margin = new Thickness(0, 0, 0, 10),
                        Padding = new Thickness(10)
                    };

                    var grid = new Grid();
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                    //название и количество
                    var textStack = new StackPanel();
                    textStack.Children.Add(new TextBlock
                    {
                        Text = item.ProductName, 
                        FontSize = 18,
                        FontWeight = FontWeights.Bold
                    });
                    textStack.Children.Add(new TextBlock
                    {
                        Text = $"Количество: {item.Quantity} шт. Цена: {item.Price:C}",
                        FontSize = 14,
                        Foreground = System.Windows.Media.Brushes.Gray
                    });

                    var quantityStack = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 10, 0) };

                    var minusBtn = new Button { Content = "−", Width = 30, Height = 30, Tag = item.Id };
                    minusBtn.Click += Minus_Click;

                    var quantityText = new TextBlock { Text = item.Quantity.ToString(), FontSize = 16, Margin = new Thickness(10, 0, 10, 0), VerticalAlignment = VerticalAlignment.Center };

                    var plusBtn = new Button { Content = "+", Width = 30, Height = 30, Tag = item.Id };
                    plusBtn.Click += Plus_Click;

                    quantityStack.Children.Add(minusBtn);
                    quantityStack.Children.Add(quantityText);
                    quantityStack.Children.Add(plusBtn);
                    
                    var deleteBtn = new Button
                    {
                        Content = "Удалить",
                        Background = System.Windows.Media.Brushes.IndianRed,
                        Foreground = System.Windows.Media.Brushes.White,
                        BorderThickness = new Thickness(0),
                        Padding = new Thickness(10, 5, 10, 5),
                        Tag = item.Id //id элемента корзины
                    };
                    deleteBtn.Click += DeleteItem_Click;

                    Grid.SetColumn(textStack, 0);
                    Grid.SetColumn(quantityStack, 1); 
                    Grid.SetColumn(deleteBtn, 2);
                    grid.Children.Add(textStack);
                    grid.Children.Add(quantityStack);
                    grid.Children.Add(deleteBtn);

                    itemBorder.Child = grid;
                    CartItemsPanel.Children.Add(itemBorder);
                }

                TotalPriceText.Text = $"Итого: {totalSum:C}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки корзины: " + ex.Message);
            }
        }

        private void DeleteItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int cartItemId)
            {
                
                var cartService = new CartService();
                bool success = cartService.RemoveFromCart(cartItemId);

               
                if (success)
                {
                    LoadCart();
                }
                else
                {
                    MessageBox.Show("Не удалось удалить товар.");
                }
            }
        }
        private void Plus_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int id)
            {
                new CartService().ChangeQuantity(id, 1);
                LoadCart(); 
            }
        }

        
        private void Minus_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int id)
            {
                new CartService().ChangeQuantity(id, -1);
                LoadCart();
            }
        }

        private void Checkout_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция оформления заказа в разработке!");
        }
    }
}