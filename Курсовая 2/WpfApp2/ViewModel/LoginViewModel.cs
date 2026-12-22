using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using BLL;
using Ninject;
using Interfaces;

namespace WpfApp2.ViewModel
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        private string _login;
        private string _password;
        private readonly IAuthService _authService;
        public RelayCommand OpenRegisterCommand { get; set; }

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
            _authService = App.Kernel.Get<IAuthService>();
            OpenRegisterCommand = new RelayCommand((obj) => {
                var regWindow = new Window2();
                regWindow.Show();
                // Закрыть текущее окно (если нужно)
            });
        }

        private void DoLogin(object parameter)
        {
            var user = _authService.Login(Login, Password);
            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль");
                return;
            }

            CurrentUser.User = user;

            var main = new MainWindow();
            Application.Current.MainWindow = main;  // главное окно приложения = MainWindow 
            

            main.Show(); 
            main.Activate();
            

            // Закрываем именно окно входа, а не Windows[0]
            foreach (Window w in Application.Current.Windows.Cast<Window>().ToList())
            {
                if (ReferenceEquals(w, main)) continue;
                if (w is Window1)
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