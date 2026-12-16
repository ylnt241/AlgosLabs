using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AlgosLabs.Views.Sections;

public partial class Lab4SectionView : UserControl
{
    private const double AutoScrollThreshold = 50.0;
    private bool _isUserScrollingUpLog;
    private bool _isUserScrollingUpExplanation;

    private ScrollViewer? _logScrollViewer1;
    private ScrollViewer? _logScrollViewer2;
    private ScrollViewer? _logScrollViewer3;
    private ScrollViewer? _explanationScrollViewer;

    public Lab4SectionView()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    private void OnLoaded(object? sender, RoutedEventArgs e)
    {
        _logScrollViewer1 = this.FindControl<ScrollViewer>("LogScrollViewer1");
        _logScrollViewer2 = this.FindControl<ScrollViewer>("LogScrollViewer2");
        _logScrollViewer3 = this.FindControl<ScrollViewer>("LogScrollViewer3");
        _explanationScrollViewer = this.FindControl<ScrollViewer>("ExplanationScrollViewer");

        if (DataContext is ViewModels.Lab4ViewModel vm)
        {
            vm.Logs.CollectionChanged += (s, args) =>
            {
                if (!_isUserScrollingUpLog)
                    ScrollActiveLogToBottom();
            };

            vm.PropertyChanged += (s, args) =>
            {
                if (args.PropertyName == nameof(ViewModels.Lab4ViewModel.CurrentExplanation))
                {
                    if (!_isUserScrollingUpExplanation)
                        ScrollExplanationToBottom();
                }
            };
        }

        if (_logScrollViewer1 != null) _logScrollViewer1.ScrollChanged += OnLogScrollChanged;
        if (_logScrollViewer2 != null) _logScrollViewer2.ScrollChanged += OnLogScrollChanged;
        if (_logScrollViewer3 != null) _logScrollViewer3.ScrollChanged += OnLogScrollChanged;
        if (_explanationScrollViewer != null) _explanationScrollViewer.ScrollChanged += OnExplanationScrollChanged;
    }

    private void OnLogScrollChanged(object? sender, ScrollChangedEventArgs e)
    {
        if (sender is not ScrollViewer scrollViewer) return;

        double maxOffset = scrollViewer.Extent.Height - scrollViewer.Viewport.Height;
        double distanceFromBottom = maxOffset - scrollViewer.Offset.Y;
        _isUserScrollingUpLog = distanceFromBottom > AutoScrollThreshold;
    }

    private void OnExplanationScrollChanged(object? sender, ScrollChangedEventArgs e)
    {
        if (sender is not ScrollViewer scrollViewer) return;

        double maxOffset = scrollViewer.Extent.Height - scrollViewer.Viewport.Height;
        double distanceFromBottom = maxOffset - scrollViewer.Offset.Y;
        _isUserScrollingUpExplanation = distanceFromBottom > AutoScrollThreshold;
    }

    private void ScrollActiveLogToBottom()
    {
        ScrollViewer? activeViewer = null;

        if (DataContext is ViewModels.Lab4ViewModel vm)
        {
            activeViewer = vm.SelectedTask switch
            {
                1 => _logScrollViewer1,
                2 => _logScrollViewer2,
                3 => _logScrollViewer3,
                _ => null
            };
        }

        if (activeViewer == null) return;

        double maxOffset = activeViewer.Extent.Height - activeViewer.Viewport.Height;
        if (maxOffset <= 0) return;

        activeViewer.Offset = new Vector(activeViewer.Offset.X, maxOffset);
    }

    private void ScrollExplanationToBottom()
    {
        if (_explanationScrollViewer == null) return;

        double maxOffset = _explanationScrollViewer.Extent.Height - _explanationScrollViewer.Viewport.Height;
        if (maxOffset <= 0) return;

        _explanationScrollViewer.Offset = new Vector(_explanationScrollViewer.Offset.X, maxOffset);
    }
}