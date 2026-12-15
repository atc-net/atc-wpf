namespace Atc.Wpf.Theming.Controls.Windows;

/// <content>
/// The window closes when its view model asks for it (<see cref="Atc.XamlToolkit.Mvvm.IRequestClose"/>).
/// </content>
public partial class NiceWindow
{
    /// <summary>
    /// The view model this window handed to WindowCloser itself, to tell it from one the app set.
    /// </summary>
    private Atc.XamlToolkit.Mvvm.IRequestClose? closeRequestSource;

    /// <summary>
    /// Whether the window closes when its <see cref="FrameworkElement.DataContext"/> asks for it: a view model that
    /// implements <see cref="Atc.XamlToolkit.Mvvm.IRequestClose"/> (every <c>ViewModelDialogBase</c>) and calls
    /// <c>RequestClose(true)</c> closes the window, and a window shown with <see cref="Window.ShowDialog"/> returns
    /// the result. The default is <see langword="true"/>. A <c>WindowCloser.Source</c> the app sets on the window
    /// (a value, a binding or a style) wins.
    /// </summary>
    [DependencyProperty(
        DefaultValue = true,
        PropertyChangedCallback = nameof(OnClosesOnRequestChanged))]
    private bool closesOnRequest;

    private static void OnClosesOnRequestChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((NiceWindow)d).UpdateCloseRequestSource();

    /// <summary>
    /// Hands an IRequestClose DataContext to WindowCloser, which closes the window on a request (with the dialog
    /// result only when the window is modal, on the window's thread, and not while it is closing).
    /// </summary>
    private void UpdateCloseRequestSource()
    {
        var property = Atc.XamlToolkit.Mvvm.WindowCloser.SourceProperty;
        var current = Atc.XamlToolkit.Mvvm.WindowCloser.GetSource(this);

        if (DependencyPropertyHelper.GetValueSource(this, property).IsExpression ||
            (current is not null && !ReferenceEquals(current, closeRequestSource)))
        {
            return;
        }

        var source = ClosesOnRequest
            ? DataContext as Atc.XamlToolkit.Mvvm.IRequestClose
            : null;

        closeRequestSource = source;

        if (ReferenceEquals(source, current))
        {
            return;
        }

        if (source is null)
        {
            ClearValue(property);
        }
        else
        {
            Atc.XamlToolkit.Mvvm.WindowCloser.SetSource(this, source);
        }
    }
}