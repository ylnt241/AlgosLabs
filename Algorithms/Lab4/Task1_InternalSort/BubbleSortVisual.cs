using System;
using System.Collections.Generic;
using System.Threading;
using Algorithms.Interfaces;
using Algorithms.Lab4.Models;

namespace Algorithms.Lab4.Task1_InternalSort;

public class BubbleSortVisual : IVisualSortAlgorithm<int[]>, IIndividualAlgorithm, ICancelableAlgorithm
{
    public string Name => "Сортировка пузырьком (BubbleSort)";
    public string Id => "BubbleSortVisual";
    public string Description => "Квадратичный алгоритм. На каждом проходе наибольший элемент «всплывает» в конец.";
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
            Explanation = "Исходный массив. Начинаем сортировку пузырьком.",
            SimpleExplanation = "Представь, что большие числа — это пузырьки воздуха в воде. Они будут всплывать наверх (в конец массива). Мы будем сравнивать соседние числа и менять их местами, если они стоят неправильно."
        });

        int n = arr.Length;
        for (int i = 0; i < n - 1; i++)
        {
            bool swapped = false;
            for (int j = 0; j < n - i - 1; j++)
            {
                Snapshots.Add(new SortSnapshot
                {
                    ArrayData = (int[])arr.Clone(),
                    Explanation = $"Сравниваем элементы {arr[j]} и {arr[j + 1]}.",
                    SimpleExplanation = $"Сравниваем {arr[j]} и {arr[j + 1]}."
                });

                if (arr[j] > arr[j + 1])
                {
                    (arr[j], arr[j + 1]) = (arr[j + 1], arr[j]);
                    swapped = true;
                    Snapshots.Add(new SortSnapshot
                    {
                        ArrayData = (int[])arr.Clone(),
                        Explanation = $"{arr[j + 1]} > {arr[j]} — меняем местами.",
                        SimpleExplanation = $"{arr[j + 1]} больше, чем {arr[j]}, поэтому меняем их местами. Большое число продвигается вправо."
                    });
                }
            }

            if (!swapped)
            {
                Snapshots.Add(new SortSnapshot
                {
                    ArrayData = (int[])arr.Clone(),
                    Explanation = "На проходе не было обменов — массив отсортирован, досрочный выход.",
                    SimpleExplanation = "Мы прошли весь массив и ни разу не поменяли числа местами. Значит, всё уже отсортировано! Можно заканчивать раньше."
                });
                break;
            }
        }

        Snapshots.Add(new SortSnapshot
        {
            ArrayData = (int[])arr.Clone(),
            IsCompleted = true,
            Explanation = "Массив полностью отсортирован.",
            SimpleExplanation = "Готово! Все числа стоят по порядку. Большие числа «всплыли» в конец, маленькие остались в начале."
        });
    }
}