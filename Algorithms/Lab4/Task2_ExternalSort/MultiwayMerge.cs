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
        var lines = File.ReadAllLines(config.InputFilePath)
                        .Where(l => !string.IsNullOrWhiteSpace(l))
                        .ToList();
        int total = lines.Count;

        var displayTable = new List<string>(lines);

        Snapshots.Add(new SortSnapshot
        {
            FullTable = new List<string>(displayTable),
            ActiveRowIndex1 = -1,
            Explanation = "Исходная таблица.",
            SimpleExplanation = $"Здесь мы сливаем сразу {Ways} кусочка за раз: каждый раз выбираем самую маленькую из верхних строк {Ways} кусочков. Вот таблица до начала работы."
        });

        var temps = Enumerable.Range(0, Ways).Select(_ => Path.GetTempFileName()).ToArray();

        try
        {
            int seriesLength = 1;
            while (seriesLength < total)
            {
                var stageResult = new List<string>();
                DistributeMulti(config.InputFilePath, temps, seriesLength);
                MergeMulti(temps, stageResult, config, displayTable);
                lines = new List<string>(stageResult);
                File.WriteAllLines(config.InputFilePath, lines);
                seriesLength *= Ways;
            }

            File.WriteAllLines(config.OutputFilePath, lines);

            Snapshots.Add(new SortSnapshot
            {
                FullTable = new List<string>(displayTable),
                IsCompleted = true,
                Explanation = "Многопутевое слияние завершено.",
                SimpleExplanation = "Все места заполнены по порядку — файл отсортирован!"
            });
        }
        finally
        {
            foreach (var t in temps) if (File.Exists(t)) File.Delete(t);
        }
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

    private void MergeMulti(string[] temps, List<string> stageResult, ExternalSortConfig config,
                           List<string> displayTable)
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

            stageResult.Add(chosen);
            int k = stageResult.Count - 1;

            int cur = displayTable.IndexOf(chosen);
            if (cur >= 0 && cur != k)
            {
                (displayTable[cur], displayTable[k]) = (displayTable[k], displayTable[cur]);
            }

            Snapshots.Add(new SortSnapshot
            {
                FullTable = new List<string>(displayTable),
                ActiveRowIndex1 = k,
                Explanation = $"Многопутевое слияние: минимум из {Ways} указателей на позицию {k}: {Truncate(chosen)}",
                SimpleExplanation = $"Сравниваем верхние строки {Ways} кусочков и берём самую маленькую — «{Truncate(chosen)}». Ставим её на место {k + 1}."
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