using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using BLL;
using Ninject;
using Interfaces;


namespace WpfApp2.ViewModel
{
    public class ChoosePlantViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<CartItemDto> Plants { get; set; }
        public RelayCommand SelectPlantCommand { get; set; }

        public ChoosePlantViewModel(IEnumerable<CartItemDto> plantsInCart)
        {
            Plants = new ObservableCollection<CartItemDto>(
                plantsInCart.Where(p => p.Type == "Plant"));

            SelectPlantCommand = new RelayCommand(SelectPlant);
        }

        private void SelectPlant(object parameter)
        {
            if (parameter is not CartItemDto plant) return;

            var ctor = new ConstructorWindow(plant.ProductId); 
            ctor.ShowDialog();

            foreach (Window w in Application.Current.Windows)
            {
                if (w is ChoosePlantWindow) { w.Close(); break; }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}