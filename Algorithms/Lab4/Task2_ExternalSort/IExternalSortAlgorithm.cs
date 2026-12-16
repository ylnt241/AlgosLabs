using System.Collections.Generic;
using Algorithms.Lab4.Models;

namespace Algorithms.Lab4.Task2_ExternalSort;

public interface IExternalSortAlgorithm
{
    List<SortSnapshot> Snapshots { get; }
    void Execute(ExternalSortConfig config);
}