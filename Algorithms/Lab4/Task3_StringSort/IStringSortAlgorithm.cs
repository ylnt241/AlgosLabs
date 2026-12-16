using System.Collections.Generic;
using Algorithms.Lab4.Models;

namespace Algorithms.Lab4.Task3_StringSort;

public interface IStringSortAlgorithm
{
    string Name { get; }
    List<SortSnapshot> Snapshots { get; }
    List<string> Execute(List<string> words);
}