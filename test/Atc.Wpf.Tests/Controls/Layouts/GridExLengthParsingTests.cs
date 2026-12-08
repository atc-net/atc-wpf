namespace Atc.Wpf.Tests.Controls.Layouts;

public sealed class GridExLengthParsingTests
{
    [StaFact]
    public void Rows_WithDecimalStar_IsParsedInvariantOfTheCurrentCulture()
    {
        RunWithCulture("da-DK", () =>
        {
            var grid = new GridEx();

            grid.Rows = "1.5*,*";

            Assert.Equal(2, grid.RowDefinitions.Count);
            Assert.True(grid.RowDefinitions[0].Height.IsStar);
            Assert.Equal(1.5, grid.RowDefinitions[0].Height.Value);
            Assert.Equal(1.0, grid.RowDefinitions[1].Height.Value);
        });
    }

    [StaFact]
    public void Columns_WithDecimalPixels_IsParsedInvariantOfTheCurrentCulture()
    {
        RunWithCulture("da-DK", () =>
        {
            var grid = new GridEx();

            grid.Columns = "12.5,Auto";

            Assert.Equal(2, grid.ColumnDefinitions.Count);
            Assert.True(grid.ColumnDefinitions[0].Width.IsAbsolute);
            Assert.Equal(12.5, grid.ColumnDefinitions[0].Width.Value);
            Assert.True(grid.ColumnDefinitions[1].Width.IsAuto);
        });
    }

    [StaFact]
    public void Rows_WithTrailingComma_IgnoresTheEmptyToken()
    {
        var grid = new GridEx();

        grid.Rows = "Auto,*,";

        Assert.Equal(2, grid.RowDefinitions.Count);
        Assert.True(grid.RowDefinitions[0].Height.IsAuto);
        Assert.True(grid.RowDefinitions[1].Height.IsStar);
    }

    [StaFact]
    public void Columns_WithSpacesAroundTokens_TrimsTheTokens()
    {
        var grid = new GridEx();

        grid.Columns = " 2* , Auto , 100 ";

        Assert.Equal(3, grid.ColumnDefinitions.Count);
        Assert.Equal(2.0, grid.ColumnDefinitions[0].Width.Value);
        Assert.True(grid.ColumnDefinitions[1].Width.IsAuto);
        Assert.Equal(100.0, grid.ColumnDefinitions[2].Width.Value);
    }

    [StaFact]
    public void Rows_WithInvalidToken_FallsBackToAutoInsteadOfThrowing()
    {
        var grid = new GridEx();

        grid.Rows = "*,bogus,2*";

        Assert.Equal(3, grid.RowDefinitions.Count);
        Assert.True(grid.RowDefinitions[1].Height.IsAuto);
        Assert.Equal(2.0, grid.RowDefinitions[2].Height.Value);
    }

    [StaFact]
    public void Columns_WithMin_SetsTheColumnsMinWidth()
    {
        var grid = new GridEx();

        grid.Columns = "150,*[Min=240],260";

        Assert.Equal(3, grid.ColumnDefinitions.Count);
        Assert.True(grid.ColumnDefinitions[1].Width.IsStar);
        Assert.Equal(1.0, grid.ColumnDefinitions[1].Width.Value);
        Assert.Equal(240.0, grid.ColumnDefinitions[1].MinWidth);
        Assert.Equal(0.0, grid.ColumnDefinitions[0].MinWidth);
        Assert.Equal(0.0, grid.ColumnDefinitions[2].MinWidth);
        Assert.Equal(260.0, grid.ColumnDefinitions[2].Width.Value);
    }

    [StaFact]
    public void Columns_WithMax_SetsTheColumnsMaxWidth()
    {
        var grid = new GridEx();

        grid.Columns = "*[Max=600],Auto";

        Assert.Equal(600.0, grid.ColumnDefinitions[0].MaxWidth);
        Assert.True(double.IsPositiveInfinity(grid.ColumnDefinitions[1].MaxWidth));
    }

    [StaFact]
    public void Rows_WithMinAndMax_SetsTheRowsMinAndMaxHeight()
    {
        var grid = new GridEx();

        grid.Rows = "Auto,*[Min=100; Max=400]";

        Assert.Equal(2, grid.RowDefinitions.Count);
        Assert.True(grid.RowDefinitions[1].Height.IsStar);
        Assert.Equal(100.0, grid.RowDefinitions[1].MinHeight);
        Assert.Equal(400.0, grid.RowDefinitions[1].MaxHeight);
        Assert.Equal(0.0, grid.RowDefinitions[0].MinHeight);
    }

    [StaFact]
    public void Columns_WithSharedSizeGroup_SetsTheGroup()
    {
        var grid = new GridEx();

        grid.Columns = "Auto[SharedSizeGroup=Keys],*";

        Assert.True(grid.ColumnDefinitions[0].Width.IsAuto);
        Assert.Equal("Keys", grid.ColumnDefinitions[0].SharedSizeGroup);
        Assert.Null(grid.ColumnDefinitions[1].SharedSizeGroup);
    }

    [StaFact]
    public void Columns_WithSeveralOptionsAndSpaces_ReadsThemAll()
    {
        var grid = new GridEx();

        grid.Columns = " Auto [ Min = 22 ; SharedSizeGroup = IconColumn ] , 13, *, 30, Auto[SharedSizeGroup=GestureColumn], 20";

        Assert.Equal(6, grid.ColumnDefinitions.Count);
        Assert.True(grid.ColumnDefinitions[0].Width.IsAuto);
        Assert.Equal(22.0, grid.ColumnDefinitions[0].MinWidth);
        Assert.Equal("IconColumn", grid.ColumnDefinitions[0].SharedSizeGroup);
        Assert.Equal(13.0, grid.ColumnDefinitions[1].Width.Value);
        Assert.Equal("GestureColumn", grid.ColumnDefinitions[4].SharedSizeGroup);
        Assert.Equal(20.0, grid.ColumnDefinitions[5].Width.Value);
    }

    [StaFact]
    public void Columns_WithAUnitOnMin_ConvertsIt()
    {
        var grid = new GridEx();

        grid.Columns = "*[Min=1in]";

        Assert.Equal(96.0, grid.ColumnDefinitions[0].MinWidth, precision: 6);
    }

    [StaFact]
    public void Columns_WithDecimalMin_IsParsedInvariantOfTheCurrentCulture()
    {
        RunWithCulture("da-DK", () =>
        {
            var grid = new GridEx();

            grid.Columns = "*[Min=240.5]";

            Assert.Equal(240.5, grid.ColumnDefinitions[0].MinWidth);
        });
    }

    [StaFact]
    public void Columns_WithOptionNamesInAnyCase_ReadsThem()
    {
        var grid = new GridEx();

        grid.Columns = "*[min=240; MAX=480; sharedsizegroup=Value]";

        Assert.Equal(240.0, grid.ColumnDefinitions[0].MinWidth);
        Assert.Equal(480.0, grid.ColumnDefinitions[0].MaxWidth);
        Assert.Equal("Value", grid.ColumnDefinitions[0].SharedSizeGroup);
    }

    [StaTheory]
    [InlineData("*[Foo=1]")]
    [InlineData("*[Min=abc]")]
    [InlineData("*[Min=Auto]")]
    [InlineData("*[Min=-5]")]
    [InlineData("*[SharedSizeGroup=1bad]")]
    [InlineData("*[SharedSizeGroup=]")]
    [InlineData("*[Min]")]
    public void Columns_WithABadOption_KeepsTheSizeAndLeavesTheOptionOut(
        string columns)
    {
        using var trace = TraceCapture.Start();
        var grid = new GridEx();

        grid.Columns = columns;

        Assert.Single(grid.ColumnDefinitions);
        Assert.True(grid.ColumnDefinitions[0].Width.IsStar);
        Assert.Null(grid.ColumnDefinitions[0].SharedSizeGroup);
        Assert.Equal(0.0, grid.ColumnDefinitions[0].MinWidth);
        Assert.Contains(trace.Messages, x => x.Contains(nameof(GridEx), StringComparison.Ordinal));
    }

    [StaFact]
    public void Columns_WithoutTheClosingBracket_ReadsTheOptionsAndTraces()
    {
        using var trace = TraceCapture.Start();
        var grid = new GridEx();

        grid.Columns = "*[Min=240,Auto";

        Assert.Equal(2, grid.ColumnDefinitions.Count);
        Assert.Equal(240.0, grid.ColumnDefinitions[0].MinWidth);
        Assert.True(grid.ColumnDefinitions[1].Width.IsAuto);
        Assert.Contains(trace.Messages, x => x.Contains("no closing", StringComparison.Ordinal));
    }

    [StaFact]
    public void Columns_WithABadOptionNextToAGoodOne_KeepsTheGoodOne()
    {
        var grid = new GridEx();

        grid.Columns = "*[Foo=1; Min=240]";

        Assert.Equal(240.0, grid.ColumnDefinitions[0].MinWidth);
    }

    [StaFact]
    public void Columns_SetAgainWithoutOptions_DropsTheOldOptions()
    {
        var grid = new GridEx();
        grid.Columns = "*[Min=240; SharedSizeGroup=Keys]";

        grid.Columns = "*";

        Assert.Single(grid.ColumnDefinitions);
        Assert.Equal(0.0, grid.ColumnDefinitions[0].MinWidth);
        Assert.Null(grid.ColumnDefinitions[0].SharedSizeGroup);
    }

    [StaFact]
    public void Rows_WithoutOptions_KeepTheirDefaults()
    {
        var grid = new GridEx();

        grid.Rows = "Auto,*,2*,66";

        Assert.All(grid.RowDefinitions, row =>
        {
            Assert.Equal(0.0, row.MinHeight);
            Assert.True(double.IsPositiveInfinity(row.MaxHeight));
            Assert.Null(row.SharedSizeGroup);
        });
    }

    private static void RunWithCulture(
        string cultureName,
        Action action)
    {
        var previousCulture = CultureInfo.CurrentCulture;
        var previousUiCulture = CultureInfo.CurrentUICulture;

        try
        {
            CultureInfo.CurrentCulture = new CultureInfo(cultureName);
            CultureInfo.CurrentUICulture = new CultureInfo(cultureName);
            action();
        }
        finally
        {
            CultureInfo.CurrentCulture = previousCulture;
            CultureInfo.CurrentUICulture = previousUiCulture;
        }
    }
}