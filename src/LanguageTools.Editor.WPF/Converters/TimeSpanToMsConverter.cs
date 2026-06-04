using System;
using System.Globalization;
using System.Windows.Data;

namespace LanguageTools.Editor.WPF.Converters;

public class TimeSpanToMsConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is TimeSpan timeSpan)
            return timeSpan.TotalMilliseconds;
        
        throw new ArgumentException("Value is not TimeSpan");
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is double milliseconds) 
            return TimeSpan.FromMilliseconds(milliseconds);
        
        throw new ArgumentException("Value is not double");
    }
}