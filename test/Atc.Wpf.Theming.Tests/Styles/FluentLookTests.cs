namespace Atc.Wpf.Theming.Tests.Styles;

/// <summary>
/// The Fluent look has every style the Classic look has, and draws every standard control without binding errors in
/// Light, Dark, high contrast and right to left.
/// </summary>
public sealed class FluentLookTests
{
    public FluentLookTests()
    {
        _ = typeof(Atc.Wpf.MarkupExtensions.StaticResourceExtension).Assembly;
        RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);
    }

    [StaFact]
    public void Every_style_key_of_the_classic_look_exists_in_the_fluent_look()
    {
        using var classic = OffScreenHost.Show(new Border(), new OffScreenHostOptions { Look = AtcLook.Classic });
        using var fluent = OffScreenHost.Show(new Border(), new OffScreenHostOptions { Look = AtcLook.Fluent });

        var classicKeys = StyleKeys(classic.Window.Resources.MergedDictionaries[0]);
        var fluentKeys = StyleKeys(fluent.Window.Resources.MergedDictionaries[0]);

        Assert.NotEmpty(classicKeys);
        var missing = classicKeys.Where(key => !fluentKeys.Contains(key)).Select(Name).ToList();
        Assert.True(missing.Count == 0, "Missing in the Fluent look: " + string.Join(", ", missing));

        var otherTypes = classicKeys
            .Where(key => !Equals(TargetType(classic.Window.TryFindResource(key)), TargetType(fluent.Window.TryFindResource(key))))
            .Select(Name)
            .ToList();
        Assert.True(otherTypes.Count == 0, "Another target type in the Fluent look: " + string.Join(", ", otherTypes));
    }

    [StaTheory]
    [InlineData(AtcLook.Classic, "Light")]
    [InlineData(AtcLook.Classic, "Dark")]
    [InlineData(AtcLook.Fluent, "Light")]
    [InlineData(AtcLook.Fluent, "Dark")]
    [InlineData(AtcLook.Fluent, "HighContrast")]
    public void The_gallery_shows_without_binding_errors(
        AtcLook look,
        string baseColor)
    {
        using var capture = BindingTraceCapture.Start();
        var isHighContrast = baseColor == "HighContrast";

        using var host = OffScreenHost.Show(
            FluentGallery.Create(),
            new OffScreenHostOptions { Look = look, ThemeBaseColor = isHighContrast ? "Light" : baseColor });

        if (isHighContrast)
        {
            var theme = RuntimeThemeGenerator.Current.GenerateRuntimeLibraryTheme(
                "Light",
                Colors.Orange,
                isHighContrast: true,
                new AtcAppsLibraryThemeProvider(registerAtThemeManager: false));
            host.Window.Resources.MergedDictionaries.Add(theme!.Resources);
            host.Settle();
        }

        FluentGallery.Save(host, $"{look}.{baseColor}");

        Assert.True(capture.Events.Count == 0, string.Join(Environment.NewLine, capture.Events.Select(e => e.Message)));
    }

    [StaFact]
    public void The_fluent_gallery_shows_right_to_left_without_binding_errors()
    {
        using var capture = BindingTraceCapture.Start();

        using var host = OffScreenHost.Show(
            FluentGallery.Create(),
            new OffScreenHostOptions { Look = AtcLook.Fluent, FlowDirection = FlowDirection.RightToLeft });

        FluentGallery.Save(host, "Fluent.Light.RightToLeft");

        Assert.True(capture.Events.Count == 0, string.Join(Environment.NewLine, capture.Events.Select(e => e.Message)));
    }

    /// <summary>
    /// The <c>AtcApps.Styles.*</c> keys and the type keys of implicit styles in <paramref name="resources"/> and the
    /// dictionaries merged into it.
    /// </summary>
    private static HashSet<object> StyleKeys(ResourceDictionary resources)
    {
        var keys = new HashSet<object>();
        Collect(resources);
        return keys;

        void Collect(ResourceDictionary dictionary)
        {
            foreach (var key in dictionary.Keys)
            {
                if (key is Type || (key is string text && text.StartsWith("AtcApps.Styles.", StringComparison.Ordinal)))
                {
                    keys.Add(key);
                }
            }

            foreach (var merged in dictionary.MergedDictionaries)
            {
                Collect(merged);
            }
        }
    }

    private static Type? TargetType(object? resource)
        => resource is Style style ? style.TargetType : resource?.GetType();

    private static string Name(object key)
        => key is Type type ? "{x:Type " + type.Name + "}" : (string)key;
}