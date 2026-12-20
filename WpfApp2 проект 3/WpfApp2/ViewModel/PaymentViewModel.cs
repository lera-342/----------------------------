using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using Interfaces;
using Ninject;

namespace WpfApp2.ViewModel
{
    public class PaymentViewModel : INotifyPropertyChanged
    {
        private readonly IOrderService _orders;
        private readonly int _orderId;
        private readonly double _amount;

        public string Title => $"Оплата заказа №{_orderId}";
        public string AmountText => $"К оплате: {_amount:N0} ₽";

        public string PayerName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string CardNumber { get; set; } = "4111 1111 1111 1111"; // демо
        public string CardExpiry { get; set; } = "12/28";
        public string CardCvc { get; set; } = "123";

        public RelayCommand PayCommand { get; }
        public RelayCommand CancelCommand { get; }
        public Action? CloseAction { get; set; }

        public PaymentViewModel(int orderId, double amount, string fullName, string email, string phone)
        {
            _orders = App.Kernel.Get<IOrderService>();
            _orderId = orderId;
            _amount = amount;

            PayerName = fullName ?? "";
            Email = email ?? "";
            Phone = phone ?? "";

            PayCommand = new RelayCommand(_ => Pay());
            CancelCommand = new RelayCommand(_ => CloseAction?.Invoke());
        }

        private void Pay()
        {
            if (string.IsNullOrWhiteSpace(PayerName) ||
                string.IsNullOrWhiteSpace(Email) ||
                string.IsNullOrWhiteSpace(Phone))
            {
                MessageBox.Show("Заполните ФИО, email и телефон");
                return;
            }

            var digits = Regex.Replace(CardNumber ?? "", @"\D", "");
            if (digits.Length < 16)
            {
                MessageBox.Show("Проверьте номер карты (нужно 16 цифр)");
                return;
            }
            if (string.IsNullOrWhiteSpace(CardExpiry) || string.IsNullOrWhiteSpace(CardCvc))
            {
                MessageBox.Show("Укажите срок действия и CVC");
                return;
            }

            // Учебная «оплата»: можно сменить статус заказа в БД
            try
            {
                _orders.MarkOrderPaid(_orderId); // если метода нет — см. ниже
            }
            catch { /* опционально */ }

            // Если добавишь MarkOrderPaid в сервис:
            

            MessageBox.Show($"Заказ №{_orderId} оплачен на сумму {_amount:N0} ₽",
                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

            CloseAction?.Invoke();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? n = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
    }
}