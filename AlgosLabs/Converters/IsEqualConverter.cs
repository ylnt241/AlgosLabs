using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace AlgosLabs.Converters;

public class IsEqualConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is int intValue && parameter is string p && int.TryParse(p, out var paramValue))
            return intValue == paramValue;
        return false;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}