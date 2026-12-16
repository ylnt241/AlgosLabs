using System.Collections.Generic;

namespace AlgosLabs.Models;

public class BucketEntry
{
    public char Key { get; set; }
    public List<string> Words { get; set; } = new();

    public override string ToString() => string.Join(", ", Words);
}