using System;
using System.Collections.Generic;
using System.Threading;
using Algorithms.Interfaces;
using Algorithms.Lab4.Models;

namespace Algorithms.Lab4.Task1_InternalSort;

public class HeapSortVisual : IVisualSortAlgorithm<int[]>, IIndividualAlgorithm, ICancelableAlgorithm
{
    public string Name => "Бинарная пирамидальная сортировка (HeapSort)";
    public string Id => "HeapSortVisual";
    public string Description => "Усовершенствованный алгоритм. Строит из массива «пирамиду» (max-heap), затем извлекает максимумы.";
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
        int n = arr.Length;

        Snapshots.Add(new SortSnapshot
        {
            ArrayData = (int[])arr.Clone(),
            Explanation = "Исходный массив. Строим пирамиду (max-heap).",
            SimpleExplanation = "Сейчас мы построим из наших чисел специальную структуру — пирамиду. В пирамиде каждое число больше или равно своим «детям». Самое большое число окажется наверху (в начале массива)."
        });

        for (int i = n / 2 - 1; i >= 0; i--)
            Heapify(arr, n, i);

        Snapshots.Add(new SortSnapshot
        {
            ArrayData = (int[])arr.Clone(),
            Explanation = "Пирамида построена. Извлекаем максимумы.",
            SimpleExplanation = $"Пирамида готова! Самое большое число {arr[0]} стоит в начале. Теперь мы будем брать его и ставить в конец, а потом восстанавливать пирамиду для оставшихся чисел."
        });

        for (int i = n - 1; i > 0; i--)
        {
            (arr[0], arr[i]) = (arr[i], arr[0]);
            Snapshots.Add(new SortSnapshot
            {
                ArrayData = (int[])arr.Clone(),
                Explanation = $"Меняем корень ({arr[i]}) с последним элементом (позиция {i}).",
                SimpleExplanation = $"Берём самое большое число {arr[0]} из вершины пирамиды и меняем его местами с последним числом {arr[i]}. Теперь {arr[i]} стоит на своём окончательном месте."
            });

            Heapify(arr, i, 0);
        }

        Snapshots.Add(new SortSnapshot
        {
            ArrayData = (int[])arr.Clone(),
            IsCompleted = true,
            Explanation = "Массив полностью отсортирован.",
            SimpleExplanation = "Всё отсортировано! Мы построили пирамиду и по одному извлекали из неё самые большие числа, ставя их в конец."
        });
    }

    private void Heapify(int[] arr, int heapSize, int rootIndex)
    {
        int largest = rootIndex;
        int left = 2 * rootIndex + 1;
        int right = 2 * rootIndex + 2;

        if (left < heapSize && arr[left] > arr[largest])
            largest = left;

        if (right < heapSize && arr[right] > arr[largest])
            largest = right;

        if (largest != rootIndex)
        {
            Snapshots.Add(new SortSnapshot
            {
                ArrayData = (int[])arr.Clone(),
                Explanation = $"Восстанавливаем пирамиду: элемент {arr[rootIndex]} меньше потомка {arr[largest]} — меняем их местами.",
                SimpleExplanation = $"Число {arr[rootIndex]} меньше, чем его «ребёнок» {arr[largest]}. Меняем их местами, чтобы сохранить правило пирамиды."
            });

            (arr[rootIndex], arr[largest]) = (arr[largest], arr[rootIndex]);
            Heapify(arr, heapSize, largest);
        }
    }
}