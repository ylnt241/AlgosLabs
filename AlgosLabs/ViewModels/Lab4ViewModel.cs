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
    [ObservableProperty] private string _inputFilePath = @"C:\temp\input.txt";
    [ObservableProperty] private string _outputFilePath = @"C:\temp\output.txt";

    [ObservableProperty] private string _currentRow1 = "— пусто —";
    [ObservableProperty] private string _currentRow2 = "— пусто —";
    [ObservableProperty] private string _currentExplanation = "Нажмите «Старт», чтобы начать сортировку.";

    [ObservableProperty] private bool _isPaused;
    [ObservableProperty] private bool _canStepBack;
    [ObservableProperty] private bool _canStepForward;
    [ObservableProperty] private string _pauseButtonText = "Пауза";
    [ObservableProperty] private int _currentStepNumber;

    public ObservableCollection<TableRowViewModel> FullTable { get; } = new();
    public ObservableCollection<SortLogEntry> Logs { get; } = new();
    public ObservableCollection<int> CurrentArray { get; } = new();
    public ObservableCollection<string> CurrentRows { get; } = new();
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
        CurrentBuckets.Clear();
        BenchmarkResults.Clear();
        FullTable.Clear();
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
        if (!File.Exists(InputFilePath))
        {
            var dir = Path.GetDirectoryName(InputFilePath);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

            var lines = new[]
            {
                "Россия,Европа,Москва,17125187,146000000",
                "США,Сев.Америка,Вашингтон,9833517,331000000",
                "Китай,Азия,Пекин,9596961,1412000000",
                "Бразилия,Юж.Америка,Бразилиа,8515767,214000000",
                "Австралия,Австралия,Канберра,7692024,26000000",
                "Индия,Азия,Нью-Дели,3287263,1408000000",
                "Аргентина,Юж.Америка,Буэнос-Айрес,2780400,45800000",
                "Казахстан,Азия,Астана,2724900,19400000",
                "Алжир,Африка,Алжир,2381741,44600000",
                "Конго,Африка,Киншаса,2344858,102000000"
            };
            await File.WriteAllLinesAsync(InputFilePath, lines, ct);
        }

        var config = new ExternalSortConfig
        {
            InputFilePath = InputFilePath,
            OutputFilePath = OutputFilePath,
            SortColumnIndex = SortColumnIndex,
            Delimiter = ','
        };

        IExternalSortAlgorithm algo = SelectedExternalMethod switch
        {
            2 => new ExternalNaturalMerge(),
            3 => new MultiwayMerge(),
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

        AddLog("Статус", $"Файл отсортирован. Результат записан в {OutputFilePath}");
        CurrentExplanation = "Внешняя сортировка завершена! Файл упорядочен.";
    }

    private async Task RunStringSortAsync(CancellationToken ct)
    {
        var words = new List<string>
        {
            "apple", "banana", "cat", "dog", "apple", "bat", "car",
            "elephant", "banana", "frog", "apple", "dog", "cat", "bat"
        };

        IStringSortAlgorithm algo = SelectedStringAlgo == 1
            ? new BubbleStringSort()
            : new RadixStringSort();

        var sorted = await Task.Run(() => algo.Execute(words), ct);

        foreach (var snap in algo.Snapshots)
        {
            ct.ThrowIfCancellationRequested();
            ApplySnapshot(snap);
            await Task.Delay(Math.Max(DelayMs, 300), ct);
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
                var ms = BenchmarkService.Measure(benchAlgo, testData);
                BenchmarkResults.Add(new BenchmarkRow
                {
                    AlgorithmName = benchAlgo.Name,
                    WordCount = size,
                    TimeMs = ms
                });
                AddLog("Бенчмарк", $"{benchAlgo.Name}: {size} слов -> {ms:F2} мс");
            }
        }
    }

    private void ApplyVisualData(SortSnapshot snap)
    {
        CurrentArray.Clear();
        if (snap.ArrayData != null)
            foreach (var v in snap.ArrayData) CurrentArray.Add(v);

        CurrentRows.Clear();
        if (snap.CurrentRows != null && snap.CurrentRows.Length >= 2)
        {
            foreach (var r in snap.CurrentRows) CurrentRows.Add(r);
            CurrentRow1 = snap.CurrentRows[0] ?? "— конец —";
            CurrentRow2 = snap.CurrentRows[1] ?? "— конец —";
        }
        else
        {
            CurrentRow1 = "— пусто —";
            CurrentRow2 = "— пусто —";
        }

        CurrentBuckets.Clear();
        if (snap.Buckets != null)
            foreach (var kv in snap.Buckets)
                CurrentBuckets.Add(new BucketEntry { Key = kv.Key, Words = kv.Value });

        FullTable.Clear();
        if (snap.FullTable != null)
        {
            for (int i = 0; i < snap.FullTable.Count; i++)
            {
                FullTable.Add(new TableRowViewModel
                {
                    Content = snap.FullTable[i],
                    IsHighlighted = i == snap.ActiveRowIndex1 || i == snap.ActiveRowIndex2
                });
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
    public bool IsHighlighted { get; set; }
}

public class BenchmarkRow
{
    public string AlgorithmName { get; set; } = "";
    public int WordCount { get; set; }
    public double TimeMs { get; set; }
}