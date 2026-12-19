namespace Atc.Wpf.Theming.Theming;

/// <content>
/// Switching the look of an application while it runs.
/// </content>
public static partial class AtcLooks
{
    /// <summary>
    /// Switches <paramref name="application"/> to <paramref name="look"/> while it runs: each Atc style dictionary of
    /// the other look that the application merges is replaced by the dictionary of <paramref name="look"/> in the same
    /// place of <see cref="GetStyleDictionaries"/>, at the same index of the same merged dictionaries.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The dictionaries are searched for in the application's resources and in the dictionaries merged into them, at
    /// any depth, as <see cref="GetLook"/> searches. A source is compared without <c>pack://application:,,,</c>, the
    /// leading slash and case. An Atc style dictionary is replaced as a whole; the dictionaries merged into it are not
    /// searched. A dictionary the application does not merge stays unmerged, and the parts of a dictionary merged one by
    /// one stay as they are. An application that merges none of the dictionaries of the other look is left as it is:
    /// one in <paramref name="look"/> already keeps the very dictionaries it has, and so does one with no Atc style
    /// dictionaries.
    /// </para>
    /// <para>
    /// The theme and accent in use (<see cref="ThemeManager"/>) are kept. A theme set with the theme manager is merged
    /// beside the Atc style dictionaries and stays. A theme merged inside a replaced dictionary goes with it, as the new
    /// dictionary brings the default theme, so the theme found before the switch is applied again. Then every loaded
    /// view that follows the look (<see cref="FollowLookProperty"/>) swaps its own dictionaries.
    /// </para>
    /// <para>
    /// A switch rebuilds the template of every control these dictionaries style, so a scrolled list starts at the top
    /// again. A style an app took from them in code, such as a style based on one of theirs, keeps the old look until it
    /// is made again.
    /// </para>
    /// <para>
    /// An open dialog box: a plain <see cref="Atc.Wpf.Theming.Themes.Dialogs.NiceDialogBox"/> follows the switch through
    /// its implicit style. A dialog box derived from it that took the Fluent dialog style when it was initialized refers
    /// to that style as a dynamic resource, so it follows a switch to the Classic look and back; one initialized in the
    /// Classic look takes the Fluent style only when it is made again. The button bar of Atc's dialog boxes
    /// (<c>DialogBoxButtonBar</c>) is not laid out again while it is open; it lays its buttons out in the new look the
    /// next time it loads.
    /// </para>
    /// </remarks>
    /// <param name="application">The application.</param>
    /// <param name="look">The look to switch to.</param>
    /// <exception cref="InvalidOperationException">The calling thread is not the application's.</exception>
    public static void Apply(
        Application application,
        AtcLook look)
    {
        ArgumentNullException.ThrowIfNull(application);
        application.VerifyAccess();

        var wanted = GetStyleDictionaries(look);
        var other = GetStyleDictionaries(look == AtcLook.Fluent ? AtcLook.Classic : AtcLook.Fluent);
        var theme = ThemeManager.Current.DetectTheme(application);

        if (ReplaceStyleDictionaries(application.Resources, other, wanted) == 0)
        {
            return;
        }

        if (theme is not null &&
            !string.Equals(ThemeManager.Current.DetectTheme(application)?.Name, theme.Name, StringComparison.Ordinal))
        {
            ThemeManager.Current.ChangeTheme(application, theme);
        }

        ApplyFollowLookToAll();
    }

    /// <summary>
    /// Replaces each dictionary of <paramref name="other"/> merged into <paramref name="resources"/>, at any depth, by
    /// the dictionary of <paramref name="wanted"/> at the same index, in its place.
    /// </summary>
    /// <returns>The number of dictionaries replaced.</returns>
    private static int ReplaceStyleDictionaries(
        ResourceDictionary resources,
        IReadOnlyList<Uri> other,
        IReadOnlyList<Uri> wanted)
    {
        var replaced = 0;
        var merged = resources.MergedDictionaries;

        for (var i = 0; i < merged.Count; i++)
        {
            var source = merged[i].Source;
            var index = IndexOfSource(other, source);

            if (index >= 0)
            {
                merged[i] = new ResourceDictionary { Source = wanted[index] };
                replaced++;
            }
            else if (IndexOfSource(wanted, source) < 0)
            {
                // Not one of Atc's style dictionaries: the app's own, which may merge them.
                replaced += ReplaceStyleDictionaries(merged[i], other, wanted);
            }
        }

        return replaced;
    }

    private static int IndexOfSource(
        IReadOnlyList<Uri> sources,
        Uri? source)
    {
        if (source is null)
        {
            return -1;
        }

        var text = NormalizeSource(source);

        for (var i = 0; i < sources.Count; i++)
        {
            if (string.Equals(NormalizeSource(sources[i]), text, StringComparison.OrdinalIgnoreCase))
            {
                return i;
            }
        }

        return -1;
    }

    /// <summary>
    /// The source without <c>pack://application:,,,</c> and the leading slash, as an app may write it in XAML.
    /// </summary>
    private static string NormalizeSource(Uri source)
    {
        var text = source.OriginalString;

        if (text.StartsWith(PackApplication, StringComparison.OrdinalIgnoreCase))
        {
            text = text[PackApplication.Length..];
        }

        return text.TrimStart('/');
    }
}