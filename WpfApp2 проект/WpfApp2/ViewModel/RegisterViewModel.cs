using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using BLL;
using Ninject;
using Interfaces;

namespace WpfApp2.ViewModel
{
    public class RegisterViewModel : INotifyPropertyChanged
    {
        private string _login;
        private string _password;
        private string _password1;
        public RelayCommand OpenAuthCommand { get; set; }
        private readonly IAuthService _registerService;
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
        public string Password1
        {
            get => _password1;
            set { _password1 = value; OnPropertyChanged(); }
        }
        public RelayCommand RegisterCommand { get; set; }
        
        public RegisterViewModel()
        {
            RegisterCommand = new RelayCommand(DoRegister);
            _registerService = App.Kernel.Get<IAuthService>();
            OpenAuthCommand = new RelayCommand((obj) =>
            {
                var authWindow = new Window1(); 
                authWindow.Show();

                
                System.Windows.Application.Current.Windows[0].Close();
            });
        }
        private void DoRegister(object parameter)
        {
            if (string.IsNullOrEmpty(Login) || string.IsNullOrEmpty(Password))
            {
                System.Windows.MessageBox.Show("Заполните логин и пароль");
                return;
            }

            // 2. Проверка на совпадение паролей
            if (Password != Password1)
            {
                System.Windows.MessageBox.Show("Пароли не совпадают");
                return;
            }

            // 3. Вызов BLL (передаем out переменную для ошибки)
            string errorMessage;
            bool success = _registerService.Register(Login, Password, out errorMessage);

            if (success)
            {
                System.Windows.MessageBox.Show("Регистрация прошла успешно!");

                // Переходим на окно входа
                var authWindow = new Window1();
                authWindow.Show();
                System.Windows.Application.Current.Windows[0].Close();
            }
            else
            {
                System.Windows.MessageBox.Show(errorMessage, "Ошибка регистрации");
            }
        }
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
