namespace Atc.Wpf.Components.Tests.Monitoring;

/// <summary>
/// The application monitor's CSV export: a value that starts like a formula is written as text, so a log message
/// opened in a spreadsheet never runs as a formula; other values keep their plain CSV quoting.
/// </summary>
public sealed class ApplicationMonitorExportServiceTests
{
    [Theory]
    [InlineData("=HYPERLINK(\"http://x\")", "\"'=HYPERLINK(\"\"http://x\"\")\"")]
    [InlineData("+1+1", "\"'+1+1\"")]
    [InlineData("-2+3", "\"'-2+3\"")]
    [InlineData("@SUM(A1)", "\"'@SUM(A1)\"")]
    [InlineData("\tcmd", "\"'\tcmd\"")]
    [InlineData("Started", "Started")]
    [InlineData("a, b", "\"a, b\"")]
    [InlineData("say \"hi\"", "\"say \"\"hi\"\"\"")]
    public void Csv_Message_IsWrittenAsText(
        string message,
        string expectedCell)
    {
        var lines = ExportCsv(new ApplicationEventEntry(LogCategoryType.Information, "Area", message));

        Assert.Equal("Timestamp,Category,Area,Message", lines[0]);
        Assert.EndsWith(",Information,Area," + expectedCell, lines[1], StringComparison.Ordinal);
    }

    [Fact]
    public void Csv_AreaStartingLikeAFormula_IsWrittenAsText()
    {
        var lines = ExportCsv(new ApplicationEventEntry(LogCategoryType.Warning, "=cmd|' /C calc'!A0", "Message"));

        Assert.EndsWith(",Warning,\"'=cmd|' /C calc'!A0\",Message", lines[1], StringComparison.Ordinal);
    }

    private static string[] ExportCsv(ApplicationEventEntry entry)
    {
        var file = Path.Combine(Path.GetTempPath(), "atc-wpf-tests", Guid.NewGuid().ToString("N") + ".csv");

        try
        {
            Atc.Wpf.Components.Monitoring.Internal.ApplicationMonitorExportService.Export(
                [entry],
                file,
                ApplicationMonitorExportFormat.Csv);

            return File.ReadAllText(file).Split(Environment.NewLine);
        }
        finally
        {
            File.Delete(file);
        }
    }
}