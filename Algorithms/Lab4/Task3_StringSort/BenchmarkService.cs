using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace Algorithms.Lab4.Task3_StringSort;

public static class BenchmarkService
{
    private static readonly string[] Dictionary = {
        "apple","banana","cat","dog","elephant","frog","grape","horse","ice","jungle",
        "kite","lion","moon","nest","orange","pear","queen","rabbit","sun","tree",
        "umbrella","violin","water","xylophone","yacht","zebra","ball","cloud","door","earth"
    };

    public static List<string> GenerateText(int wordCount)
    {
        var rng = new Random(42);
        var list = new List<string>(wordCount);
        for (int i = 0; i < wordCount; i++)
            list.Add(Dictionary[rng.Next(Dictionary.Length)]);
        return list;
    }

    public static double Measure(IStringSortAlgorithm algo, List<string> words)
    {
        var copy = new List<string>(words);
        var sw = Stopwatch.StartNew();
        // В бенчмарке снимки не нужны: для 5000 слов пузырёк иначе создаёт
        // миллионы копий массива и съедает всю память.
        algo.Execute(copy, recordSnapshots: false);
        sw.Stop();
        return sw.Elapsed.TotalMilliseconds;
    }
}