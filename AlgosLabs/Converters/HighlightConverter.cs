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
            return new SolidColorBrush(Color.FromArgb(110, 255, 215, 0)); // Полупрозрачный жёлтый — виден в тёмной и светлой теме
        return Brushes.Transparent; // Прозрачный фон по умолчанию
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}