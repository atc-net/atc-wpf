namespace Atc.Wpf.UiTests;

/// <summary>
/// The theme and look a UI test run asks the sample app to start in: the environment variables
/// <see cref="ThemeVariable"/> and <see cref="LookVariable"/> of the test process, which <c>tool/Run-UiTests.ps1</c>
/// sets for each combination. The sample app reads the same variables (its <c>App.xaml</c> names them); without them
/// it starts in its own theme and look.
/// </summary>
internal sealed class SampleVariant
{
    /// <summary>
    /// The environment variable with the base theme: <c>Light</c> or <c>Dark</c>, any case.
    /// </summary>
    public const string ThemeVariable = "ATC_WPF_SAMPLE_THEME";

    /// <summary>
    /// The environment variable with the look: <c>Classic</c> or <c>Fluent</c>, any case.
    /// </summary>
    public const string LookVariable = "ATC_WPF_SAMPLE_LOOK";

    private static readonly string[] Themes = ["Light", "Dark"];
    private static readonly string[] Looks = ["Classic", "Fluent"];

    /// <summary>
    /// The cultures of the sample app's texts (the neutral one, Danish and German), for the theme's name in the theme
    /// selector.
    /// </summary>
    private static readonly string[] TextCultures = ["", "da-DK", "de-DE"];

    private SampleVariant(
        string? theme,
        string? look)
    {
        Theme = theme;
        Look = look;
    }

    /// <summary>
    /// Gets the variant asked of this test process.
    /// </summary>
    public static SampleVariant Current { get; } = FromEnvironment(Environment.GetEnvironmentVariable);

    /// <summary>
    /// Gets the base theme asked for, as set (trimmed); <see langword="null"/> when not set.
    /// </summary>
    public string? Theme { get; }

    /// <summary>
    /// Gets the look asked for, as set (trimmed); <see langword="null"/> when not set.
    /// </summary>
    public string? Look { get; }

    /// <summary>
    /// Gets a value indicating whether a theme or a look is asked for.
    /// </summary>
    public bool IsAsked
        => Theme is not null || Look is not null;

    /// <summary>
    /// Reads the variant from environment variables.
    /// </summary>
    /// <param name="getEnvironmentVariable">Reads an environment variable.</param>
    /// <returns>The variant.</returns>
    public static SampleVariant FromEnvironment(
        Func<string, string?> getEnvironmentVariable)
        => new(Read(getEnvironmentVariable, ThemeVariable), Read(getEnvironmentVariable, LookVariable));

    /// <summary>
    /// Gives the sample app the variables of this variant, and none that this variant does not ask for.
    /// </summary>
    /// <param name="startInfo">The start info of the sample app (it starts with this process's environment).</param>
    public void PassTo(ProcessStartInfo startInfo)
    {
        ArgumentNullException.ThrowIfNull(startInfo);

        Set(startInfo, ThemeVariable, Theme);
        Set(startInfo, LookVariable, Look);
    }

    /// <summary>
    /// Compares the theme and look the sample app shows with this variant.
    /// </summary>
    /// <param name="shown">What the app's explorer shows.</param>
    /// <returns><see langword="null"/> when the app shows this variant (or none is asked); otherwise what differs.</returns>
    public string? FindMismatch(SampleShownVariant shown)
    {
        ArgumentNullException.ThrowIfNull(shown);

        if (!IsAsked)
        {
            return null;
        }

        var problems = new List<string>();

        if (Theme is not null && !Themes.Contains(Theme, StringComparer.OrdinalIgnoreCase))
        {
            problems.Add($"{ThemeVariable} is '{Theme}', not Light or Dark");
        }
        else if (Theme is not null)
        {
            var themeText = shown.ReadThemeText();
            if (themeText is null || !ThemeNames(Theme).Contains(themeText, StringComparer.OrdinalIgnoreCase))
            {
                problems.Add($"the theme selector shows '{themeText ?? "nothing"}' instead of {Theme}");
            }
        }

        if (Look is not null && !Looks.Contains(Look, StringComparer.OrdinalIgnoreCase))
        {
            problems.Add($"{LookVariable} is '{Look}', not Classic or Fluent");
        }
        else if (Look is not null)
        {
            var isFluent = shown.ReadIsFluentLook();
            var shownLook = isFluent switch
            {
                true => "Fluent",
                false => "Classic",
                null => null,
            };

            if (!string.Equals(shownLook, Look, StringComparison.OrdinalIgnoreCase))
            {
                problems.Add($"the 'Fluent look' check box shows the {shownLook ?? "unknown"} look instead of {Look}");
            }
        }

        return problems.Count == 0
            ? null
            : $"The sample app was asked for {this} ({ThemeVariable}={Theme ?? "(not set)"}, {LookVariable}={Look ?? "(not set)"}), but {string.Join("; ", problems)}.";
    }

    /// <summary>
    /// Names the variant, e.g. <c>Dark, Fluent</c>.
    /// </summary>
    /// <returns>The name.</returns>
    public override string ToString()
        => (Theme, Look) switch
        {
            (null, null) => "the app's own theme and look",
            (_, null) => $"{Theme}, the app's own look",
            (null, _) => $"the app's own theme, {Look}",
            _ => $"{Theme}, {Look}",
        };

    /// <summary>
    /// Gets the names the theme selector gives a base theme, in each language of the sample app's texts, and the name
    /// it gives a theme without a text (<c>#Dark</c>).
    /// </summary>
    /// <param name="theme"><c>Light</c> or <c>Dark</c>, any case.</param>
    /// <returns>The names.</returns>
    internal static IReadOnlyList<string> ThemeNames(string theme)
    {
        var key = Themes.First(x => string.Equals(x, theme, StringComparison.OrdinalIgnoreCase));
        var names = new List<string> { "#" + key };

        foreach (var culture in TextCultures)
        {
            if (Atc.Wpf.Resources.ColorNames.ResourceManager.GetString(key, CultureInfo.GetCultureInfo(culture)) is { } name)
            {
                names.Add(name);
            }
        }

        return names;
    }

    private static string? Read(
        Func<string, string?> getEnvironmentVariable,
        string name)
    {
        var value = getEnvironmentVariable(name)?.Trim();
        return string.IsNullOrEmpty(value)
            ? null
            : value;
    }

    private static void Set(
        ProcessStartInfo startInfo,
        string name,
        string? value)
    {
        if (value is null)
        {
            startInfo.Environment.Remove(name);
        }
        else
        {
            startInfo.Environment[name] = value;
        }
    }
}