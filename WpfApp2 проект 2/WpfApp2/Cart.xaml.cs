using System;
using System.Windows;
using System.Windows.Controls;

using BLL;
using Ninject;
using WpfApp2.ViewModel;


namespace WpfApp2
{
    public partial class CartPage : Page
    {
        public CartPage()
        {
            InitializeComponent();
            DataContext = App.Kernel.Get<CartViewModel>();
        }

        
    }
}