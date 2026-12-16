using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace AlgosLabs.Converters;

public class HighlightConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isHighlighted && isHighlighted)
            return new SolidColorBrush(Color.Parse("#FFD700")); // Жёлтый для подсветки
        return new SolidColorBrush(Color.Parse("#FFFFFF")); // Белый по умолчанию
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}