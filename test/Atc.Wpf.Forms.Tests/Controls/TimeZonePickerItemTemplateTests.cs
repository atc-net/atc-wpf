namespace Atc.Wpf.Forms.Tests.Controls;

public sealed class TimeZonePickerItemTemplateTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    /// <summary>
    /// A zone west of Greenwich is shown with its minus sign, and its offset is shown once (the display name has it).
    /// </summary>
    [StaFact]
    public void DefaultItemTemplate_WesternZone_ShowsTheOffsetOnceWithItsSign()
    {
        // Arrange
        var eastern = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
        var sut = new TimeZonePicker();

        // Act
        var texts = ShownTexts(sut, eastern);

        // Assert
        var withOffset = texts.Where(x => x.Contains("05:00", StringComparison.Ordinal)).ToList();
        var text = Assert.Single(withOffset);
        Assert.Contains("-05:00", text, StringComparison.Ordinal);
    }

    private static List<string> ShownTexts(
        TimeZonePicker picker,
        TimeZoneInfo timeZone)
    {
        var presenter = new ContentPresenter
        {
            Content = timeZone,
            ContentTemplate = picker.ResolvedItemTemplate,
        };
        using var host = OffScreenHost.Show(presenter);

        var texts = new List<string>();
        Collect(presenter, texts);
        return texts;
    }

    private static void Collect(
        DependencyObject element,
        List<string> texts)
    {
        if (element is TextBlock { Text.Length: > 0 } textBlock)
        {
            texts.Add(textBlock.Text);
        }

        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(element); i++)
        {
            Collect(VisualTreeHelper.GetChild(element, i), texts);
        }
    }
}