using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace AlgosLabs.Converters;

public class ValueToHeightConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is int v && parameter is string s && double.TryParse(s, out double max))
            return Math.Max(5, (v / 100.0) * max);
        return 10.0;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}