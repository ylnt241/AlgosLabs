using System.Collections.Generic;
using System.IO;
using Algorithms.Lab4.Models;

namespace Algorithms.Lab4.Task2_ExternalSort;

public class ExternalNaturalMerge : IExternalSortAlgorithm
{
    public List<SortSnapshot> Snapshots { get; } = new();

    public void Execute(ExternalSortConfig config)
    {
        Snapshots.Clear();
        var lines = File.ReadAllLines(config.InputFilePath).ToList();

        Snapshots.Add(new SortSnapshot
        {
            FullTable = new List<string>(lines),
            ActiveRowIndex1 = -1,
            Explanation = "Исходная таблица.",
            SimpleExplanation = "Вот все строки файла в исходном порядке. Ищем уже упорядоченные куски."
        });

        var tempB = Path.GetTempFileName();
        var tempC = Path.GetTempFileName();
        var result = new List<string>();

        try
        {
            int seriesCount;
            do
            {
                seriesCount = DistributeNatural(config.InputFilePath, tempB, tempC, config);
                if (seriesCount > 1)
                    MergeNatural(tempB, tempC, result, config, lines);
            } while (seriesCount > 1);

            Snapshots.Add(new SortSnapshot
            {
                FullTable = new List<string>(result),
                IsCompleted = true,
                Explanation = "Естественное слияние завершено.",
                SimpleExplanation = "Готово! Все строки отсортированы."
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

    private void MergeNatural(string fileB, string fileC, List<string> result, ExternalSortConfig config, List<string> lines)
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

            result.Add(chosen);

            var fullTable = new List<string>(result);
            var remaining = new List<string>(lines);
            foreach (var r in result)
            {
                int idx = remaining.IndexOf(r);
                if (idx >= 0) remaining.RemoveAt(idx);
            }
            fullTable.AddRange(remaining);

            Snapshots.Add(new SortSnapshot
            {
                FullTable = fullTable,
                ActiveRowIndex1 = result.Count - 1,
                Explanation = $"Естественное слияние: добавляем {Truncate(chosen)}",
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