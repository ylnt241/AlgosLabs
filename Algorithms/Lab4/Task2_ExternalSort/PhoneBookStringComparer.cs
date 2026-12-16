using System;

namespace Algorithms.Lab4.Task2_ExternalSort;

public static class PhoneBookStringComparer
{
    /// Посимвольное сравнение двух строк по кодам символов (как в телефонном справочнике).
    /// Возвращает: &lt;0 если a &lt; b, 0 если равны, &gt;0 если a &gt; b.
    public static int Compare(string? a, string? b)
    {
        if (a == null && b == null) return 0;
        if (a == null) return -1;
        if (b == null) return 1;

        int len = Math.Min(a.Length, b.Length);
        for (int i = 0; i < len; i++)
        {
            if (a[i] != b[i]) return a[i] - b[i];
        }
        return a.Length - b.Length;
    }

    public static string GetColumn(string line, int columnIndex, char delimiter)
    {
        var parts = line.Split(delimiter);
        if (columnIndex >= parts.Length) return string.Empty;
        return parts[columnIndex].Trim();
    }
}