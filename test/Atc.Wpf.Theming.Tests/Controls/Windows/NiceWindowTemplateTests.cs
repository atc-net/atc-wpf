namespace Atc.Wpf.Theming.Tests.Controls.Windows;

[Collection(nameof(DesktopWindowTestGroup))]
public sealed class NiceWindowTemplateTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    /// <summary>
    /// A window whose template is applied again (a style or theme switch) raises WindowTransitionCompleted once per
    /// finished transition, not once per time the template was applied.
    /// </summary>
    [StaFact]
    public void WindowTransitionCompleted_TemplateAppliedTwice_IsRaisedOnce()
    {
        // Arrange
        var window = NiceWindowFactory.Create();
        window.ApplyTemplate();
        window.OnApplyTemplate();
        var content = Assert.IsType<NiceContentControl>(window.Template.FindName("PART_Content", window));
        var raised = 0;
        window.WindowTransitionCompleted += (_, _) => raised++;

        // Act
        content.RaiseEvent(new RoutedEventArgs(NiceContentControl.TransitionCompletedEvent));

        // Assert
        Assert.Equal(1, raised);
    }
}