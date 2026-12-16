using System.Collections.Generic;
using System.IO;
using System.Linq;
using Algorithms.Lab4.Models;

namespace Algorithms.Lab4.Task2_ExternalSort;

public class ExternalStraightMerge : IExternalSortAlgorithm
{
    public List<SortSnapshot> Snapshots { get; } = new();

    public void Execute(ExternalSortConfig config)
    {
        Snapshots.Clear();
        var lines = File.ReadAllLines(config.InputFilePath).ToList();

        // Начальный снимок: все строки в исходном порядке
        Snapshots.Add(new SortSnapshot
        {
            FullTable = new List<string>(lines),
            ActiveRowIndex1 = -1,
            Explanation = "Исходная таблица.",
            SimpleExplanation = "Вот все строки файла в исходном порядке. Сейчас мы начнём их сортировать."
        });

        var tempB = Path.GetTempFileName();
        var tempC = Path.GetTempFileName();
        var result = new List<string>();

        try
        {
            int seriesLength = 1;
            while (seriesLength < lines.Count)
            {
                Distribute(lines, tempB, tempC, seriesLength, config.Delimiter);
                Merge(tempB, tempC, result, seriesLength, config, lines);
                seriesLength *= 2;
            }

            Snapshots.Add(new SortSnapshot
            {
                FullTable = new List<string>(result),
                IsCompleted = true,
                Explanation = "Сортировка завершена!",
                SimpleExplanation = "Все строки стоят в правильном порядке!"
            });
        }
        finally
        {
            if (File.Exists(tempB)) File.Delete(tempB);
            if (File.Exists(tempC)) File.Delete(tempC);
        }
    }

    private void Distribute(List<string> lines, string fileB, string fileC, int seriesLength, char delim)
    {
        using var wB = new StreamWriter(fileB);
        using var wC = new StreamWriter(fileC);

        bool toB = true;
        int count = 0;

        foreach (var line in lines)
        {
            if (toB) wB.WriteLine(line); else wC.WriteLine(line);
            if (++count == seriesLength) { count = 0; toB = !toB; }
        }
    }

    private void Merge(string fileB, string fileC, List<string> result, int seriesLength, ExternalSortConfig config, List<string> lines)
    {
        var linesB = ReadAll(fileB);
        var linesC = ReadAll(fileC);

        int idxB = 0, idxC = 0;
        int countB = 0, countC = 0;

        while (idxB < linesB.Count || idxC < linesC.Count)
        {
            bool canTakeB = idxB < linesB.Count && countB < seriesLength;
            bool canTakeC = idxC < linesC.Count && countC < seriesLength;

            if (!canTakeB && !canTakeC)
            {
                countB = 0;
                countC = 0;
                continue;
            }

            bool takeB;
            if (canTakeB && canTakeC)
            {
                var valB = PhoneBookStringComparer.GetColumn(linesB[idxB], config.SortColumnIndex, config.Delimiter);
                var valC = PhoneBookStringComparer.GetColumn(linesC[idxC], config.SortColumnIndex, config.Delimiter);
                takeB = PhoneBookStringComparer.Compare(valB, valC) <= 0;
            }
            else
            {
                takeB = canTakeB;
            }

            string chosen;
            if (takeB)
            {
                chosen = linesB[idxB];
                idxB++;
                countB++;
                countC = 0;
            }
            else
            {
                chosen = linesC[idxC];
                idxC++;
                countC++;
                countB = 0;
            }

            result.Add(chosen);

            // Создаём таблицу: result + оставшиеся строки из lines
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
                Explanation = $"Добавляем строку в результат: {Truncate(chosen)}",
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