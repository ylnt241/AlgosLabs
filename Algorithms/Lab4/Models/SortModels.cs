using System;
using System.Collections.Generic;

namespace Algorithms.Lab4.Models;

public class SortSnapshot
{
    public int[]? ArrayData { get; set; }
    public string[]? CurrentRows { get; set; }
    public Dictionary<char, List<string>>? Buckets { get; set; }

    // Для внешней сортировки: полная таблица и индексы активных строк
    public List<string>? FullTable { get; set; }
    public int ActiveRowIndex1 { get; set; } = -1;
    public int ActiveRowIndex2 { get; set; } = -1;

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