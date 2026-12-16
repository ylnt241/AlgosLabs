using System;
using System.Collections.Generic;
using System.Threading;
using Algorithms.Interfaces;
using Algorithms.Lab4.Models;

namespace Algorithms.Lab4.Task1_InternalSort;

public class QuickSortVisual : IVisualSortAlgorithm<int[]>, IIndividualAlgorithm, ICancelableAlgorithm
{
    public string Name => "Быстрая сортировка Хоара (QuickSort)";
    public string Id => "QuickSortVisual";
    public string Description => "Усовершенствованный алгоритм «разделяй и властвуй». O(n log n) в среднем.";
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
            Explanation = "Исходный массив. Выбираем опорный элемент и разделяем массив.",
            SimpleExplanation = "Быстрая сортировка работает так: выбираем одно число (опорное), а потом раскладываем все остальные числа в две кучки — те, что меньше опорного, и те, что больше. Потом повторяем это для каждой кучки."
        });
        QuickSort(arr, 0, arr.Length - 1);
        Snapshots.Add(new SortSnapshot
        {
            ArrayData = (int[])arr.Clone(),
            IsCompleted = true,
            Explanation = "Массив полностью отсортирован.",
            SimpleExplanation = "Готово! Все числа отсортированы. Мы делили массив на части и сортировали каждую часть отдельно."
        });
    }

    private void QuickSort(int[] arr, int low, int high)
    {
        if (low >= high) return;
        int pivotIndex = Partition(arr, low, high);
        QuickSort(arr, low, pivotIndex - 1);
        QuickSort(arr, pivotIndex + 1, high);
    }

    private int Partition(int[] arr, int low, int high)
    {
        int pivot = arr[high];
        Snapshots.Add(new SortSnapshot
        {
            ArrayData = (int[])arr.Clone(),
            Explanation = $"Опорный элемент — {pivot} (последний в диапазоне [{low}..{high}]). Раскладываем: меньшие — влево, большие — вправо.",
            SimpleExplanation = $"Выбираем опорное число {pivot} (последнее в диапазоне). Теперь раскладываем все числа: те, что меньше {pivot}, пойдут влево, те, что больше — вправо."
        });

        int i = low - 1;
        for (int j = low; j < high; j++)
        {
            Snapshots.Add(new SortSnapshot
            {
                ArrayData = (int[])arr.Clone(),
                Explanation = $"Сравниваем {arr[j]} с опорным {pivot}.",
                SimpleExplanation = $"Сравниваем {arr[j]} с опорным {pivot}."
            });

            if (arr[j] < pivot)
            {
                i++;
                (arr[i], arr[j]) = (arr[j], arr[i]);
                Snapshots.Add(new SortSnapshot
                {
                    ArrayData = (int[])arr.Clone(),
                    Explanation = $"{arr[i]} меньше опорного — переносим в левую часть (позиция {i}).",
                    SimpleExplanation = $"{arr[i]} меньше {pivot}, поэтому переносим его в левую часть (на позицию {i})."
                });
            }
        }

        (arr[i + 1], arr[high]) = (arr[high], arr[i + 1]);
        Snapshots.Add(new SortSnapshot
        {
            ArrayData = (int[])arr.Clone(),
            Explanation = $"Опорный {pivot} встал на место — индекс {i + 1}. Рекурсивно сортируем половины.",
            SimpleExplanation = $"Ставим опорное число {pivot} на своё место (позиция {i + 1}). Теперь все числа слева от него меньше, а справа — больше."
        });

        return i + 1;
    }
}