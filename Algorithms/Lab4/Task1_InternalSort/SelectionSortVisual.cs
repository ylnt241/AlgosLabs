using System;
using System.Collections.Generic;
using System.Threading;
using Algorithms.Interfaces;
using Algorithms.Lab4.Models;

namespace Algorithms.Lab4.Task1_InternalSort;

public class SelectionSortVisual : IVisualSortAlgorithm<int[]>, IIndividualAlgorithm, ICancelableAlgorithm
{
    public string Name => "Сортировка выбором (SelectSort)";
    public string Id => "SelectionSortVisual";
    public string Description => "Квадратичный алгоритм. На каждом шаге ищем минимум в оставшейся части.";
    public int MaxN => 500;
    public CancellationToken CancellationToken { get; set; }
    public List<SortSnapshot> Snapshots { get; } = new();

    public int[] Generate(int n)
    {
        var rng = new Random();
        var arr = new int[n];
        for (int i = 0; i < n; i++) arr[i] = rng.Next(1, 100);
        return arr;
    }

    public void Execute(int[] data, int step)
    {
        Snapshots.Clear();
        var arr = (int[])data.Clone();
        Snapshots.Add(new SortSnapshot
        {
            ArrayData = (int[])arr.Clone(),
            Explanation = "Исходный массив. Начинаем сортировку выбором.",
            SimpleExplanation = "Смотри, у нас есть куча чисел в беспорядке. Мы будем идти слева направо и на каждом шаге искать самое маленькое число в оставшейся части, а потом ставить его на своё место. Начнём!"
        });

        for (int i = 0; i < arr.Length - 1; i++)
        {
            int minIdx = i;
            for (int j = i + 1; j < arr.Length; j++)
            {
                Snapshots.Add(new SortSnapshot
                {
                    ArrayData = (int[])arr.Clone(),
                    Explanation = $"Ищем минимум справа от позиции {i}. Сравниваем текущий минимум {arr[minIdx]} с {arr[j]}.",
                    SimpleExplanation = $"Сравниваем наш текущий минимум {arr[minIdx]} с числом {arr[j]} на позиции {j}."
                });
                if (arr[j] < arr[minIdx]) minIdx = j;
            }

            if (minIdx != i)
            {
                (arr[i], arr[minIdx]) = (arr[minIdx], arr[i]);
                Snapshots.Add(new SortSnapshot
                {
                    ArrayData = (int[])arr.Clone(),
                    Explanation = $"Нашли минимум {arr[i]} на позиции {minIdx}. Меняем его местами с позицией {i}.",
                    SimpleExplanation = $"Нашли самое маленькое число {arr[i]}! Меняем его местами с числом на позиции {i}. Теперь оно стоит на своём месте."
                });
            }
        }

        Snapshots.Add(new SortSnapshot
        {
            ArrayData = (int[])arr.Clone(),
            IsCompleted = true,
            Explanation = "Массив полностью отсортирован.",
            SimpleExplanation = "Всё готово! Все числа стоят по порядку от самого маленького к самому большому."
        });
    }
}