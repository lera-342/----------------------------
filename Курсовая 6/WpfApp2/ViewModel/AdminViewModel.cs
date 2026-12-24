using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using LiveCharts;
using LiveCharts.Wpf;

using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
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
        public RevenueReportDto? CurrentRevenueReport { get; set; }
        public RelayCommand PrintRevenueReportCommand { get; }

        public RelayCommand SaveAvailabilityCommand { get; set; }
        public RelayCommand DeleteProductCommand { get; }
        public RelayCommand LoadOrdersCommand { get; }
        public RelayCommand GenerateReportCommand { get; }
        public RelayCommand LogoutCommand { get; }
        public RelayCommand ShowProductsCommand { get; } 
        public RelayCommand ShowOrdersCommand { get; }
        public RelayCommand GenerateChartReportCommand { get; }
        public RelayCommand AddProductCommand { get; }
        public RelayCommand EditProductCommand { get; } 
        public ProductDto SelectedProduct { get; set; }
        public SeriesCollection DailySeries { get; set; } = new();
        public string[] DailyLabels { get; set; } = Array.Empty<string>();

        public SeriesCollection ProductSeries { get; set; } = new();
        public string[] ProductLabels { get; set; } = Array.Empty<string>();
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
            GenerateChartReportCommand = new RelayCommand(_ => GenerateReport());

            GenerateReportCommand = new RelayCommand(_ => GenerateReport());
            PrintRevenueReportCommand = new RelayCommand(_ =>
            {
                GenerateReport();          
                PrintRevenueReport();      
            });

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
        
        private void PrintRevenueReport()
        {
            var r = CurrentRevenueReport ?? _orderService.GetRevenueReport(DateFrom, DateTo);
            var doc = new System.Windows.Documents.FlowDocument
            {
                FontFamily = new FontFamily("Segoe UI"),
                FontSize = 14,
                PagePadding = new Thickness(40),
                ColumnWidth = double.PositiveInfinity
            };
            doc.Blocks.Add(P("Магазин комнатных ратсений 'Мандрагора'", 20, true));
            doc.Blocks.Add(P("Отчёт по выручке", 20, true));
            doc.Blocks.Add(P($"Период: {r.From:dd.MM.yyyy} - {r.To:dd.MM.yyyy}"));
            doc.Blocks.Add(P($"Количество заказов: {r.OrdersCount}"));
            doc.Blocks.Add(P($"Выручка: {r.Revenue:N0} ₽"));
            
            doc.Blocks.Add(P(""));
            doc.Blocks.Add(P("Проданные товары", 16, true));

            foreach (var p in r.Products)
            {
                doc.Blocks.Add(new System.Windows.Documents.Paragraph(
                    new System.Windows.Documents.Run(
                        $"{p.ProductName}: {p.Quantity} шт. на {p.Sum:N0} ₽")));
            }

            
            var preview = new ReportPreviewWindow(doc)
            {
                Owner = Application.Current.MainWindow
            };
            preview.ShowDialog();


        }
        private void BuildCharts(RevenueReportDto report, List<OrderDto> ordersInPeriod)
        {
            var daily = ordersInPeriod
                .GroupBy(o => o.CreatedAt.ToLocalTime().Date)
                .Select(g => new { Day = g.Key, Sum = g.Sum(x => x.Total) })
                .OrderBy(x => x.Day)
                .ToList();

            DailyLabels = daily.Select(d => d.Day.ToString("dd.MM")).ToArray();
            DailySeries = new SeriesCollection
    {
        new ColumnSeries
        {
            Title = "Выручка",
            Values = new ChartValues<double>(daily.Select(d => d.Sum))
        }
    };

            var top = (report.Products ?? new List<ProductSalesLineDto>())
                .Take(8)
                .ToList();

            ProductLabels = top.Select(p =>
                p.ProductName.Length > 12 ? p.ProductName[..12] + "…" : p.ProductName).ToArray();

            ProductSeries = new SeriesCollection
    {
        new ColumnSeries
        {
            Title = "Продажи",
            Values = new ChartValues<double>(top.Select(p => p.Sum))
        }
    };

            OnPropertyChanged(nameof(DailySeries));
            OnPropertyChanged(nameof(DailyLabels));
            OnPropertyChanged(nameof(ProductSeries));
            OnPropertyChanged(nameof(ProductLabels));
        }
        private void GenerateReport()
        {
            try
            {
                var report = _orderService.GetRevenueReport(DateFrom, DateTo);
                CurrentRevenueReport = report;
                OnPropertyChanged(nameof(CurrentRevenueReport));

                
                var fromUtc = DateFrom.Date.ToUniversalTime();
                var toUtc = DateTo.Date.AddDays(1).ToUniversalTime();
                var inPeriod = _orderService.GetAllOrders()
   .Where(o => o.CreatedAt >= fromUtc && o.CreatedAt < toUtc)
   .ToList();
                ReportOrders.Clear();

                
                foreach (var o in _orderService.GetAllOrders() 
                .Where(o => o.CreatedAt.Date >= DateFrom.Date && o.CreatedAt.Date <= DateTo.Date))
                    ReportOrders.Add(o);
                




                ReportSummary =
                    $"Период: {report.From:dd.MM.yyyy} – {report.To:dd.MM.yyyy}\n" +
                    $"Заказов: {report.OrdersCount}\n" +
                    $"Выручка: {report.Revenue:N0} ₽\n";
                

                BuildCharts(report, inPeriod);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка отчёта: " + ex.Message);
            }
        }
        private static Paragraph P(string text, double size = 14, bool bold = false)
        {
            var run = new Run(text);
            var p = new Paragraph(run) { Margin = new Thickness(0, 0, 0, 6), FontSize = size };
            if (bold) p.FontWeight = FontWeights.Bold;
            return p;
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
