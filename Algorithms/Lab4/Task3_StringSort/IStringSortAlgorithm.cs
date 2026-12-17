using System.Collections.Generic;
using Algorithms.Lab4.Models;

namespace Algorithms.Lab4.Task3_StringSort;

public interface IStringSortAlgorithm
{
    string Name { get; }
    List<SortSnapshot> Snapshots { get; }

    /// <param name="words">Список слов для сортировки.</param>
    /// <param name="recordSnapshots">
    /// Нужно ли сохранять пошаговые снимки. В бенчмарке снимки отключаются,
    /// иначе на больших текстах память растёт квадратично и приложение зависает.
    /// </param>
    List<string> Execute(List<string> words, bool recordSnapshots = true);
}