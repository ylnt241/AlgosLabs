using System;
using System.Collections.Generic;
using System.Linq;
using Algorithms.Lab4.Models;

namespace Algorithms.Lab4.Task3_StringSort;

public class RadixStringSort : IStringSortAlgorithm
{
    public string Name => "Radix (LSD) для строк";
    public List<SortSnapshot> Snapshots { get; } = new();

    public List<string> Execute(List<string> words, bool recordSnapshots = true)
    {
        Snapshots.Clear();
        if (words.Count == 0)
        {
            if (recordSnapshots)
            {
                Snapshots.Add(new SortSnapshot
                {
                    CurrentRows = Array.Empty<string>(),
                    IsCompleted = true,
                    Explanation = "Список пуст — сортировать нечего."
                });
            }
            return new List<string>();
        }

        int maxLen = words.Max(w => w.Length);
        var padded = words.Select(w => w.PadRight(maxLen, '\0')).ToList();

        if (recordSnapshots)
        {
            Snapshots.Add(new SortSnapshot
            {
                CurrentRows = words.ToArray(),
                Explanation = $"Максимальная длина слова: {maxLen}. Дополняем короткие слова пустыми символами. Начинаем сортировку с ПОСЛЕДНЕЙ буквы (LSD)."
            });
        }

        for (int pos = maxLen - 1; pos >= 0; pos--)
        {
            var beforeRows = padded.Select(s => s.TrimEnd('\0')).ToArray();

            if (recordSnapshots)
            {
                Snapshots.Add(new SortSnapshot
                {
                    CurrentRows = beforeRows,
                    Explanation = $"Позиция {pos} (с конца). Раскладываем слова по «ведрам» — в каждое ведро попадают слова с одинаковым символом на этой позиции."
                });
            }

            var buckets = new SortedDictionary<char, List<string>>();

            for (int i = 0; i < padded.Count; i++)
            {
                var word = padded[i];
                char c = word[pos];
                if (!buckets.TryGetValue(c, out var bucket))
                {
                    bucket = new List<string>();
                    buckets[c] = bucket;
                }
                bucket.Add(word);

                if (recordSnapshots)
                {
                    char displayKey = c == '\0' ? '␣' : c;
                    var partialBuckets = BuildDisplayBuckets(buckets);
                    string shownWord = word.TrimEnd('\0');

                    Snapshots.Add(new SortSnapshot
                    {
                        CurrentRows = beforeRows,
                        ActiveRowIndex1 = i,
                        ActiveBucketKey = displayKey,
                        Buckets = partialBuckets,
                        Explanation = $"Берём слово «{shownWord}»: символ на позиции {pos} (с конца) — «{displayKey}». Кладём его в ведро «{displayKey}»."
                    });
                }
            }

            padded = buckets.Values.SelectMany(list => list).ToList();

            if (recordSnapshots)
            {
                var finalBuckets = BuildDisplayBuckets(buckets);
                var afterRows = padded.Select(s => s.TrimEnd('\0')).ToArray();

                foreach (var kv in buckets)
                {
                    char displayKey = kv.Key == '\0' ? '␣' : kv.Key;
                    var wordsInBucket = kv.Value.Select(s => s.TrimEnd('\0'));

                    Snapshots.Add(new SortSnapshot
                    {
                        CurrentRows = afterRows,
                        ActiveBucketKey = displayKey,
                        Buckets = finalBuckets,
                        Explanation = $"Собираем ведро «{displayKey}»: {string.Join(", ", wordsInBucket)}. Слова записываются в новом порядке."
                    });
                }
            }
        }

        var result = padded.Select(w => w.TrimEnd('\0')).ToList();
        if (recordSnapshots)
        {
            Snapshots.Add(new SortSnapshot
            {
                CurrentRows = result.ToArray(),
                IsCompleted = true,
                Explanation = "Radix-сортировка завершена!"
            });
        }
        return result;
    }

    private static Dictionary<char, List<string>> BuildDisplayBuckets(SortedDictionary<char, List<string>> buckets)
    {
        var display = new Dictionary<char, List<string>>();
        foreach (var kv in buckets)
        {
            char displayKey = kv.Key == '\0' ? '␣' : kv.Key;
            display[displayKey] = kv.Value.Select(s => s.TrimEnd('\0')).ToList();
        }
        return display;
    }
}
