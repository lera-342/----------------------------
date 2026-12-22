using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media.Imaging; 

namespace WpfApp2
{
    public class ImagePathConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string imagePath = value as string;
            if (string.IsNullOrEmpty(imagePath)) return null;

            try
            {
                
                return new BitmapImage(new Uri($"pack://application:,,,/Images/{imagePath}"));
            }
            catch
            {
                return null; 
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}