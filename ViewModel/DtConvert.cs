using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace SalesSmartApp.Converters
{
    public class DtConvert : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is DateOnly dateOnly)
            {
                if (dateOnly.Year <= 1)
                    return "No Date"; // Prevents showing 01-01-0001

                return dateOnly.ToString("dd-MM-yyyy", culture);
            }
            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException(); // One-way binding only
        }
    }
}