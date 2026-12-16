using System;
using System.Collections.Generic;
using System.Linq;
using Algorithms.Lab4.Models;

namespace Algorithms.Lab4.Task3_StringSort;

public class RadixStringSort : IStringSortAlgorithm
{
    public string Name => "Radix (LSD) для строк";
    public List<SortSnapshot> Snapshots { get; } = new();

    public List<string> Execute(List<string> words)
    {
        Snapshots.Clear();
        if (words.Count == 0) return words;

        int maxLen = words.Max(w => w.Length);
        var padded = words.Select(w => w.PadRight(maxLen, '\0')).ToList();

        Snapshots.Add(new SortSnapshot
        {
            CurrentRows = words.ToArray(),
            Explanation = $"Максимальная длина слова: {maxLen}. Дополняем короткие слова пустыми символами. Начинаем сортировку с ПОСЛЕДНЕЙ буквы (LSD)."
        });

        for (int pos = maxLen - 1; pos >= 0; pos--)
        {
            var buckets = new SortedDictionary<char, List<string>>();
            foreach (var w in padded)
            {
                char c = w[pos];
                if (!buckets.ContainsKey(c)) buckets[c] = new List<string>();
                buckets[c].Add(w);
            }

            // Визуализация "словарика"
            var displayBuckets = new Dictionary<char, List<string>>();
            foreach (var kv in buckets)
            {
                char displayKey = kv.Key == '\0' ? '␣' : kv.Key;
                displayBuckets[displayKey] = kv.Value.Select(s => s.TrimEnd('\0')).ToList();
            }

            var beforeRows = padded.Select(s => s.TrimEnd('\0')).ToArray();
            Snapshots.Add(new SortSnapshot
            {
                CurrentRows = beforeRows,
                Buckets = displayBuckets,
                Explanation = $"Позиция {pos} (с конца). Раскладываем слова по «ведрам» — в каждое ведро попадают слова с одинаковым символом на этой позиции."
            });

            padded.Clear();
            foreach (var kv in buckets)
                padded.AddRange(kv.Value);

            var afterRows = padded.Select(s => s.TrimEnd('\0')).ToArray();
            Snapshots.Add(new SortSnapshot
            {
                CurrentRows = afterRows,
                Buckets = displayBuckets,
                Explanation = $"Собираем вёдра в порядке символов от «␣» до «z» по позиции {pos} (с конца)."
            });
        }

        var result = padded.Select(w => w.TrimEnd('\0')).ToList();
        Snapshots.Add(new SortSnapshot
        {
            CurrentRows = result.ToArray(),
            IsCompleted = true,
            Explanation = "Radix-сортировка завершена!"
        });
        return result;
    }
}
