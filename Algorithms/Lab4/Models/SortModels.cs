using System;
using System.Collections.Generic;

namespace Algorithms.Lab4.Models;

public class FileTableSnapshot
{
    public string FileName { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public List<string> Rows { get; set; } = new();
    public int ActiveRowIndex { get; set; } = -1;
}

public class SortSnapshot
{
    public int[]? ArrayData { get; set; }
    public string[]? CurrentRows { get; set; }
    public Dictionary<char, List<string>>? Buckets { get; set; }

    // Для внешней сортировки: полная таблица и индексы активных строк
    public List<string>? FullTable { get; set; }
    // Снимки текущих файлов (входной, временные, результат)
    public List<FileTableSnapshot>? Files { get; set; }
    // Индексы активных строк (для таблиц и для списка слов в строковых сортировках)
    public int ActiveRowIndex1 { get; set; } = -1;
    public int ActiveRowIndex2 { get; set; } = -1;
    // Символ активного ведра (для визуализации Radix-сортировки)
    public char? ActiveBucketKey { get; set; }

    public string Explanation { get; set; } = string.Empty;
    public string SimpleExplanation { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
}

public class SortLogEntry
{
    public DateTime Time { get; } = DateTime.Now;
    public string ActionType { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
}