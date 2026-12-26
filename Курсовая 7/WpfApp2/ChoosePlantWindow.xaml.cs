using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using BLL;
using Interfaces;
using WpfApp2.ViewModel;


namespace WpfApp2
{
    public partial class ChoosePlantWindow : Window
    {
        

        public ChoosePlantWindow(IEnumerable<CartItemDto> plants)
        {
            InitializeComponent();
            
            DataContext = new ChoosePlantViewModel(plants);
        }

        
    }
}