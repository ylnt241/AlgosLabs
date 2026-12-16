namespace Algorithms.Lab4.Task2_ExternalSort;

public class ExternalSortConfig
{
    public string InputFilePath { get; set; } = string.Empty;
    public string OutputFilePath { get; set; } = string.Empty;
    public int SortColumnIndex { get; set; } = 0;
    public char Delimiter { get; set; } = ',';
}