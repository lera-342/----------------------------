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
        private List<ProductDto> _allProducts = new(); 
        private string _selectedCategory = "All";

        public ObservableCollection<ProductDto> Products { get; set; } 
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
        public RelayCommand AddToCartCommand { get; set; }
        public RelayCommand FilterCommand { get; set; }


        public CatalogViewModel()
        {
            Products = new ObservableCollection<ProductDto>();
            _productService = App.Kernel.Get<IProductService>();
            AddToCartCommand = new RelayCommand(AddToCart);
            OpenDetailsCommand = new RelayCommand(OpenDetails);
            FilterCommand = new RelayCommand(p =>
            {
                if (p is string cat)
                    SelectedCategory = cat;
            });
            LoadData();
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