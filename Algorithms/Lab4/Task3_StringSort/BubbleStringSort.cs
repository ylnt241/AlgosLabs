using System.Collections.Generic;
using Algorithms.Lab4.Models;
using Algorithms.Lab4.Task2_ExternalSort;

namespace Algorithms.Lab4.Task3_StringSort;

public class BubbleStringSort : IStringSortAlgorithm
{
    public string Name => "Пузырёк для строк";
    public List<SortSnapshot> Snapshots { get; } = new();

    public List<string> Execute(List<string> words)
    {
        Snapshots.Clear();
        var arr = new List<string>(words);
        Snapshots.Add(new SortSnapshot
        {
            Explanation = $"Исходный список из {arr.Count} слов. Применяем пузырёк, сравнивая строки посимвольно (как в телефонном справочнике)."
        });

        for (int i = 0; i < arr.Count - 1; i++)
            for (int j = 0; j < arr.Count - i - 1; j++)
            {
                Snapshots.Add(new SortSnapshot
                {
                    Explanation = $"Сравниваем «{arr[j]}» и «{arr[j + 1]}»."
                });
                if (PhoneBookStringComparer.Compare(arr[j], arr[j + 1]) > 0)
                {
                    (arr[j], arr[j + 1]) = (arr[j + 1], arr[j]);
                    Snapshots.Add(new SortSnapshot
                    {
                        Explanation = $"«{arr[j + 1]}» > «{arr[j]}» — меняем местами."
                    });
                }
            }

        Snapshots.Add(new SortSnapshot { IsCompleted = true, Explanation = "Список отсортирован пузырьком." });
        return arr;
    }
}