using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Interfaces;
using Ninject;
using WpfApp2.ViewModel;

namespace WpfApp2
{
    /// <summary>
    /// Логика взаимодействия для Window3.xaml
    /// </summary>
    public partial class PaymentWindow : Window 
    {
        public PaymentWindow(int orderId, double amount, string fullName, string email, string phone)
        {
            InitializeComponent();
            var vm = new PaymentViewModel(orderId, amount, fullName, email, phone);
            vm.CloseAction = () =>
            {
                DialogResult = true;
                Close();
            };
            DataContext = vm;
        }
    }
}
