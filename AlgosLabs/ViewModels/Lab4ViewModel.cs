using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Algorithms.Lab4.Models;
using Algorithms.Lab4.Task1_InternalSort;
using Algorithms.Lab4.Task2_ExternalSort;
using Algorithms.Lab4.Task3_StringSort;
using AlgosLabs.Models;

namespace AlgosLabs.ViewModels;

public partial class Lab4ViewModel : ObservableObject
{
    public int SelectedTask { get; }
    public bool IsTask1Or2 => SelectedTask == 1 || SelectedTask == 2;

    [ObservableProperty] private int _selectedInternalAlgo = 0;
    [ObservableProperty] private int _selectedExternalMethod = 1;
    [ObservableProperty] private int _selectedStringAlgo = 1;
    [ObservableProperty] private int _sortColumnIndex = 0;
    [ObservableProperty] private int _delayMs = 10;
    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private string _inputFilePath = Path.Combine(Environment.CurrentDirectory, "lab4_input.txt");
    [ObservableProperty] private string _outputFilePath = Path.Combine(Environment.CurrentDirectory, "lab4_output.txt");

    [ObservableProperty] private string _currentRow1 = "— пусто —";
    [ObservableProperty] private string _currentRow2 = "— пусто —";
    [ObservableProperty] private string _currentExplanation = "Нажмите «Старт», чтобы начать сортировку.";

    [ObservableProperty] private bool _isPaused;
    [ObservableProperty] private bool _canStepBack;
    [ObservableProperty] private bool _canStepForward;
    [ObservableProperty] private string _pauseButtonText = "Пауза";
    [ObservableProperty] private int _currentStepNumber;

    public ObservableCollection<TableRowViewModel> FullTable { get; } = new();
    public ObservableCollection<FileTableViewModel> CurrentFiles { get; } = new();
    public ObservableCollection<SortLogEntry> Logs { get; } = new();
    public ObservableCollection<int> CurrentArray { get; } = new();
    public ObservableCollection<string> CurrentRows { get; } = new();
    public ObservableCollection<WordEntryViewModel> CurrentWords { get; } = new();
    public ObservableCollection<BucketEntry> CurrentBuckets { get; } = new();
    public ObservableCollection<BenchmarkRow> BenchmarkResults { get; } = new();

    private CancellationTokenSource? _cts;
    private List<SortSnapshot> _currentSnapshots = new();
    private int _currentDisplayIndex = -1;
    private int _nextStepIndex;

    public Lab4ViewModel(int taskNumber)
    {
        SelectedTask = taskNumber switch
        {
            1 or 2 or 3 => taskNumber,
            _ => 1
        };
    }

    private static readonly (string Country, string Continent, string Capital)[] DemoCountries =
    {
        ("Россия", "Европа", "Москва"),
        ("США", "Сев.Америка", "Вашингтон"),
        ("Китай", "Азия", "Пекин"),
        ("Бразилия", "Юж.Америка", "Бразилиа"),
        ("Австралия", "Австралия", "Канберра"),
        ("Индия", "Азия", "Нью-Дели"),
        ("Аргентина", "Юж.Америка", "Буэнос-Айрес"),
        ("Казахстан", "Азия", "Астана"),
        ("Алжир", "Африка", "Алжир"),
        ("Конго", "Африка", "Киншаса")
    };

    private static List<string> CreateDemoLines()
    {
        var rng = new Random();
        return DemoCountries
            .OrderBy(_ => rng.Next())
            .Select(c => $"{c.Country},{c.Continent},{c.Capital},{rng.Next(100_000, 10_000_000)},{rng.Next(1_000_000, 1_500_000_000)}")
            .ToList();
    }

    private static async Task WriteDemoFileAsync(string path, CancellationToken ct)
    {
        var fullPath = Path.GetFullPath(path);
        var directory = Path.GetDirectoryName(fullPath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        await File.WriteAllLinesAsync(fullPath, CreateDemoLines(), ct);
    }

    [RelayCommand]
    private async Task RegenerateFileAsync()
    {
        if (IsBusy) return;

        IsBusy = true;
        try
        {
            var inputPath = Path.GetFullPath(InputFilePath);
            await WriteDemoFileAsync(inputPath, CancellationToken.None);

            var rows = (await File.ReadAllLinesAsync(inputPath))
                .Where(l => !string.IsNullOrWhiteSpace(l))
                .ToList();

            ApplyVisualData(new SortSnapshot
            {
                Files = new List<FileTableSnapshot>
                {
                    new() { FileName = "Файл A", Subtitle = "входной файл (пересоздан)", Rows = rows }
                },
                Explanation = "Входной файл пересоздан новыми тестовыми данными.",
                SimpleExplanation = "Файл A заново заполнен новыми строками. Теперь можно снова запускать сортировку."
            });

            AddLog("Файл", $"Входной файл пересоздан: {inputPath}");
            CurrentExplanation = "Входной файл пересоздан. Таблица обновлена новыми данными.";
        }
        catch (Exception ex)
        {
            AddLog("Ошибка", $"Не удалось пересоздать файл: {ex.Message}");
            CurrentExplanation = $"Не удалось пересоздать файл: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task StartAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        IsPaused = false;
        PauseButtonText = "Пауза";
        _cts = new CancellationTokenSource();
        Logs.Clear();
        CurrentArray.Clear();
        CurrentRows.Clear();
        CurrentWords.Clear();
        CurrentBuckets.Clear();
        BenchmarkResults.Clear();
        FullTable.Clear();
        CurrentFiles.Clear();
        CurrentRow1 = "— пусто —";
        CurrentRow2 = "— пусто —";
        CurrentExplanation = "Запуск алгоритма...";
        CurrentStepNumber = 0;
        AddLog("Статус", "Запуск алгоритма...");

        try
        {
            switch (SelectedTask)
            {
                case 1: await RunInternalSortAsync(_cts.Token); break;
                case 2: await RunExternalSortAsync(_cts.Token); break;
                case 3: await RunStringSortAsync(_cts.Token); break;
            }
            if (!_cts.IsCancellationRequested)
            {
                AddLog("Статус", "Готово. Все шаги выполнены.");
                CurrentExplanation = "Сортировка завершена! Все элементы стоят на своих местах.";
            }
        }
        catch (OperationCanceledException)
        {
            AddLog("Статус", "Выполнение остановлено пользователем.");
            CurrentExplanation = "Сортировка остановлена.";
        }
        catch (Exception ex)
        {
            AddLog("Ошибка", ex.Message);
            CurrentExplanation = $"Произошла ошибка: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
            IsPaused = false;
            PauseButtonText = "Пауза";
            UpdateStepButtons();
        }
    }

    [RelayCommand]
    private void Stop()
    {
        _cts?.Cancel();
        IsPaused = false;
        PauseButtonText = "Пауза";
        UpdateStepButtons();
    }

    [RelayCommand]
    private void Pause()
    {
        if (!IsBusy) return;
        IsPaused = !IsPaused;
        PauseButtonText = IsPaused ? "Продолжить" : "Пауза";
        UpdateStepButtons();
    }

    [RelayCommand]
    private void StepBack()
    {
        if (!IsPaused) return;
        if (_currentDisplayIndex <= 0) return;

        int newIndex = _currentDisplayIndex - 1;
        _currentDisplayIndex = newIndex;
        CurrentStepNumber = newIndex + 1;

        ApplyVisualData(_currentSnapshots[newIndex]);

        var snap = _currentSnapshots[newIndex];
        if (!string.IsNullOrEmpty(snap.Explanation))
            AddLog("←", snap.Explanation);

        UpdateStepButtons();
    }

    [RelayCommand]
    private void StepForward()
    {
        if (!IsPaused) return;
        if (_currentDisplayIndex >= _currentSnapshots.Count - 1) return;

        int newIndex = _currentDisplayIndex + 1;
        _currentDisplayIndex = newIndex;
        _nextStepIndex = newIndex + 1;
        CurrentStepNumber = newIndex + 1;

        ApplyVisualData(_currentSnapshots[newIndex]);

        var snap = _currentSnapshots[newIndex];
        if (!string.IsNullOrEmpty(snap.Explanation))
            AddLog("Шаг", snap.Explanation);

        UpdateStepButtons();
    }

    private async Task RunInternalSortAsync(CancellationToken ct)
    {
        IVisualSortAlgorithm<int[]> algo = SelectedInternalAlgo switch
        {
            0 => new SelectionSortVisual(),
            1 => new BubbleSortVisual(),
            2 => new HeapSortVisual(),
            3 => new QuickSortVisual(),
            _ => new SelectionSortVisual()
        };

        if (algo is ICancelableAlgorithm c) c.CancellationToken = ct;

        var data = algo.Generate(30);
        foreach (var v in data) CurrentArray.Add(v);

        algo.Execute(data, 0);
        _currentSnapshots = algo.Snapshots;
        _currentDisplayIndex = -1;
        _nextStepIndex = 0;
        CurrentStepNumber = 0;
        UpdateStepButtons();

        while (_nextStepIndex < _currentSnapshots.Count && !ct.IsCancellationRequested)
        {
            while (IsPaused && !ct.IsCancellationRequested)
            {
                await Task.Delay(50, ct);
            }

            if (ct.IsCancellationRequested) break;

            int idx = _nextStepIndex;
            ApplySnapshotAt(idx);
            _nextStepIndex = idx + 1;

            await Task.Delay(DelayMs, ct);
        }
    }

    private async Task RunExternalSortAsync(CancellationToken ct)
    {
        var inputPath = Path.GetFullPath(InputFilePath);
        var outputPath = Path.GetFullPath(OutputFilePath);

        if (!File.Exists(inputPath))
            await WriteDemoFileAsync(inputPath, ct);

        var outputDirectory = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(outputDirectory))
            Directory.CreateDirectory(outputDirectory);

        var config = new ExternalSortConfig
        {
            InputFilePath = inputPath,
            OutputFilePath = outputPath,
            SortColumnIndex = SortColumnIndex,
            Delimiter = ','
        };

        IExternalSortAlgorithm algo = SelectedExternalMethod switch
        {
            1 => new ExternalNaturalMerge(),
            2 => new MultiwayMerge(),
            _ => new ExternalStraightMerge()
        };

        await Task.Run(() => algo.Execute(config), ct);

        _currentSnapshots = algo.Snapshots;
        _currentDisplayIndex = -1;
        _nextStepIndex = 0;
        CurrentStepNumber = 0;
        UpdateStepButtons();

        while (_nextStepIndex < _currentSnapshots.Count && !ct.IsCancellationRequested)
        {
            while (IsPaused && !ct.IsCancellationRequested)
            {
                await Task.Delay(50, ct);
            }

            if (ct.IsCancellationRequested) break;

            int idx = _nextStepIndex;
            ApplySnapshotAt(idx);
            _nextStepIndex = idx + 1;

            await Task.Delay(DelayMs, ct);
        }

        AddLog("Статус", $"Файл отсортирован. Результат записан в {outputPath}");
        CurrentExplanation = "Внешняя сортировка завершена! Файл упорядочен.";
    }

    private async Task RunStringSortAsync(CancellationToken ct)
    {
        var words = new List<string>
        {
            "apple", "banana", "cat", "dog", "apple", "bat", "car",
            "elephant", "banana", "frog", "apple", "dog", "cat", "bat"
        };

        IStringSortAlgorithm algo = SelectedStringAlgo == 0
            ? new BubbleStringSort()
            : new RadixStringSort();

        var sorted = await Task.Run(() => algo.Execute(words), ct);
        _currentSnapshots = algo.Snapshots;
        _currentDisplayIndex = -1;
        _nextStepIndex = 0;
        CurrentStepNumber = 0;
        UpdateStepButtons();

        while (_nextStepIndex < _currentSnapshots.Count && !ct.IsCancellationRequested)
        {
            while (IsPaused && !ct.IsCancellationRequested)
            {
                await Task.Delay(50, ct);
            }

            if (ct.IsCancellationRequested) break;

            int idx = _nextStepIndex;
            ApplySnapshotAt(idx);
            _nextStepIndex = idx + 1;

            await Task.Delay(Math.Max(DelayMs, 100), ct);
        }

        var frequencies = new Dictionary<string, int>();
        foreach (var w in sorted)
            frequencies[w] = frequencies.TryGetValue(w, out var c) ? c + 1 : 1;

        AddLog("Частоты", string.Join("; ", frequencies.Select(kv => $"{kv.Key}={kv.Value}")));

        AddLog("Статус", "Запускаем бенчмарк на разных длинах текста...");
        CurrentExplanation = "Запускаем эксперимент: сортируем тексты разной длины и замеряем время...";
        var sizes = new[] { 100, 500, 1000, 2000, 5000 };
        var benchAlgos = new IStringSortAlgorithm[] { new BubbleStringSort(), new RadixStringSort() };

        foreach (var size in sizes)
        {
            ct.ThrowIfCancellationRequested();
            var testData = BenchmarkService.GenerateText(size);

            foreach (var benchAlgo in benchAlgos)
            {
                var currentAlgo = benchAlgo;
                var ms = await Task.Run(() => BenchmarkService.Measure(currentAlgo, testData), ct);
                BenchmarkResults.Add(new BenchmarkRow
                {
                    AlgorithmName = currentAlgo.Name,
                    WordCount = size,
                    TimeMs = ms
                });
                AddLog("Бенчмарк", $"{currentAlgo.Name}: {size} слов -> {ms:F2} мс");
            }
        }
    }

    private void ApplyVisualData(SortSnapshot snap)
    {
        CurrentArray.Clear();
        if (snap.ArrayData != null)
            foreach (var v in snap.ArrayData) CurrentArray.Add(v);

        CurrentRows.Clear();
        CurrentWords.Clear();
        if (snap.CurrentRows != null && snap.CurrentRows.Length > 0)
        {
            for (int i = 0; i < snap.CurrentRows.Length; i++)
            {
                var row = snap.CurrentRows[i] ?? "";
                CurrentRows.Add(row);
                CurrentWords.Add(new WordEntryViewModel
                {
                    Text = row,
                    IsHighlighted = i == snap.ActiveRowIndex1 || i == snap.ActiveRowIndex2
                });
            }
            CurrentRow1 = snap.CurrentRows[0] ?? "— конец —";
            CurrentRow2 = snap.CurrentRows.Length > 1 ? snap.CurrentRows[1] ?? "— конец —" : "— конец —";
        }
        else
        {
            CurrentRow1 = "— пусто —";
            CurrentRow2 = "— пусто —";
        }

        CurrentBuckets.Clear();
        if (snap.Buckets != null)
            foreach (var kv in snap.Buckets)
                CurrentBuckets.Add(new BucketEntry
                {
                    Key = kv.Key,
                    Words = kv.Value,
                    IsHighlighted = snap.ActiveBucketKey.HasValue && snap.ActiveBucketKey.Value == kv.Key
                });

        FullTable.Clear();
        if (snap.FullTable != null)
        {
            for (int i = 0; i < snap.FullTable.Count; i++)
            {
                var cells = (snap.FullTable[i] ?? "").Split(',').Select(c => c.Trim()).ToArray();
                FullTable.Add(new TableRowViewModel
                {
                    Content = snap.FullTable[i],
                    Cells = cells,
                    RowNumber = i + 1,
                    IsHighlighted = i == snap.ActiveRowIndex1 || i == snap.ActiveRowIndex2
                });
            }
        }

        CurrentFiles.Clear();
        if (snap.Files != null)
        {
            foreach (var file in snap.Files)
            {
                var fileVm = new FileTableViewModel
                {
                    FileName = file.FileName,
                    Subtitle = file.Subtitle,
                    ActiveRowIndex = file.ActiveRowIndex
                };
                for (int i = 0; i < file.Rows.Count; i++)
                {
                    var cells = (file.Rows[i] ?? "").Split(',').Select(c => c.Trim()).ToArray();
                    fileVm.Rows.Add(new TableRowViewModel
                    {
                        Content = file.Rows[i],
                        Cells = cells,
                        RowNumber = i + 1,
                        IsHighlighted = i == file.ActiveRowIndex
                    });
                }
                CurrentFiles.Add(fileVm);
            }
        }

        // В правое окошко — простое объяснение
        if (!string.IsNullOrEmpty(snap.SimpleExplanation))
            CurrentExplanation = snap.SimpleExplanation;
        else if (!string.IsNullOrEmpty(snap.Explanation))
            CurrentExplanation = snap.Explanation;
    }

    private void ApplySnapshot(SortSnapshot snap)
    {
        ApplyVisualData(snap);

        if (!string.IsNullOrEmpty(snap.Explanation))
            AddLog("Шаг", snap.Explanation);
    }

    private void ApplySnapshotAt(int index)
    {
        if (index < 0 || index >= _currentSnapshots.Count) return;
        _currentDisplayIndex = index;
        CurrentStepNumber = index + 1;

        ApplyVisualData(_currentSnapshots[index]);

        // Добавляем запись в лог
        var snap = _currentSnapshots[index];
        if (!string.IsNullOrEmpty(snap.Explanation))
            AddLog("Шаг", snap.Explanation);

        UpdateStepButtons();
    }

    private void UpdateStepButtons()
    {
        CanStepBack = IsPaused && _currentDisplayIndex > 0;
        CanStepForward = IsPaused && _currentDisplayIndex < _currentSnapshots.Count - 1;
    }

    private void AddLog(string action, string details)
    {
        Logs.Add(new SortLogEntry { ActionType = action, Details = details });
    }
}

public class TableRowViewModel
{
    public string Content { get; set; } = "";
    public string[] Cells { get; set; } = Array.Empty<string>();
    public int RowNumber { get; set; }
    public bool IsHighlighted { get; set; }
    public string ActiveMarker => IsHighlighted ? "▶" : "";

    public string Cell0 => CellAt(0);
    public string Cell1 => CellAt(1);
    public string Cell2 => CellAt(2);
    public string Cell3 => CellAt(3);
    public string Cell4 => CellAt(4);

    private string CellAt(int index) => index < Cells.Length ? Cells[index] : "";
}

public class WordEntryViewModel
{
    public string Text { get; set; } = "";
    public bool IsHighlighted { get; set; }
}

public class FileTableViewModel
{
    public string FileName { get; set; } = "";
    public string Subtitle { get; set; } = "";
    public int ActiveRowIndex { get; set; } = -1;
    public List<TableRowViewModel> Rows { get; } = new();

    public string ActiveValue => ActiveRowIndex >= 0 && ActiveRowIndex < Rows.Count
        ? $"[{Rows[ActiveRowIndex].RowNumber}] {Rows[ActiveRowIndex].Content}"
        : "—";
}

public class BenchmarkRow
{
    public string AlgorithmName { get; set; } = "";
    public int WordCount { get; set; }
    public double TimeMs { get; set; }
}