using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls.Primitives;
using BLL;
using Ninject;
using Interfaces;

namespace WpfApp2.ViewModel
{
    public class ConstructorViewModel
    {
        private readonly IProductService _productService;

        public ProductDto SelectedPlant { get; set; }
        public ObservableCollection<ProductDto> AvailablePots { get; set; }

        private ProductDto _selectedPot;
        public ProductDto SelectedPot
        {
            get => _selectedPot;
            set { _selectedPot = value; OnPropertyChanged(); OnPropertyChanged(nameof(TotalPrice)); }
        }
        public double TotalPrice => SelectedPlant.Price + (SelectedPot?.Price ?? 0);

        public RelayCommand SelectPotCommand { get; set; }
        public RelayCommand AddToCartCommand { get; set; }
        public ConstructorViewModel(int plantId, int potId)
        {
            _productService = App.Kernel.Get<IProductService>();
            var all = _productService.GetCatalog();
            SelectedPlant = all.FirstOrDefault(p => p.Id == plantId);
            SelectedPot = all.FirstOrDefault(p => p.Id == potId);

            AvailablePots = new ObservableCollection<ProductDto>();
            SelectPotCommand = new RelayCommand(SelectPot);
            AddToCartCommand = new RelayCommand(AddToCart);

            if (SelectedPlant != null)
                LoadPots();
        }
        public ConstructorViewModel(int plantId)
        {
            _productService = App.Kernel.Get<IProductService>();

            AvailablePots = new ObservableCollection<ProductDto>();
            SelectPotCommand = new RelayCommand(SelectPot);
            AddToCartCommand = new RelayCommand(AddToCart);

            var all = _productService.GetCatalog();
            SelectedPlant = all.FirstOrDefault(p => p.Id == plantId);

            if (SelectedPlant != null)
                LoadPots();
        }
        private void LoadPots()
        {
            var pots= _productService.Get_podhod_pot(SelectedPlant.RecomDiameter);
            foreach (var p in pots) AvailablePots.Add(p);
        }
        private void SelectPot(object param)
        {
            if (param is ProductDto pot)
            {
                SelectedPot = pot;
            }
        }
        private void AddToCart(object param)
        {
            if (SelectedPot == null) return;
            
            _productService.AddToCart(CurrentUser.User.Id, SelectedPot.Id);
            System.Windows.MessageBox.Show("Комплект добавлен!");
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

    }
}
