namespace Atc.Wpf.Controls.Tests.TestSupport;

/// <summary>
/// Tests that show windows and depend on which one is active; they run one at a time, apart from all other tests,
/// because windows shown by tests on other threads at the same time take the activation from them.
/// </summary>
[CollectionDefinition(nameof(DesktopWindowTestGroup), DisableParallelization = true)]
public sealed class DesktopWindowTestGroup;