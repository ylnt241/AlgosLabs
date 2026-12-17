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
        var lines = File.ReadAllLines(config.InputFilePath)
                        .Where(l => !string.IsNullOrWhiteSpace(l))
                        .ToList();
        int total = lines.Count;

        // displayTable — это та самая статичная таблица, которую видит пользователь.
        // Её длина всегда = total. Строки в ней только меняют позиции (swap),
        // никогда не добавляются и не удаляются.
        var displayTable = new List<string>(lines);

        var fileInput = new FileTableSnapshot { FileName = "Файл A", Subtitle = "входной файл", Rows = new List<string>(displayTable) };
        var fileB = new FileTableSnapshot { FileName = "Файл B", Subtitle = "временный файл 1" };
        var fileC = new FileTableSnapshot { FileName = "Файл C", Subtitle = "временный файл 2" };

        Snapshots.Add(new SortSnapshot
        {
            Files = new List<FileTableSnapshot>
            {
                new() { FileName = "Файл A", Subtitle = "входной файл", Rows = new List<string>(displayTable) }
            },
            Explanation = "Исходная таблица.",
            SimpleExplanation = "Файл большой, целиком в память не влезает. Поэтому делим его на маленькие кусочки и сливаем их по порядку. Вот таблица до начала работы — все строки стоят как в файле."
        });

        var tempB = Path.GetTempFileName();
        var tempC = Path.GetTempFileName();

        try
        {
            int seriesLength = 1;
            while (seriesLength < total)
            {
                // stageResult — результат ТЕКУЩЕГО этапа. Сбрасывается каждый этап,
                // поэтому позиция k = stageResult.Count-1 всегда валидна для displayTable.
                var stageResult = new List<string>();
                Distribute(lines, tempB, tempC, seriesLength, config.Delimiter);
                var rowsB = ReadAll(tempB);
                var rowsC = ReadAll(tempC);
                Snapshots.Add(new SortSnapshot
                {
                    Files = new List<FileTableSnapshot>
                    {
                        new() { FileName = "Файл B", Subtitle = "временный файл 1 (после распределения)", Rows = new List<string>(rowsB) },
                        new() { FileName = "Файл C", Subtitle = "временный файл 2 (после распределения)", Rows = new List<string>(rowsC) }
                    },
                    Explanation = $"Прямое слияние: распределяем серии длины {seriesLength} по временным файлам B и C.",
                    SimpleExplanation = $"Делим файл на серии по {seriesLength} строк и по очереди раскладываем их во временные файлы B и C."
                });
                Merge(tempB, tempC, stageResult, seriesLength, config, displayTable, rowsB, rowsC);
                lines = new List<string>(stageResult);
                Snapshots.Add(new SortSnapshot
                {
                    Files = new List<FileTableSnapshot>
                    {
                        new() { FileName = "Файл A", Subtitle = $"итог прохода (длина серий {seriesLength})", Rows = new List<string>(stageResult) }
                    },
                    Explanation = $"Прямое слияние: проход завершён, серии длины {seriesLength} слиты.",
                    SimpleExplanation = $"Все серии длины {seriesLength} слиты в один упорядоченный файл — теперь длина серий {seriesLength * 2}."
                });
                seriesLength *= 2;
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
                Explanation = "Внешняя сортировка прямым слиянием завершена!",
                SimpleExplanation = "Все места в таблице заполнены по порядку — файл отсортирован!"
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

    private void Merge(string fileB, string fileC, List<string> stageResult, int seriesLength,
                       ExternalSortConfig config, List<string> displayTable,
                       List<string> linesB, List<string> linesC)
    {
        int idxB = 0, idxC = 0;

        void Append(string chosen, bool fromB)
        {
            stageResult.Add(chosen);
            int k = stageResult.Count - 1;

            // Перезаписываем позицию k выбранной строкой: меняем местами
            // выбранную строку (где бы она сейчас ни лежала) с тем, что на позиции k.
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
                    new() { FileName = "Файл B", Subtitle = "временный файл 1", Rows = new List<string>(linesB), ActiveRowIndex = fromB ? idxB - 1 : -1 },
                    new() { FileName = "Файл C", Subtitle = "временный файл 2", Rows = new List<string>(linesC), ActiveRowIndex = !fromB ? idxC - 1 : -1 },
                    new() { FileName = "Результат", Subtitle = "выходной проход (записываем строку)", Rows = new List<string>(stageResult), ActiveRowIndex = k }
                },
                ActiveRowIndex1 = k,
                Explanation = $"Прямое слияние: записываем на позицию {k}: {Truncate(chosen)}",
                SimpleExplanation = $"Смотрим на верхние строки двух кусочков и берём меньшую — это «{Truncate(chosen)}». Ставим её на место {k + 1} в таблице."
            });
        }

        // Сливаем попарно серии из B и C: одна серия B длины seriesLength
        // сливается с соответствующей серией C той же длины.
        while (idxB < linesB.Count || idxC < linesC.Count)
        {
            int endB = Math.Min(idxB + seriesLength, linesB.Count);
            int endC = Math.Min(idxC + seriesLength, linesC.Count);

            while (idxB < endB && idxC < endC)
            {
                var valB = PhoneBookStringComparer.GetColumn(linesB[idxB], config.SortColumnIndex, config.Delimiter);
                var valC = PhoneBookStringComparer.GetColumn(linesC[idxC], config.SortColumnIndex, config.Delimiter);
                if (PhoneBookStringComparer.Compare(valB, valC) <= 0)
                {
                    var chosen = linesB[idxB++];
                    Append(chosen, fromB: true);
                }
                else
                {
                    var chosen = linesC[idxC++];
                    Append(chosen, fromB: false);
                }
            }

            while (idxB < endB)
            {
                var chosen = linesB[idxB++];
                Append(chosen, fromB: true);
            }

            while (idxC < endC)
            {
                var chosen = linesC[idxC++];
                Append(chosen, fromB: false);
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