using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using BLL;
using Domain;
using Interfaces;
using Ninject;

namespace WpfApp2.ViewModel
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        private string _login;
        private string _password;
        private readonly IAuthService _authService;
        public RelayCommand OpenRegisterCommand { get; set; }
        public RelayCommand LoginAdminCommand { get; set; }

        public string Login
        {
            get => _login;
            set { _login = value; OnPropertyChanged(); }
        }

        public string Password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(); }
        }

        public RelayCommand LoginCommand { get; set; }

        public LoginViewModel()
        {
            LoginCommand = new RelayCommand(DoLogin);
            LoginAdminCommand = new RelayCommand(DoLoginAdmin);
            _authService = App.Kernel.Get<IAuthService>();
            OpenRegisterCommand = new RelayCommand((obj) => {
                var regWindow = new Window2();
                regWindow.Show();
                
            });
        }

        private void DoLogin(object parameter)
        {
            //var user = _authService.Login(Login, Password, UserRole.CUSTOMER);
            //if (user == null)
            //{
            //    MessageBox.Show("Неверный логин/пароль или у вас нет прав покупателя");
            //    return;
            //} 
            CurrentUser.User = new UserDto
            {
                Id = 1,                    
                Login = "login",
                Role = "CUSTOMER"
                
            };

            //CurrentUser.User = user;
            OpenMainWindow();
        }
        private void DoLoginAdmin(object parameter)
        {
            //var user = _authService.Login(Login, Password, UserRole.ADMINISTRATOR);
            //if (user == null)
            //{
            //    MessageBox.Show("Неверный логин/пароль или у вас нет прав администратора");
            //    return;
            //}

            //CurrentUser.User = user; 
            try
            {
                
                OpenAdminWindow();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка открытия админ-окна:\n" + ex.Message);
            }
            
        }
        private void OpenMainWindow()
        {
            var main = new MainWindow();
            Application.Current.MainWindow = main;
            main.Show();
            CloseLoginWindows();
        }
        private void OpenAdminWindow()
        {
            var admin = new AdminWindow();
            Application.Current.MainWindow = admin;
            admin.Show();
            CloseLoginWindows();
        }
        private void CloseLoginWindows()
        {
            foreach (Window w in Application.Current.Windows.Cast<Window>().ToList())
            {
                if (w is Window1 || w is Window2)
                    w.Close();
            }
        }
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}