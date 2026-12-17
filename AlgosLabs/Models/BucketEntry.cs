using System.Collections.Generic;

namespace AlgosLabs.Models;

public class BucketEntry
{
    public char Key { get; set; }
    public List<string> Words { get; set; } = new();
    public bool IsHighlighted { get; set; }

    public string WordsText => string.Join(", ", Words);

    public override string ToString() => WordsText;
}