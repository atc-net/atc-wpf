namespace Atc.Wpf.Theming.Tests.TestSupport;

/// <summary>
/// Tests that maximize a shown window and check where it ends up; they run one at a time, apart from all other tests,
/// because windows that tests on other threads show and close at the same time take the activation while the window
/// is being maximized, and Windows then leaves it maximized at its old size.
/// </summary>
[CollectionDefinition(nameof(DesktopWindowTestGroup), DisableParallelization = true)]
public sealed class DesktopWindowTestGroup;