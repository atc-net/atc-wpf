namespace Atc.Wpf.UndoRedo.Tests;

/// <summary>
/// Tests that build the history view run one at a time: WPF's resource package fails when two threads load the view's
/// XAML at the same moment.
/// </summary>
[CollectionDefinition(nameof(HistoryViewTestGroup), DisableParallelization = true)]
public sealed class HistoryViewTestGroup;