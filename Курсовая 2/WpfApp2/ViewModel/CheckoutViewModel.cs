using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using Interfaces;
using Ninject;

namespace WpfApp2.ViewModel
{
    public class CheckoutViewModel : INotifyPropertyChanged
    {
        private readonly IOrderService _orders;
        private bool _isPickup = true; 


        public bool IsPickup
        {
            get => _isPickup;
            set { _isPickup = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsDelivery)); }
        }
        public bool IsDelivery
        {
            get => !_isPickup;
            set { IsPickup = !value; }
        }

        public ObservableCollection<string> PickupPoints { get; } = new();
        public string SelectedPickupPoint { get; set; }
        public string DeliveryAddress { get; set; }
        public double? DeliveryLat { get; set; }
        public double? DeliveryLon { get; set; }

        public RelayCommand ConfirmCommand { get; }

        public CheckoutViewModel()
        {
            _orders = App.Kernel.Get<IOrderService>();
            foreach (var p in _orders.GetPickupPoints())
                PickupPoints.Add(p);
            if (PickupPoints.Count > 0)
                SelectedPickupPoint = PickupPoints[0];

            ConfirmCommand = new RelayCommand(_ => Confirm());
        }

        private void Confirm()
        {
            if (CurrentUser.User == null) return;

            string type = IsPickup ? "Самовывоз" : "Доставка";
            int id = _orders.CreateOrder(
                CurrentUser.User.Id,
                type,
                IsPickup ? SelectedPickupPoint : null,
                IsDelivery ? DeliveryAddress : null,
    IsDelivery ? DeliveryLat : null,
    IsDelivery ? DeliveryLon : null);

            if (id == 0)
            {
                MessageBox.Show("Не удалось оформить заказ. Проверьте профиль, корзину и адрес/пункт.");
                return;
            }

            MessageBox.Show($"Заказ №{id} оформлен");
            CartEvents.Raise();
            foreach (Window w in Application.Current.Windows)
                if (w is CheckoutWindow) { w.Close(); break; }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string n = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
    }
}
