using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace LanguageTools.Editor.WPF.Converters;

public class BoolToVisibilityConverter : IValueConverter
{
    public bool Inverted { get; set; }
    
    public bool Collapse { get; set; }
    
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool booleann)
        {
            bool valueToConvert = Inverted ? !booleann : booleann;
            return valueToConvert ? Visibility.Visible : Collapse
                ? Visibility.Collapsed : Visibility.Hidden;
        }

        return null;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}