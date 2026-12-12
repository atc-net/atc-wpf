namespace Atc.Wpf.UndoRedo.Tests;

/// <summary>
/// Tests that switch the app's language, or the resource classes' following of it, run one at a time.
/// </summary>
[CollectionDefinition(nameof(UiCultureTestGroup), DisableParallelization = true)]
public sealed class UiCultureTestGroup;