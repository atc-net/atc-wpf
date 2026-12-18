namespace Atc.Wpf.UiTests;

/// <summary>
/// Reads the theme and look the sample app's explorer shows, through UI Automation: the "Fluent look" check box and
/// the theme selector's value. The two elements are found once and read again on each call, so a check per sample
/// costs a few property reads.
/// </summary>
internal sealed class SampleShownVariant
{
    private const string FluentLookCheckBoxId = "SampleFluentLook";
    private const string ThemeSelectorsId = "SampleThemeSelectors";

    private readonly AutomationElement fluentLookCheckBox;
    private readonly AutomationElement themeComboBox;

    private SampleShownVariant(
        AutomationElement fluentLookCheckBox,
        AutomationElement themeComboBox)
    {
        this.fluentLookCheckBox = fluentLookCheckBox;
        this.themeComboBox = themeComboBox;
    }

    /// <summary>
    /// Finds the explorer's "Fluent look" check box and theme combo box in the main window.
    /// </summary>
    /// <param name="mainWindow">The sample app's main window.</param>
    /// <returns>The reader.</returns>
    public static SampleShownVariant Find(Window mainWindow)
    {
        ArgumentNullException.ThrowIfNull(mainWindow);

        var checkBox = Retry.WhileNull(
            () => mainWindow.FindFirstDescendant(cf => cf.ByAutomationId(FluentLookCheckBoxId)),
            timeout: TimeSpan.FromSeconds(10),
            interval: TimeSpan.FromMilliseconds(200)).Result;
        Assert.True(checkBox is not null, $"[{SampleVariant.Current}] The sample app's 'Fluent look' check box ({FluentLookCheckBoxId}) was not found, so the run can't tell which look it tests.");

        // The theme selector comes first in the theme and accent selectors.
        var comboBox = Retry.WhileNull(
            () => mainWindow
                .FindFirstDescendant(cf => cf.ByAutomationId(ThemeSelectorsId))
                ?.FindFirstDescendant(cf => cf.ByControlType(ControlType.ComboBox)),
            timeout: TimeSpan.FromSeconds(10),
            interval: TimeSpan.FromMilliseconds(200)).Result;
        Assert.True(comboBox is not null, $"[{SampleVariant.Current}] The sample app's theme selector ({ThemeSelectorsId}) was not found, so the run can't tell which theme it tests.");

        return new SampleShownVariant(checkBox, comboBox);
    }

    /// <summary>
    /// Reads whether the "Fluent look" check box is ticked.
    /// </summary>
    /// <returns>Ticked or not; <see langword="null"/> when it can't be read.</returns>
    public bool? ReadIsFluentLook()
        => fluentLookCheckBox.Patterns.Toggle.PatternOrDefault?.ToggleState.ValueOrDefault switch
        {
            ToggleState.On => true,
            ToggleState.Off => false,
            _ => null,
        };

    /// <summary>
    /// Reads the name the theme selector shows for the selected theme, in the app's language (e.g. <c>Dark</c>,
    /// <c>Mørk</c>). A combo box that has never been opened has no items to read, so it is opened and closed again
    /// through UI Automation, without the mouse, and the keyboard focus goes back where it was.
    /// </summary>
    /// <returns>The name; <see langword="null"/> when it can't be read.</returns>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Best-effort focus restore; the read's result carries the outcome.")]
    public string? ReadThemeText()
    {
        if (SelectedItemText() is { } text)
        {
            return text;
        }

        if (themeComboBox.Patterns.ExpandCollapse.PatternOrDefault is not { } expandCollapse)
        {
            return null;
        }

        // An opened combo box takes the keyboard focus.
        var focused = themeComboBox.Automation.FocusedElement();
        expandCollapse.Expand();

        try
        {
            return Retry.WhileNull(
                SelectedItemText,
                timeout: TimeSpan.FromSeconds(5),
                interval: TimeSpan.FromMilliseconds(100)).Result;
        }
        finally
        {
            expandCollapse.Collapse();

            try
            {
                focused?.Focus();
            }
            catch (Exception)
            {
                // Best effort: the element may be gone.
            }
        }
    }

    /// <summary>
    /// The text of the selected item: its template shows the theme's name in a text element.
    /// </summary>
    private string? SelectedItemText()
        => themeComboBox.Patterns.Selection.PatternOrDefault?.Selection.ValueOrDefault?
            .FirstOrDefault()
            ?.FindFirstDescendant(cf => cf.ByControlType(ControlType.Text))
            ?.Name;
}