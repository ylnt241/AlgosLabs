using System.Collections.Generic;
using System.IO;
using System.Linq;
using Algorithms.Lab4.Models;

namespace Algorithms.Lab4.Task2_ExternalSort;

public class MultiwayMerge : IExternalSortAlgorithm
{
    public List<SortSnapshot> Snapshots { get; } = new();
    private const int Ways = 3;

    public void Execute(ExternalSortConfig config)
    {
        Snapshots.Clear();
        var lines = File.ReadAllLines(config.InputFilePath).ToList();

        Snapshots.Add(new SortSnapshot
        {
            FullTable = new List<string>(lines),
            ActiveRowIndex1 = -1,
            Explanation = "Исходная таблица.",
            SimpleExplanation = "Вот все строки файла. Будем сортировать в 3 пути."
        });

        var temps = Enumerable.Range(0, Ways).Select(_ => Path.GetTempFileName()).ToArray();
        var result = new List<string>();

        try
        {
            long total = CountLines(config.InputFilePath);
            int seriesLength = 1;

            while (seriesLength < total)
            {
                DistributeMulti(config.InputFilePath, temps, seriesLength);
                MergeMulti(temps, result, config, lines);
                seriesLength *= Ways;
            }

            Snapshots.Add(new SortSnapshot
            {
                FullTable = new List<string>(result),
                IsCompleted = true,
                Explanation = "Многопутевое слияние завершено.",
                SimpleExplanation = "Готово! Все строки отсортированы."
            });
        }
        finally
        {
            foreach (var t in temps) if (File.Exists(t)) File.Delete(t);
        }
    }

    private static long CountLines(string path)
    {
        long c = 0;
        using var r = new StreamReader(path);
        while (r.ReadLine() != null) c++;
        return c;
    }

    private void DistributeMulti(string input, string[] temps, int seriesLength)
    {
        using var r = new StreamReader(input);
        var writers = temps.Select(t => new StreamWriter(t)).ToArray();
        try
        {
            int idx = 0, count = 0;
            string? line;
            while ((line = r.ReadLine()) != null)
            {
                writers[idx].WriteLine(line);
                if (++count == seriesLength) { count = 0; idx = (idx + 1) % Ways; }
            }
        }
        finally { foreach (var w in writers) w.Dispose(); }
    }

    private void MergeMulti(string[] temps, List<string> result, ExternalSortConfig config, List<string> lines)
    {
        var lists = temps.Select(ReadAll).ToArray();
        var idx = new int[Ways];

        while (true)
        {
            int minIdx = -1;
            string? minVal = null;

            for (int i = 0; i < Ways; i++)
            {
                if (idx[i] >= lists[i].Count) continue;
                var v = PhoneBookStringComparer.GetColumn(lists[i][idx[i]], config.SortColumnIndex, config.Delimiter);
                if (minVal == null || PhoneBookStringComparer.Compare(v, minVal) < 0)
                {
                    minVal = v;
                    minIdx = i;
                }
            }

            if (minIdx == -1) break;

            var chosen = lists[minIdx][idx[minIdx]];
            idx[minIdx]++;
            result.Add(chosen);

            var fullTable = new List<string>(result);
            var remaining = new List<string>(lines);
            foreach (var r in result)
            {
                int i = remaining.IndexOf(r);
                if (i >= 0) remaining.RemoveAt(i);
            }
            fullTable.AddRange(remaining);

            Snapshots.Add(new SortSnapshot
            {
                FullTable = fullTable,
                ActiveRowIndex1 = result.Count - 1,
                Explanation = $"Многопутевое слияние: добавляем {Truncate(chosen)}",
                SimpleExplanation = $"Строка «{Truncate(chosen)}» переехала на позицию {result.Count - 1}."
            });
        }
    }

    private static List<string> ReadAll(string path)
    {
        var result = new List<string>();
        using var r = new StreamReader(path);
        string? line;
        while ((line = r.ReadLine()) != null) result.Add(line);
        return result;
    }

    private static string Truncate(string? s) => s == null ? "—" : s.Length > 40 ? s[..40] + "…" : s;
}