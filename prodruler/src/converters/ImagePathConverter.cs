using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;

namespace prodruler.src.converters
{
    internal class ImagePathConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string defaultPath = @"image_null.jpg";
            string imageDir = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"../../img/"));
            string path = value as string;
            string fullPath = "";
            if (path == null)
            {
                fullPath = imageDir + defaultPath;
            }
            fullPath = imageDir + path;
            if (!File.Exists(fullPath))
            {
                fullPath = imageDir + defaultPath;
            }
            return fullPath;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return DependencyProperty.UnsetValue;
        }
    }
}
