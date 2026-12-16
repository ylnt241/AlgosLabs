using System.Collections.Generic;
using System.Threading;
using Algorithms.Interfaces;
using Algorithms.Lab4.Models;

namespace Algorithms.Lab4.Task1_InternalSort;

public interface IVisualSortAlgorithm<T> : IAlgorithm<T>
{
    List<SortSnapshot> Snapshots { get; }
}

public interface ICancelableAlgorithm
{
    CancellationToken CancellationToken { get; set; }
}