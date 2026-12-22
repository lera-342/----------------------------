using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using BLL;
using Ninject;
using Interfaces; 


namespace WpfApp2.ViewModel
{
    public class CartViewModel : INotifyPropertyChanged
    {
        private readonly IProductService _productService;
        private readonly ICartService _cartService;
        public ObservableCollection<CartItemDto> CartItems { get; set; }
        public RelayCommand PlusCommand { get; set; }
        public RelayCommand MinusCommand { get; set; }
        public RelayCommand DeleteCommand { get; set; }
        public RelayCommand OpenConstructorCommand { get; set; }
        public RelayCommand CheckoutCommand { get; set; }
        public double TotalPrice => CartItems.Sum(x => x.Price * x.Quantity);
        public CartViewModel()
        {
            CartItems=new ObservableCollection<CartItemDto>();
            CheckoutCommand = new RelayCommand(Checkout);
            _cartService = App.Kernel.Get< ICartService>();
            _productService = App.Kernel.Get<IProductService>();
            PlusCommand = new RelayCommand(Plus);
            MinusCommand = new RelayCommand(Minus);
            DeleteCommand = new RelayCommand(Delete);
            OpenConstructorCommand = new RelayCommand(OpenConstructor);
            LoadCart();
            OnPropertyChanged(nameof(ConstructorButtonVisibility));
            OnPropertyChanged(nameof(TotalPrice));

        } 
        private void LoadCart()
        {
            if (CurrentUser.User == null)
            {
                CartItems.Clear();
                return;
            }
            var items= _cartService.GetCart(CurrentUser.User.Id);
            CartItems.Clear();
            foreach (var item in items) CartItems.Add(item);
            OnPropertyChanged(nameof(TotalPrice));
        }
        private void Checkout(object _)
        {
            if (CurrentUser.User == null) return;

            var orders = App.Kernel.Get<IOrderService>();

            if (!orders.IsProfileComplete(CurrentUser.User.Id))
            {
                MessageBox.Show("Заполните профиль: ФИО, email, телефон");
                var profile = new ProfileWindow();
                profile.ShowDialog(); 
                if (!orders.IsProfileComplete(CurrentUser.User.Id))
                {
                    MessageBox.Show("Профиль не заполнен. Оформление отменено.");
                    return;
                }
            }

            if (CartItems.Count == 0)
            {
                MessageBox.Show("Корзина пуста");
                return;
            }

            new CheckoutWindow().ShowDialog();
            LoadCart();
            CartEvents.Raise();
        }
        private void Plus(object parameter)
        {
            if (parameter is CartItemDto item)
            {
                _cartService.ChangeQuantity(item.Id, 1);
                LoadCart(); // Перезагружаем список 
                OnPropertyChanged(nameof(TotalPrice));
                CartEvents.Raise();
            }
        }
        private void Minus(object parameter)
        {
            if (parameter is CartItemDto item)
            {
                _cartService.ChangeQuantity(item.Id, -1);
                LoadCart();
                OnPropertyChanged(nameof(TotalPrice));
                CartEvents.Raise();
            }

        } 

        private void Delete(object parameter)
        {
            if (parameter is CartItemDto item)
            {
                _cartService.RemoveFromCart(item.Id);
                LoadCart();
                OnPropertyChanged(nameof(TotalPrice));
                CartEvents.Raise();
            }
        }
        public Visibility ConstructorButtonVisibility =>
    CartItems.Any(x => x.Type == "Plant") ? Visibility.Visible : Visibility.Collapsed;
        private void OpenConstructor(object parameter)
        {
            var plants = CartItems.Where(x => x.Type == "Plant").ToList();

            if (plants.Count == 0)
            {
                MessageBox.Show("В корзине нет растений");
                return;
            }

            if (plants.Count == 1)
            {
                new ConstructorWindow(plants[0].ProductId).ShowDialog();
            }
            else
            {
                new ChoosePlantWindow(plants).ShowDialog(); 
            }

            LoadCart();
            CartEvents.Raise();
        }
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
    
}
