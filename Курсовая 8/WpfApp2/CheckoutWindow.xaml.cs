using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.IO;
using Microsoft.Web.WebView2.Core;
using WpfApp2.ViewModel;

namespace WpfApp2
{
    /// <summary>
    /// Логика взаимодействия для CheckoutWindow.xaml
    /// </summary>
    public partial class CheckoutWindow : Window
    {
        public CheckoutWindow()
        {
            InitializeComponent();
            DataContext = new CheckoutViewModel();
            Loaded += CheckoutWindow_Loaded;
        }
        private async void CheckoutWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                await MapView.EnsureCoreWebView2Async(null);

                MapView.CoreWebView2.WebMessageReceived += CoreWebView2_WebMessageReceived;

                
                var path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "map.html");
                if (!File.Exists(path))
                {
                    MessageBox.Show("Не найден файл карты: " + path);
                    return;
                }

                MapView.CoreWebView2.Navigate(new Uri(path).AbsoluteUri);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Карта не загрузилась: " + ex.Message);
            }
        }
        
        private void CoreWebView2_WebMessageReceived(
            object sender,
            CoreWebView2WebMessageReceivedEventArgs e)
        {
            try
            {

                string json = e.TryGetWebMessageAsString();
                if (string.IsNullOrWhiteSpace(json))
                    json = e.WebMessageAsJson;

                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                
                if (root.ValueKind == JsonValueKind.String)
                    root = JsonDocument.Parse(root.GetString()!).RootElement;

                double lat = root.GetProperty("lat").GetDouble();
                double lon = root.GetProperty("lon").GetDouble();
                string address = root.TryGetProperty("address", out var a)
                    ? (a.GetString() ?? "")
                    : "";

                Dispatcher.Invoke(() =>
                {
                    if (DataContext is CheckoutViewModel vm)
                    {
                        vm.DeliveryLat = lat;
                        vm.DeliveryLon = lon;
                        vm.DeliveryAddress = address;
                    }
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка разбора точки карты: " + ex.Message);
            }
        }
    }
}
