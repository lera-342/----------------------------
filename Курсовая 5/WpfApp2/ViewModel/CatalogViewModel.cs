using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using BLL;
using Ninject;
using Interfaces;


namespace WpfApp2.ViewModel 
{
    public class CatalogViewModel : INotifyPropertyChanged
    {
        private readonly IProductService _productService;

        public ObservableCollection<ProductDto> Products { get; set; } // список для обновления для кажого товара создается карточка  
        public RelayCommand OpenDetailsCommand { get; set; }
        public RelayCommand AddToCartCommand { get; set; }//связывает нажатие кнопки с методом  


        public CatalogViewModel()//конструктор 
        {
            Products = new ObservableCollection<ProductDto>();
            _productService = App.Kernel.Get<IProductService>();
            AddToCartCommand = new RelayCommand(AddToCart);//метод AddToCart вызывает ProductService.AddToCart() в bll  
            OpenDetailsCommand = new RelayCommand(OpenDetails);
            LoadData();// загружаем данные и кладет в Products, уведомление ObservableCollection о появлении товара, смотрим в xaml  
        }

        private void LoadData()
        {
            var list = _productService.GetCatalog();
            foreach (var item in list) Products.Add(item);
        }
        private void OpenDetails(object parameter)
        {
            if (parameter is not ProductDto product) return;

            var w = new ProductDetailsWindow(product)
            {
                Owner = Application.Current.MainWindow
            };
            w.ShowDialog();
        }

        private void AddToCart(object parameter)
        {
            if (parameter is ProductDto product)
            {
                _productService.AddToCart(CurrentUser.User.Id, product.Id);
                CartEvents.Raise();
                System.Windows.MessageBox.Show($"«{product.Name}» добавлен в корзину");
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}