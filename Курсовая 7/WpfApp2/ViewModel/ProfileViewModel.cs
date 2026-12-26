using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Interfaces;
using Ninject;

namespace WpfApp2.ViewModel
{
    public class ProfileViewModel : INotifyPropertyChanged
    {
        private readonly IOrderService _orders;
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone {  get; set; }
        public string Login {  get; set; }
        public ObservableCollection<OrderDto> Orders { get; set; } = new();

        public RelayCommand SaveCommand { get; }
        public RelayCommand LogoutCommand { get; }
        public RelayCommand RefreshOrdersCommand { get; } 
        public ProfileViewModel()
        {
            _orders = App.Kernel.Get<IOrderService>();
            SaveCommand = new RelayCommand(_ => Save());
            RefreshOrdersCommand = new RelayCommand(_ => LoadOrders());
            LogoutCommand = new RelayCommand(_ => Logout());

            Load();
        } 
        private void Load()
        {
            if (CurrentUser.User == null) return;
            var p = _orders.GetProfile(CurrentUser.User.Id);
            if (p == null) return;
            Login = p.Login;
            FullName = p.Full_name;
            Email = p.Email;
            Phone = p.Phone;
            OnPropertyChanged(nameof(Login));
            OnPropertyChanged(nameof(FullName));
            OnPropertyChanged(nameof(Email));
            OnPropertyChanged(nameof(Phone));
            LoadOrders();
        }
        private void Logout()
        {
            CurrentUser.User = null;

            var login = new Window1();
            Application.Current.MainWindow = login;
            login.Show();

            
            foreach (Window w in Application.Current.Windows.Cast<Window>().ToList())
            {
                if (!ReferenceEquals(w, login))
                    w.Close();
            }
        }
        private void Save()
        {
            if (CurrentUser.User == null) return;

            if (string.IsNullOrWhiteSpace(FullName) ||
                string.IsNullOrWhiteSpace(Email) ||
                string.IsNullOrWhiteSpace(Phone))
            {
                MessageBox.Show("Заполните ФИО, почту и телефон");
                return;
            }

            _orders.UpdateProfile(CurrentUser.User.Id, FullName, Email, Phone);
            MessageBox.Show("Профиль сохранён");
            foreach (Window w in Application.Current.Windows)
            {
                if (w is ProfileWindow)
                {
                    w.Close();
                    break;
                }
            }
        }
        private void LoadOrders()
        {
            Orders.Clear();
            if (CurrentUser.User == null) return;
            foreach (var o in _orders.GetOrderHistory(CurrentUser.User.Id))
                Orders.Add(o);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string n = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));


    }
}
