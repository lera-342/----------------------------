using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using BLL;
using Domain;
using Interfaces;
using Ninject;

namespace WpfApp2.ViewModel
{
    public class AdminViewModel : INotifyPropertyChanged
    {
        private readonly IProductService _productService;
        private readonly IOrderService _orderService;
        private string _selectedTab = "Products";
        private DateTime _dateFrom = DateTime.Today.AddMonths(-1);
        public ObservableCollection<ProductDto> Products { get; set; } = new();
        public ObservableCollection<OrderDto> Orders { get; set; } = new();

        public RelayCommand SaveAvailabilityCommand { get; set; }
        public RelayCommand DeleteProductCommand { get; }
        public RelayCommand LoadOrdersCommand { get; }
        public RelayCommand GenerateReportCommand { get; }
        public RelayCommand LogoutCommand { get; }
        public RelayCommand ShowProductsCommand { get; }
        public RelayCommand ShowOrdersCommand { get; }
        public RelayCommand AddProductCommand { get; }
        public RelayCommand EditProductCommand { get; }
        public ProductDto SelectedProduct { get; set; }
        public RelayCommand ShowReportsCommand { get; }
        
        public DateTime DateFrom
        {
            get => _dateFrom;
            set { _dateFrom = value; OnPropertyChanged(); }
        }

        private DateTime _dateTo = DateTime.Today;
        public DateTime DateTo
        {
            get => _dateTo;
            set { _dateTo = value; OnPropertyChanged(); }
        }

        private string _reportSummary;
        public string ReportSummary
        {
            get => _reportSummary;
            set { _reportSummary = value; OnPropertyChanged(); }
        }

        public ObservableCollection<OrderDto> ReportOrders { get; set; } = new();
        public string SelectedTab
        {
            get => _selectedTab;
            set { _selectedTab = value; OnPropertyChanged(); }
        }

        public AdminViewModel() {
            
            
            _productService = App.Kernel.Get<IProductService>();
            Products = new ObservableCollection<ProductDto>();
            Orders = new ObservableCollection<OrderDto>();
            _orderService = App.Kernel.Get<IOrderService>();
            SaveAvailabilityCommand = new RelayCommand(_ => SaveAvailability());
            LoadOrdersCommand = new RelayCommand(_ => LoadOrders());
            GenerateReportCommand = new RelayCommand(_ => GenerateReport());
            LogoutCommand = new RelayCommand(_ => Logout());

            ShowProductsCommand = new RelayCommand(_ => SelectedTab = "Products");
            ShowOrdersCommand = new RelayCommand(_ => { SelectedTab = "Orders"; LoadOrders(); });
            AddProductCommand = new RelayCommand(_ =>
            {
                try
                {
                    var w = new ProductEditWindow(null);
                    w.Owner = Application.Current.MainWindow;
                    w.ShowDialog();
                    LoadProducts();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка окна товара:\n" + ex.Message + "\n\n" + ex.InnerException?.Message);
                }
            }); 
            EditProductCommand = new RelayCommand(_ =>
            {
                if (SelectedProduct == null)
                {
                    MessageBox.Show("Выберите товар");
                    return;
                }
                var w = new ProductEditWindow(SelectedProduct);
                w.ShowDialog();
                LoadProducts();
            });
            ShowReportsCommand = new RelayCommand(_ => SelectedTab = "Reports"); 


            LoadProducts();
            LoadOrders();


            DeleteProductCommand = new RelayCommand(_ =>
{
            if (SelectedProduct == null)
            {
                MessageBox.Show("Выберите товар");
                return;
            }

            var r = MessageBox.Show(
                $"Удалить «{SelectedProduct.Name}»?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (r != MessageBoxResult.Yes) return;

            try
            {
                if (_productService.DeleteProduct(SelectedProduct.Id))
                {
                    MessageBox.Show("Готово");
                    LoadProducts();
                }
                else
                    MessageBox.Show("Не удалось удалить");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        });

        } 

        private void LoadProducts()
        {
            try
            {
                Products.Clear();
                foreach (var p in _productService.GetAllProductsForAdmin())
                    Products.Add(p);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки товаров: " + ex.Message);
            }
        }
        private void SaveAvailability()
        {
            int changed = 0;
            foreach (var p in Products)
            {
                if (_productService.UpdateProductAvailability(p.Id, p.IsAvailable))
                    changed++;
            }

            MessageBox.Show($"Сохранено. Изменено товаров: {changed}",
                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

            LoadProducts(); 
        }
        private void LoadOrders()
        {
            try
    {
        Orders.Clear();

        var list = _orderService.GetAllOrders()
            .GroupBy(o => o.Id)
            .Select(g => g.First())
            .OrderByDescending(o => o.Id)
            .ToList();

        foreach (var o in list)
            Orders.Add(o);
    }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки заказов: " + ex.Message);
            }
        }
        private void GenerateReport()
        {
            try
            {
                var from = DateFrom.Date;
                var to = DateTo.Date.AddDays(1).AddTicks(-1); 

                var all = _orderService.GetAllOrders()
                    .Where(o => o.CreatedAt >= from && o.CreatedAt <= to)
                    .OrderByDescending(o => o.CreatedAt)
                    .ToList();

                

                ReportOrders.Clear();
                foreach (var o in all)
                    ReportOrders.Add(o);

                var sum = all.Sum(o => o.Total);
                ReportSummary = $"Период: {DateFrom:dd.MM.yyyy} – {DateTo:dd.MM.yyyy}.  " +
                                $"Заказов: {all.Count}.  Сумма: {sum:N0} ₽";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка отчёта: " + ex.Message);
            }
        }
        private void Logout()
        {
            CurrentUser.User = null;

            var login = new Window1();
            Application.Current.MainWindow = login;
            login.Show();

            
            foreach (Window w in Application.Current.Windows.Cast<Window>().ToList())
            {
                if (w != login)
                    w.Close();
            }
        } 




        private void SaveAvailability(object _)
        {
            foreach (var p in Products)
                _productService.UpdateProductAvailability(p.Id, p.IsAvailable);

            MessageBox.Show("Изменения сохранены. Недоступные товары убраны из каталога и корзин.");
        }
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        } 

    }
}
