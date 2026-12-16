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
            FullTable = new List<string>(displayTable),
            ActiveRowIndex1 = -1,
            Explanation = "Исходная таблица.",
            SimpleExplanation = "Здесь мы ищем в файле уже готовые упорядоченные куски (серии) и раскладываем их по временным файлам. Вот таблица до начала работы."
        });

        var tempB = Path.GetTempFileName();
        var tempC = Path.GetTempFileName();

        try
        {
            int seriesCount;
            do
            {
                var stageResult = new List<string>();
                seriesCount = DistributeNatural(config.InputFilePath, tempB, tempC, config);
                if (seriesCount > 1)
                    MergeNatural(tempB, tempC, stageResult, config, displayTable);
                lines = new List<string>(stageResult);
                File.WriteAllLines(config.InputFilePath, lines);
            } while (seriesCount > 1);

            File.WriteAllLines(config.OutputFilePath, lines);

            Snapshots.Add(new SortSnapshot
            {
                FullTable = new List<string>(displayTable),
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

    private void MergeNatural(string fileB, string fileC, List<string> stageResult,
                              ExternalSortConfig config, List<string> displayTable)
    {
        var linesB = ReadAll(fileB);
        var linesC = ReadAll(fileC);

        int idxB = 0, idxC = 0;
        string? prevB = null, prevC = null;

        while (idxB < linesB.Count || idxC < linesC.Count)
        {
            bool bEndOfSeries = idxB < linesB.Count && prevB != null &&
                PhoneBookStringComparer.Compare(
                    PhoneBookStringComparer.GetColumn(prevB, config.SortColumnIndex, config.Delimiter),
                    PhoneBookStringComparer.GetColumn(linesB[idxB], config.SortColumnIndex, config.Delimiter)) > 0;
            bool cEndOfSeries = idxC < linesC.Count && prevC != null &&
                PhoneBookStringComparer.Compare(
                    PhoneBookStringComparer.GetColumn(prevC, config.SortColumnIndex, config.Delimiter),
                    PhoneBookStringComparer.GetColumn(linesC[idxC], config.SortColumnIndex, config.Delimiter)) > 0;

            bool canTakeB = idxB < linesB.Count && !bEndOfSeries;
            bool canTakeC = idxC < linesC.Count && !cEndOfSeries;

            if (!canTakeB && !canTakeC)
            {
                prevB = null;
                prevC = null;
                continue;
            }

            bool takeB;
            if (canTakeB && canTakeC)
            {
                var vB = PhoneBookStringComparer.GetColumn(linesB[idxB], config.SortColumnIndex, config.Delimiter);
                var vC = PhoneBookStringComparer.GetColumn(linesC[idxC], config.SortColumnIndex, config.Delimiter);
                takeB = PhoneBookStringComparer.Compare(vB, vC) <= 0;
            }
            else
            {
                takeB = canTakeB;
            }

            string chosen;
            if (takeB)
            {
                chosen = linesB[idxB];
                prevB = chosen;
                prevC = null;
                idxB++;
            }
            else
            {
                chosen = linesC[idxC];
                prevC = chosen;
                prevB = null;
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
                ActiveRowIndex1 = k,
                Explanation = $"Естественное слияние: записываем на позицию {k}: {Truncate(chosen)}",
                SimpleExplanation = $"Берём меньшую из верхних строк двух серий — это «{Truncate(chosen)}». Ставим её на место {k + 1}."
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