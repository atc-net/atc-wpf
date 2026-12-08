#pragma warning disable IDE0130
namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// What an <see cref="ItemsControl"/> with <see cref="EmptyState"/> shows.
/// </summary>
internal enum EmptyStateKind
{
    /// <summary>Items.</summary>
    None,

    /// <summary>No items: its source has none.</summary>
    Empty,

    /// <summary>No items: a filter hides every item of its source.</summary>
    Filtered,
}