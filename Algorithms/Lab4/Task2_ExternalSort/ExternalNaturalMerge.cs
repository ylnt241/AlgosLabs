using System.Collections.Generic;
using System.IO;
using System.Linq;
using Algorithms.Lab4.Models;

namespace Algorithms.Lab4.Task2_ExternalSort;

public class ExternalNaturalMerge : IExternalSortAlgorithm
{
    public List<SortSnapshot> Snapshots { get; } = new();

    public void Execute(ExternalSortConfig config)
    {
        Snapshots.Clear();
        var lines = File.ReadAllLines(config.InputFilePath)
                        .Where(l => !string.IsNullOrWhiteSpace(l))
                        .ToList();

        var displayTable = new List<string>(lines);

        Snapshots.Add(new SortSnapshot
        {
            Files = new List<FileTableSnapshot>
            {
                new() { FileName = "Файл A", Subtitle = "входной файл", Rows = new List<string>(displayTable) }
            },
            Explanation = "Исходная таблица.",
            SimpleExplanation = "Здесь мы ищем в файле уже готовые упорядоченные куски (серии) и раскладываем их по временным файлам. Вот таблица до начала работы."
        });

        var tempB = Path.GetTempFileName();
        var tempC = Path.GetTempFileName();

        try
        {
            // Естественное слияние работает только с уже существующими сериями.
            // Если файл уже упорядочен — не запускаем проходы вовсе.
            while (!IsSorted(lines, config))
            {
                var stageResult = new List<string>();
                int seriesCount = DistributeNatural(config.InputFilePath, tempB, tempC, config);
                var rowsB = ReadAll(tempB);
                var rowsC = ReadAll(tempC);
                Snapshots.Add(new SortSnapshot
                {
                    Files = new List<FileTableSnapshot>
                    {
                        new() { FileName = "Файл B", Subtitle = "временный файл 1 (серии)", Rows = new List<string>(rowsB) },
                        new() { FileName = "Файл C", Subtitle = "временный файл 2 (серии)", Rows = new List<string>(rowsC) }
                    },
                    Explanation = $"Естественное слияние: распределили {seriesCount} готовых серий по файлам B и C.",
                    SimpleExplanation = "Ищем уже упорядоченные куски (серии) и раскладываем их по очереди во временные файлы B и C."
                });

                MergeNatural(tempB, tempC, stageResult, config, displayTable, rowsB, rowsC);
                lines = new List<string>(stageResult);
                File.WriteAllLines(config.InputFilePath, lines);
                Snapshots.Add(new SortSnapshot
                {
                    Files = new List<FileTableSnapshot>
                    {
                        new() { FileName = "Файл A", Subtitle = "итог прохода", Rows = new List<string>(lines) }
                    },
                    Explanation = $"Естественное слияние: проход завершён (было серий: {seriesCount}).",
                    SimpleExplanation = "Сливаем пары серий и записываем результат обратно в файл A."
                });
            }

            if (Snapshots.Count == 1)
            {
                Snapshots.Add(new SortSnapshot
                {
                    FullTable = new List<string>(displayTable),
                    Files = new List<FileTableSnapshot>
                    {
                        new() { FileName = "Файл A", Subtitle = "файл уже отсортирован (одна серия)", Rows = new List<string>(lines) }
                    },
                    Explanation = "Естественное слияние: файл уже отсортирован — найдена одна серия, сортировка не требуется.",
                    SimpleExplanation = "Файл уже упорядочен: все строки идут по порядку, поэтому распределять и сливать ничего не нужно."
                });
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
                Explanation = "Естественное слияние завершено.",
                SimpleExplanation = "Все места заполнены по порядку — файл отсортирован!"
            });
        }
        finally
        {
            if (File.Exists(tempB)) File.Delete(tempB);
            if (File.Exists(tempC)) File.Delete(tempC);
        }
    }

    private int DistributeNatural(string input, string fileB, string fileC, ExternalSortConfig config)
    {
        using var r = new StreamReader(input);
        using var wB = new StreamWriter(fileB);
        using var wC = new StreamWriter(fileC);

        bool toB = true;
        int seriesCount = 0;
        string? prev = null;
        string? curr;

        while ((curr = r.ReadLine()) != null)
        {
            if (prev != null)
            {
                var vPrev = PhoneBookStringComparer.GetColumn(prev, config.SortColumnIndex, config.Delimiter);
                var vCurr = PhoneBookStringComparer.GetColumn(curr, config.SortColumnIndex, config.Delimiter);
                if (PhoneBookStringComparer.Compare(vPrev, vCurr) > 0)
                {
                    toB = !toB;
                    seriesCount++;
                }
            }
            (toB ? wB : wC).WriteLine(curr);
            prev = curr;
        }
        if (prev != null) seriesCount++;
        return seriesCount;
    }

    private static bool IsSorted(List<string> lines, ExternalSortConfig config)
    {
        for (int i = 1; i < lines.Count; i++)
        {
            var prev = PhoneBookStringComparer.GetColumn(lines[i - 1], config.SortColumnIndex, config.Delimiter);
            var curr = PhoneBookStringComparer.GetColumn(lines[i], config.SortColumnIndex, config.Delimiter);
            if (PhoneBookStringComparer.Compare(prev, curr) > 0)
                return false;
        }
        return true;
    }

    private static List<List<string>> SplitRuns(List<string> lines, ExternalSortConfig config)
    {
        var runs = new List<List<string>>();
        if (lines.Count == 0) return runs;

        var current = new List<string> { lines[0] };
        for (int i = 1; i < lines.Count; i++)
        {
            var prev = PhoneBookStringComparer.GetColumn(lines[i - 1], config.SortColumnIndex, config.Delimiter);
            var curr = PhoneBookStringComparer.GetColumn(lines[i], config.SortColumnIndex, config.Delimiter);
            if (PhoneBookStringComparer.Compare(prev, curr) > 0)
            {
                runs.Add(current);
                current = new List<string>();
            }
            current.Add(lines[i]);
        }
        runs.Add(current);
        return runs;
    }

    private void MergeNatural(string fileB, string fileC, List<string> stageResult,
                              ExternalSortConfig config, List<string> displayTable,
                              List<string> linesB, List<string> linesC)
    {
        var runsB = SplitRuns(linesB, config);
        var runsC = SplitRuns(linesC, config);
        int idxB = 0, idxC = 0;
        int groupCount = Math.Max(runsB.Count, runsC.Count);

        for (int group = 0; group < groupCount; group++)
        {
            int endB = idxB + (group < runsB.Count ? runsB[group].Count : 0);
            int endC = idxC + (group < runsC.Count ? runsC[group].Count : 0);

            while (idxB < endB || idxC < endC)
            {
                bool takeB;
                if (idxB < endB && idxC < endC)
                {
                    var vB = PhoneBookStringComparer.GetColumn(linesB[idxB], config.SortColumnIndex, config.Delimiter);
                    var vC = PhoneBookStringComparer.GetColumn(linesC[idxC], config.SortColumnIndex, config.Delimiter);
                    takeB = PhoneBookStringComparer.Compare(vB, vC) <= 0;
                }
                else
                {
                    takeB = idxB < endB;
                }

                string chosen;
                if (takeB)
                {
                    chosen = linesB[idxB];
                    idxB++;
                }
                else
                {
                    chosen = linesC[idxC];
                    idxC++;
                }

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
                    Files = new List<FileTableSnapshot>
                    {
                        new() { FileName = "Файл B", Subtitle = "временный файл 1", Rows = new List<string>(linesB), ActiveRowIndex = takeB ? idxB - 1 : -1 },
                        new() { FileName = "Файл C", Subtitle = "временный файл 2", Rows = new List<string>(linesC), ActiveRowIndex = !takeB ? idxC - 1 : -1 },
                        new() { FileName = "Результат", Subtitle = "выходной проход (записываем строку)", Rows = new List<string>(stageResult), ActiveRowIndex = k }
                    },
                    ActiveRowIndex1 = k,
                    Explanation = $"Естественное слияние: записываем на позицию {k}: {Truncate(chosen)}",
                    SimpleExplanation = $"Берём меньшую из верхних строк двух серий — это «{Truncate(chosen)}». Ставим её на место {k + 1}."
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