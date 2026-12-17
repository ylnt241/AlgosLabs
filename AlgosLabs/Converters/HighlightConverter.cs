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
        {
            // Полупрозрачный оранжевый: поверх тёмной темы получается тёмный
            // оттенок (для светлого текста), поверх светлой — светлый (для тёмного).
            if (parameter is string p && p == "Strong")
                return new SolidColorBrush(Color.FromArgb(150, 255, 160, 0));

            return new SolidColorBrush(Color.FromArgb(110, 255, 215, 0));
        }
        return Brushes.Transparent;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
