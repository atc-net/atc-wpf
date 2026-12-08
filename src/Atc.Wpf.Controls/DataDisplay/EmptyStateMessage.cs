namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// The ready look for an empty list or grid: an icon, a title, a line of help and an optional button, centred. Give
/// it as <see cref="EmptyState"/> content, or use it on its own.
/// </summary>
/// <remarks>
/// Only the button takes clicks: over a list, a click on the icon or the texts goes through to the list.
/// </remarks>
/// <example>
/// <code language="xml">
/// &lt;atc:EmptyState.Content&gt;
///     &lt;atc:EmptyStateMessage
///         Title="No cameras yet"
///         Description="Add a camera to see it here."
///         Command="{Binding Path=AddCameraCommand}"
///         CommandText="Add camera" /&gt;
/// &lt;/atc:EmptyState.Content&gt;
/// </code>
/// </example>
[DefaultStyleKey]
public sealed partial class EmptyStateMessage : Control
{
    /// <summary>
    /// The icon above the title, such as one of the built-in icons (<c>MediaIcons.Camera</c>), drawn as they are: a
    /// round stroke in a 24 × 24 box. None when <see langword="null"/>.
    /// </summary>
    [DependencyProperty]
    private Geometry? icon;

    /// <summary>
    /// The title, such as "No cameras yet".
    /// </summary>
    [DependencyProperty]
    private string? title;

    /// <summary>
    /// A line of help under the title, such as "Add a camera to see it here.".
    /// </summary>
    [DependencyProperty]
    private string? description;

    /// <summary>
    /// The command of the button; without it, or without <see cref="CommandText"/>, there is no button.
    /// </summary>
    [DependencyProperty]
    private ICommand? command;

    /// <summary>
    /// The parameter passed to <see cref="Command"/>.
    /// </summary>
    [DependencyProperty]
    private object? commandParameter;

    /// <summary>
    /// The text of the button, such as "Add camera".
    /// </summary>
    [DependencyProperty]
    private string? commandText;

    static EmptyStateMessage()
    {
        OverrideDefaultStyleKey();
        StyleCheck.Register(typeof(EmptyStateMessage));
    }
}