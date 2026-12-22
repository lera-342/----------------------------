using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using BLL;
using Interfaces;
using Ninject;

namespace WpfApp2.ViewModel
{
    public class ProductEditViewModel : INotifyPropertyChanged
    {
        private readonly IProductService _products;
        private readonly bool _isNew;

        public string Title => _isNew ? "Добавление товара" : "Редактирование товара";
        public ObservableCollection<string> Types { get; } = new() { "Plant", "Pot" };

        private string _type = "Plant";
        public string Type
        {
            get => _type;
            set
            {
                _type = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsPlant));
                OnPropertyChanged(nameof(IsPot));
            }
        }

        public bool IsTypeEditable => _isNew;
        public bool IsPlant => Type == "Plant";
        public bool IsPot => Type == "Pot";

        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public double Price { get; set; }
        public int Quantity { get; set; }
        public string ImagePath { get; set; } = "";
        public string ImagePathTop { get; set; } = "";
        public double RecomDiameter { get; set; }
        public double DiameterInner { get; set; }
        public bool IsAvailable { get; set; } = true;

        public RelayCommand SaveCommand { get; }
        public RelayCommand CancelCommand { get; }
        public Action? CloseAction { get; set; }

        public ProductEditViewModel(ProductDto? existing)
        {
            _products = App.Kernel.Get<IProductService>();
            _isNew = existing == null;

            if (existing != null)
            {
                Id = existing.Id;
                Name = existing.Name;
                Description = existing.Description ?? "";
                Price = existing.Price;
                Quantity = existing.Quantity;
                ImagePath = existing.ImagePath ?? "";
                ImagePathTop = existing.ImagePathTop ?? "";
                Type = string.IsNullOrEmpty(existing.Type) ? "Plant" : existing.Type;
                RecomDiameter = existing.RecomDiameter;
                DiameterInner = existing.DiameterInner;
                IsAvailable = existing.IsAvailable;
            }

            SaveCommand = new RelayCommand(_ => Save());
            CancelCommand = new RelayCommand(_ => CloseAction?.Invoke());
        }

        private void Save()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                MessageBox.Show("Укажите название");
                return;
            }
            if (Price < 0 || Quantity < 0)
            {
                MessageBox.Show("Цена и количество не могут быть отрицательными");
                return;
            }

            var dto = new ProductDto
            {
                Id = Id,
                Name = Name.Trim(),
                Description = Description,
                Price = Price,
                Quantity = Quantity,
                ImagePath = ImagePath,
                ImagePathTop = ImagePathTop,
                Type = Type,
                RecomDiameter = RecomDiameter,
                DiameterInner = DiameterInner,
                IsAvailable = IsAvailable
            };

            try
            {
                bool ok = _isNew
                    ? _products.CreateProduct(dto)
                    : _products.UpdateProduct(dto);

                if (!ok)
                {
                    MessageBox.Show("Не удалось сохранить");
                    return;
                }

                MessageBox.Show(_isNew ? "Товар добавлен" : "Товар обновлён");
                CloseAction?.Invoke();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? n = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
    }
}