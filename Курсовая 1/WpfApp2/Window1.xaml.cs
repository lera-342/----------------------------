using System.Windows;
using BLL; 

namespace WpfApp2
{
    public partial class Window1 : Window
    {
        public Window1()
        {
            InitializeComponent();
        }

        private void Enter(object sender, RoutedEventArgs e)
        {
            string login = log.Text.Trim();
            string password = pas.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Заполните логин и пароль");
                return;
            }

            var authService = new AuthService();
            var user = authService.Login(login, password); // вызов bll 

            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль");
                return;
            }

            CurrentUser.User = user; // Сохраняем dto
            MainWindow main = new MainWindow();
            main.Show();
            this.Close();
        }

        private void BtnToRegister_Click(object sender, RoutedEventArgs e)
        {
            Window2 wind2 = new Window2();
            wind2.Show();
            this.Close();
        }

        
    }
}