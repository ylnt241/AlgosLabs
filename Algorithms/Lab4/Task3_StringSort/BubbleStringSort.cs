using System.Collections.Generic;
using Algorithms.Lab4.Models;
using Algorithms.Lab4.Task2_ExternalSort;

namespace Algorithms.Lab4.Task3_StringSort;

public class BubbleStringSort : IStringSortAlgorithm
{
    public string Name => "Пузырёк для строк";
    public List<SortSnapshot> Snapshots { get; } = new();

    public List<string> Execute(List<string> words, bool recordSnapshots = true)
    {
        Snapshots.Clear();
        var arr = new List<string>(words);

        if (recordSnapshots)
        {
            Snapshots.Add(new SortSnapshot
            {
                CurrentRows = arr.ToArray(),
                Explanation = $"Исходный список из {arr.Count} слов. Применяем пузырёк, сравнивая строки посимвольно (как в телефонном справочнике)."
            });
        }

        for (int i = 0; i < arr.Count - 1; i++)
        {
            bool swapped = false;
            for (int j = 0; j < arr.Count - i - 1; j++)
            {
                if (recordSnapshots)
                {
                    Snapshots.Add(new SortSnapshot
                    {
                        CurrentRows = arr.ToArray(),
                        ActiveRowIndex1 = j,
                        ActiveRowIndex2 = j + 1,
                        Explanation = $"Сравниваем «{arr[j]}» и «{arr[j + 1]}»."
                    });
                }

                if (PhoneBookStringComparer.Compare(arr[j], arr[j + 1]) > 0)
                {
                    var left = arr[j];
                    var right = arr[j + 1];
                    (arr[j], arr[j + 1]) = (arr[j + 1], arr[j]);
                    swapped = true;

                    if (recordSnapshots)
                    {
                        Snapshots.Add(new SortSnapshot
                        {
                            CurrentRows = arr.ToArray(),
                            ActiveRowIndex1 = j,
                            ActiveRowIndex2 = j + 1,
                            Explanation = $"«{left}» > «{right}» — меняем местами."
                        });
                    }
                }
            }

            // Классическое улучшение пузырька: если за проход не было обменов,
            // список уже отсортирован.
            if (!swapped) break;
        }

        if (recordSnapshots)
        {
            Snapshots.Add(new SortSnapshot
            {
                CurrentRows = arr.ToArray(),
                IsCompleted = true,
                Explanation = "Список отсортирован пузырьком."
            });
        }
        return arr;
    }
}
