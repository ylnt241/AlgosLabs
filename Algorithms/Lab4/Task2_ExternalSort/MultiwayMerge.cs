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
            Files = new List<FileTableSnapshot>
            {
                new() { FileName = "Файл A", Subtitle = "входной файл", Rows = new List<string>(displayTable) }
            },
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
                var tempLists = temps.Select(ReadAll).ToArray();
                Snapshots.Add(new SortSnapshot
                {
                    Files = tempLists.Select((list, i) => new FileTableSnapshot
                    {
                        FileName = $"Файл {i + 1}",
                        Subtitle = $"временный файл (после распределения)",
                        Rows = new List<string>(list)
                    }).ToList(),
                    Explanation = $"Многопутевое слияние: распределили серии длины {seriesLength} по {Ways} временным файлам.",
                    SimpleExplanation = $"Делим файл на серии по {seriesLength} строк и по очереди раскладываем их в {Ways} временных файла."
                });
                MergeMulti(tempLists, stageResult, config, displayTable, seriesLength);
                lines = new List<string>(stageResult);
                File.WriteAllLines(config.InputFilePath, lines);
                Snapshots.Add(new SortSnapshot
                {
                    Files = new List<FileTableSnapshot>
                    {
                        new() { FileName = "Файл A", Subtitle = $"итог прохода (длина серий {seriesLength})", Rows = new List<string>(lines) }
                    },
                    Explanation = $"Многопутевое слияние: проход завершён, серии длины {seriesLength} слиты.",
                    SimpleExplanation = $"Серии длины {seriesLength} слиты в один упорядоченный файл — теперь длина серий {seriesLength * Ways}."
                });
                seriesLength *= Ways;
            }

            File.WriteAllLines(config.OutputFilePath, lines);

            Snapshots.Add(new SortSnapshot
            {
                FullTable = new List<string>(displayTable),
                Files = new List<FileTableSnapshot>
                {
                    new() { FileName = "Файл A", Subtitle = "итоговый отсортированный файл", Rows = new List<string>(displayTable) }
                },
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

    private void MergeMulti(List<string>[] lists, List<string> stageResult, ExternalSortConfig config,
                           List<string> displayTable, int seriesLength)
    {
        var idx = new int[Ways];

        while (true)
        {
            // Границы текущей группы серий (по одной серии из каждого файла).
            var end = new int[Ways];
            bool hasAny = false;
            for (int i = 0; i < Ways; i++)
            {
                if (idx[i] >= lists[i].Count) { end[i] = idx[i]; continue; }
                end[i] = System.Math.Min(idx[i] + seriesLength, lists[i].Count);
                hasAny = true;
            }

            if (!hasAny) break;

            // Сливаем серии текущей группы между собой.
            while (true)
            {
                int minIdx = -1;
                string? minVal = null;

                for (int i = 0; i < Ways; i++)
                {
                    if (idx[i] >= end[i]) continue;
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

                var files = lists.Select((list, i) => new FileTableSnapshot
                {
                    FileName = $"Файл {i + 1}",
                    Subtitle = "временный файл",
                    Rows = new List<string>(list),
                    ActiveRowIndex = i == minIdx ? idx[i] - 1 : -1
                }).ToList();
                files.Add(new FileTableSnapshot
                {
                    FileName = "Результат",
                    Subtitle = "выходной проход (записываем строку)",
                    Rows = new List<string>(stageResult),
                    ActiveRowIndex = k
                });

                Snapshots.Add(new SortSnapshot
                {
                    FullTable = new List<string>(displayTable),
                    Files = files,
                    ActiveRowIndex1 = k,
                    Explanation = $"Многопутевое слияние: минимум из {Ways} указателей на позицию {k}: {Truncate(chosen)}",
                    SimpleExplanation = $"Сравниваем верхние строки {Ways} кусочков и берём самую маленькую — «{Truncate(chosen)}». Ставим её на место {k + 1}."
                });
            }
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