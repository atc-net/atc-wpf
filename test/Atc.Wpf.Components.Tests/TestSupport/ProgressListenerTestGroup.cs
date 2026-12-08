namespace Atc.Wpf.Components.Tests.TestSupport;

/// <summary>
/// The tests that use the progress listeners share one UI thread and run alone.
/// </summary>
[CollectionDefinition(nameof(ProgressListenerTestGroup), DisableParallelization = true)]
[SuppressMessage("Naming", "CA1711:Identifiers should not have incorrect suffix", Justification = "xUnit collection definition.")]
public sealed class ProgressListenerTestGroup : ICollectionFixture<ProgressListenerThread>;