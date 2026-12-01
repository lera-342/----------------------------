using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using BLL;
using Interfaces;
using Ninject;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WpfApp2.ViewModel
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly ICartService _cartService;
        private int _cartItemsCount;

        public int CartItemsCount
        {
            get => _cartItemsCount;
            set { _cartItemsCount = value; OnPropertyChanged(); OnPropertyChanged(nameof(BadgeVisibility)); }
        }

        public Visibility BadgeVisibility => CartItemsCount > 0 ? Visibility.Visible : Visibility.Collapsed;

        public RelayCommand OpenCartCommand { get; set; }
        public RelayCommand OpenProfileCommand { get; set; }
        public RelayCommand NavigateCatalogCommand { get; set; }
        public RelayCommand NavigateHomeCommand { get; set; }

        public MainViewModel()
        {
            OpenCartCommand = new RelayCommand((obj) => NavigateToPage(new CartPage()));
            _cartService = App.Kernel.Get<ICartService>();
            NavigateCatalogCommand = new RelayCommand((obj) => NavigateToPage(new Catalog()));
            NavigateHomeCommand = new RelayCommand((obj) => NavigateToPage(null));
            OpenProfileCommand = new RelayCommand(_ =>
            {
                var profile = new ProfileWindow();
                profile.Owner = Application.Current.MainWindow;
                profile.ShowDialog(); 
            });

            UpdateCartCount();
            CartEvents.CartChanged += UpdateCartCount;
        }

        public void UpdateCartCount()
        {
            if (CurrentUser.User == null) return;
            CartItemsCount = _cartService.GetCartItemsCount(CurrentUser.User.Id);
        }

        private void NavigateToPage(object page)
        {
            
            if (Application.Current.MainWindow is WpfApp2.MainWindow mainWin)
            {
                if (page == null)
                    mainWin.MainFrame.Content = null;
                else
                    mainWin.MainFrame.Navigate(page);
            }
            else
            {
                MessageBox.Show("Главное окно не найдено. Ошибка навигации.");
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}