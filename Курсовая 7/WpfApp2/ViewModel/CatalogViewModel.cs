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
        private List<ProductDto> _allProducts = new(); // полный список
        private string _selectedCategory = "All";

        public ObservableCollection<ProductDto> Products { get; set; } // список для обновления для кажого товара создается карточка 
        public string SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                _selectedCategory = value;
                OnPropertyChanged();
                ApplyFilter();
            }
        }
        public RelayCommand OpenDetailsCommand { get; set; }
        public RelayCommand AddToCartCommand { get; set; }//связывает нажатие кнопки с методом 
        public RelayCommand FilterCommand { get; set; }


        public CatalogViewModel()//конструктор 
        {
            Products = new ObservableCollection<ProductDto>();
            _productService = App.Kernel.Get<IProductService>();
            AddToCartCommand = new RelayCommand(AddToCart);//метод AddToCart вызывает ProductService.AddToCart() в bll  
            OpenDetailsCommand = new RelayCommand(OpenDetails);
            FilterCommand = new RelayCommand(p =>
            {
                if (p is string cat)
                    SelectedCategory = cat;
            });
            LoadData();// загружаем данные и кладет в Products, уведомление ObservableCollection о появлении товара, смотрим в xaml  
        }

        private void LoadData()
        {
            _allProducts = _productService.GetCatalog().ToList();
            ApplyFilter();
        }
        private void ApplyFilter()
        {
            Products.Clear();
            IEnumerable<ProductDto> q = _allProducts;

            if (SelectedCategory == "Plant")
                q = _allProducts.Where(p => p.Type == "Plant");
            else if (SelectedCategory == "Pot")
                q = _allProducts.Where(p => p.Type == "Pot");
            // "All" — без фильтра

            foreach (var item in q)
                Products.Add(item);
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