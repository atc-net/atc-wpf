namespace Atc.Wpf.Network.Scanner;

/// <content>
/// The export of the shown hosts to a CSV or JSON file and to the clipboard.
/// </content>
public partial class NetworkScannerViewModel
{
    /// <summary>
    /// Gets or sets the function that chooses the file the Export command writes to: it gets the suggested file name
    /// (<c>network-scan.csv</c>) and returns the path to write, or <see langword="null"/> to cancel. A path ending in
    /// <c>.json</c> gets JSON, any other CSV. Without one, the Export command asks with a save file dialog (CSV or
    /// JSON by the chosen filter). Set it to use the app's own file picker or, in a test, to write without a dialog.
    /// </summary>
    public Func<string, string?>? ChooseExportFile { get; set; }

    /// <summary>
    /// Gets the rows the filters show, in the shown order.
    /// </summary>
    /// <returns>The visible rows.</returns>
    public IReadOnlyList<NetworkHostViewModel> GetVisibleEntries()
        => view.Cast<NetworkHostViewModel>().ToList();

    private bool CanExport()
        => Entries.Count > 0;

    [RelayCommand(CanExecute = nameof(CanExport))]
    private void CopyAllEntries()
        => ClipboardHelper.TrySetText(NetworkScanExport.ToCsv(GetVisibleEntries()));

    [RelayCommand(CanExecute = nameof(CanExport))]
    private void Export()
    {
        if (ChooseExportTarget() is not var (path, asJson))
        {
            return;
        }

        var content = asJson
            ? NetworkScanExport.ToJson(GetVisibleEntries())
            : NetworkScanExport.ToCsv(GetVisibleEntries());
        var error = TryWriteExport(path, content);
        if (error is not null)
        {
            ShowExportFailure(error);
        }
    }

    /// <summary>
    /// The file to export to and whether it gets JSON: from <see cref="ChooseExportFile"/> by its extension, else from
    /// a save file dialog by its filter; <see langword="null"/> when the user cancels.
    /// </summary>
    private (string Path, bool AsJson)? ChooseExportTarget()
    {
        if (ChooseExportFile is { } choose)
        {
            return choose("network-scan.csv") is { Length: > 0 } chosen
                ? (chosen, chosen.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
                : null;
        }

        var dialog = new Microsoft.Win32.SaveFileDialog
        {
            FileName = "network-scan",
            DefaultExt = ".csv",
            Filter = "CSV (*.csv)|*.csv|JSON (*.json)|*.json",
        };

        return dialog.ShowDialog() == true
            ? (dialog.FileName, dialog.FilterIndex == 2)
            : null;
    }

    /// <summary>
    /// A read-only, locked or vanished target is a user-facing message, not a crash of the host app.
    /// </summary>
    internal static Exception? TryWriteExport(
        string path,
        string content)
    {
        try
        {
            File.WriteAllText(path, content, Encoding.UTF8);
            return null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Security.SecurityException)
        {
            return ex;
        }
    }

    /// <summary>
    /// Tells of a failed write through <see cref="DialogService"/>, else through a dialog box owned by the app's
    /// window; with neither, nothing is shown. The command does not wait for the answer: its public type stays a
    /// synchronous command.
    /// </summary>
    private void ShowExportFailure(Exception ex)
    {
        var errorService = DialogService ??
            (Atc.Wpf.Components.Dialogs.DialogService.GetOwnerWindow() is null
                ? null
                : new Atc.Wpf.Components.Dialogs.DialogService());

        if (errorService is null)
        {
            return;
        }

        var message = string.Format(
            CultureInfo.CurrentCulture,
            Resources.Resources.CouldNotExportFormat1,
            ex.Message);

        _ = errorService.ShowError(Resources.Resources.ExportFailed, message, CancellationToken.None);
    }
}