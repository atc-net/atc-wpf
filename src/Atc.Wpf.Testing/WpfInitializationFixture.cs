namespace Atc.Wpf.Testing;

/// <summary>
/// Runs <see cref="WpfStaticInitialization.EnsureInitialized"/> when the test framework creates it: an assembly
/// fixture, so it runs before any test. In xunit v3: <c>[assembly: AssemblyFixture(typeof(WpfInitializationFixture))]</c>.
/// </summary>
public sealed class WpfInitializationFixture
{
    /// <summary>
    /// Initializes a new instance of the <see cref="WpfInitializationFixture"/> class, and WPF's type initializers.
    /// </summary>
    public WpfInitializationFixture()
        => WpfStaticInitialization.EnsureInitialized();
}