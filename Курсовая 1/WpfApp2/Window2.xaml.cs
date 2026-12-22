using System.Windows;
using BLL; 

namespace WpfApp2
{
    public partial class Window2 : Window
    {
        public Window2()
        {
            InitializeComponent();
        }

        private void BtnToLogin_Click(object sender, RoutedEventArgs e)
        {
            Window1 loginWindow = new Window1();
            loginWindow.Show();
            this.Close();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string login = log.Text.Trim();
            string password = pas.Password;
            string password2 = pas1.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Логин и пароль обязательны.");
                return;
            }
            if (password != password2)
            {
                MessageBox.Show("Пароли не совпадают");
                return;
            }

            var authService = new AuthService();
            string errorMessage;
           
            bool success = authService.Register(login, password, out errorMessage);
            
            if (success)
            {
                MessageBox.Show("Регистрация прошла успешно!");
                Window1 loginWindow = new Window1();
                loginWindow.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show(errorMessage, "Ошибка");
            }
        }
    }
}