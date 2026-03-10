using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows;

namespace prodruler.src.converters
{
    internal class BoolToStringConverter : IValueConverter
    {
        public object Convert(object input, Type targetType, object parameter, CultureInfo culture)
        {
            bool value = (bool)input;
            string[] prms = (parameter as string).Split(',');
            if (prms.Length != 2)
                return null;
            return value ? prms[0] : prms[1];
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return DependencyProperty.UnsetValue;
        }
    }
}
