namespace Atc.Wpf.AppVersion.Tests;

/// <summary>
/// Tests that replace the static <see cref="UrlLauncher.Open"/> run one at a time.
/// </summary>
[CollectionDefinition(nameof(UrlLauncherTestGroup), DisableParallelization = true)]
public sealed class UrlLauncherTestGroup;