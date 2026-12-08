namespace Atc.Wpf.Testing;

/// <summary>
/// A message WPF data binding wrote to its trace, such as a binding error.
/// </summary>
/// <param name="Id">The message number, as in "System.Windows.Data Error: 40"; 40 is a path that was not found.</param>
/// <param name="Message">The message.</param>
public readonly record struct BindingTraceEvent(
    int Id,
    string Message);