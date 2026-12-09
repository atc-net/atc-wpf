namespace Atc.Wpf.Forms.Tests.TestSupport;

/// <summary>
/// Tests that change the process-wide format culture (<c>CultureManager.FormatCulture</c>) or UI culture; they run one
/// at a time, apart from all other tests.
/// </summary>
[CollectionDefinition(nameof(FormatCultureTestGroup), DisableParallelization = true)]
public sealed class FormatCultureTestGroup;