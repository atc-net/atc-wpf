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

    [StaFact]
    public void Every_resource_key_of_the_classic_look_exists_in_the_fluent_look()
    {
        using var classic = OffScreenHost.Show(new Border(), new OffScreenHostOptions { Look = AtcLook.Classic });
        using var fluent = OffScreenHost.Show(new Border(), new OffScreenHostOptions { Look = AtcLook.Fluent });

        // The whole window's resources: the Fluent look keeps some keys in its own dictionaries (Fluent/Sizes.xaml).
        var classicKeys = AllKeys(classic.Window.Resources);
        var fluentKeys = AllKeys(fluent.Window.Resources);

        var missing = classicKeys.Where(key => !fluentKeys.Contains(key)).Select(Name).ToList();
        Assert.True(missing.Count == 0, "Missing in the Fluent look: " + string.Join(", ", missing));
    }

    [StaTheory]
    [InlineData("BaseControls")]
    [InlineData("Dialogs")]
    public void Every_key_of_a_fluent_base_file_resolves_to_that_file(
        string folderName)
    {
        // The dialog parts too: the Fluent look of whatever merges Styles/Fluent/Controls.xaml (OffScreenHost) has them.
        using var fluent = OffScreenHost.Show(new Border(), new OffScreenHostOptions { Look = AtcLook.Fluent });
        var folder = RepositoryRoot.Combine("src/Atc.Wpf.Theming/Styles/Fluent/" + folderName);
        var files = System.IO.Directory.Exists(folder)
            ? System.IO.Directory.GetFiles(folder, "*.xaml")
            : [];
        var wrong = new List<string>();

        foreach (var name in files.Select(System.IO.Path.GetFileName))
        {
            var own = new ResourceDictionary
            {
                Source = new Uri($"pack://application:,,,/Atc.Wpf.Theming;component/Styles/Fluent/{folderName}/{name}", UriKind.Absolute),
            };

            foreach (var key in own.Keys)
            {
                // A Classic base file merged by a file not yet in the Fluent look must not hide the Fluent definition.
                var source = Owner(fluent.Window.Resources, key)?.Source?.OriginalString;
                if (source?.EndsWith($"/Styles/Fluent/{folderName}/{name}", StringComparison.OrdinalIgnoreCase) != true)
                {
                    wrong.Add($"{Name(key)} of {name} resolves to {source ?? "nothing"}");
                }
            }
        }

        Assert.NotEmpty(files);
        Assert.True(wrong.Count == 0, string.Join(Environment.NewLine, wrong));
    }

    [StaFact]
    public void The_fluent_look_merges_no_classic_base_file_but_the_window_buttons()
    {
        using var fluent = OffScreenHost.Show(new Border(), new OffScreenHostOptions { Look = AtcLook.Fluent });
        var classic = new List<string>();
        Collect(fluent.Window.Resources);

        // The window buttons stay Classic: the Fluent look has no base file of its own for them.
        Assert.True(classic.Count == 0, "Classic base files in the Fluent look: " + string.Join(", ", classic.Distinct(StringComparer.Ordinal)));

        void Collect(ResourceDictionary dictionary)
        {
            var source = dictionary.Source?.OriginalString;
            if (source is not null &&
                source.Contains("/Styles/BaseControls/", StringComparison.OrdinalIgnoreCase) &&
                !source.Contains("/Styles/Fluent/BaseControls/", StringComparison.OrdinalIgnoreCase) &&
                !source.EndsWith("/Styles/BaseControls/NiceWindowButtons.xaml", StringComparison.OrdinalIgnoreCase))
            {
                classic.Add(source);
            }

            foreach (var merged in dictionary.MergedDictionaries)
            {
                Collect(merged);
            }
        }
    }

    [Fact]
    public void Every_template_part_of_a_classic_base_style_is_in_its_fluent_style()
    {
        var classicFolder = RepositoryRoot.Combine("src/Atc.Wpf.Theming/Styles/BaseControls");
        var fluentFolder = RepositoryRoot.Combine("src/Atc.Wpf.Theming/Styles/Fluent/BaseControls");
        var fluentFiles = System.IO.Directory.Exists(fluentFolder)
            ? System.IO.Directory.GetFiles(fluentFolder, "*.xaml")
            : [];

        foreach (var fluentFile in fluentFiles)
        {
            var classicFile = System.IO.Path.Combine(classicFolder, System.IO.Path.GetFileName(fluentFile));
            Assert.True(System.IO.File.Exists(classicFile), $"{fluentFile} has no Classic file of the same name");

            var fluentParts = PartNames(fluentFile);
            var missing = PartNames(classicFile).Where(part => !fluentParts.Contains(part)).ToList();
            Assert.True(missing.Count == 0, $"{System.IO.Path.GetFileName(fluentFile)} lacks the template parts " + string.Join(", ", missing));
        }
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

    [StaTheory]
    [InlineData(AtcLook.Classic, "Light")]
    [InlineData(AtcLook.Classic, "Dark")]
    [InlineData(AtcLook.Fluent, "Light")]
    [InlineData(AtcLook.Fluent, "Dark")]
    [InlineData(AtcLook.Fluent, "HighContrast")]
    public void The_dialog_gallery_shows_without_binding_errors(
        AtcLook look,
        string baseColor)
    {
        using var capture = BindingTraceCapture.Start();
        var isHighContrast = baseColor == "HighContrast";

        using var host = OffScreenHost.Show(
            FluentGallery.CreateDialogs(look),
            new OffScreenHostOptions { Look = look, ThemeBaseColor = isHighContrast ? "Light" : baseColor });

        if (isHighContrast)
        {
            UseHighContrast(host);
        }

        FluentGallery.Save(host, $"Dialogs.{look}.{baseColor}");

        Assert.True(capture.Events.Count == 0, string.Join(Environment.NewLine, capture.Events.Select(e => e.Message)));
    }

    [StaFact]
    public void The_fluent_dialog_gallery_shows_right_to_left_without_binding_errors()
    {
        using var capture = BindingTraceCapture.Start();

        using var host = OffScreenHost.Show(
            FluentGallery.CreateDialogs(AtcLook.Fluent),
            new OffScreenHostOptions { Look = AtcLook.Fluent, FlowDirection = FlowDirection.RightToLeft });

        FluentGallery.Save(host, "Dialogs.Fluent.Light.RightToLeft");

        Assert.True(capture.Events.Count == 0, string.Join(Environment.NewLine, capture.Events.Select(e => e.Message)));
    }

    [StaTheory]
    [InlineData(AtcLook.Classic, "Light")]
    [InlineData(AtcLook.Fluent, "Light")]
    [InlineData(AtcLook.Fluent, "Dark")]
    public void A_nice_dialog_box_shows_off_screen_without_binding_errors(
        AtcLook look,
        string baseColor)
    {
        using var capture = BindingTraceCapture.Start();

        // A window of its own, with the look's dictionary in its resources as an app has it in its own.
        var resources = new ResourceDictionary();
        resources.MergedDictionaries.Add(new ResourceDictionary { Source = AtcLooks.GetThemingDictionary(look) });
        resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri($"pack://application:,,,/Atc.Wpf.Theming;component/Styles/Themes/{baseColor}.Blue.xaml", UriKind.Absolute) });

        var dialog = new NiceDialogBox
        {
            Title = "Delete",
            Width = 420,
            Height = 320,
            WindowStartupLocation = WindowStartupLocation.Manual,
            Left = -20000,
            Top = -20000,
            ShowActivated = false,
        };
        dialog.BeginInit();
        dialog.Resources = resources;
        dialog.Content = DialogContent(look);
        dialog.EndInit();

        try
        {
            dialog.Show();
            NiceWindowFactory.Pump();

            FluentGallery.SaveWindow(dialog, $"NiceDialogBox.{look}.{baseColor}");
        }
        finally
        {
            dialog.Close();
        }

        Assert.True(capture.Events.Count == 0, string.Join(Environment.NewLine, capture.Events.Select(e => e.Message)));
    }

    private static FrameworkElement DialogContent(AtcLook look)
    {
        // The body of the gallery's dialog box, without its frame: the window draws the background.
        var frame = (Border)FluentGallery.DialogBody(look);
        var body = (DockPanel)frame.Child;
        frame.Child = null;
        body.Width = double.NaN;
        return body;
    }

    private static void UseHighContrast(OffScreenHost host)
    {
        var theme = RuntimeThemeGenerator.Current.GenerateRuntimeLibraryTheme(
            "Light",
            Colors.Orange,
            isHighContrast: true,
            new AtcAppsLibraryThemeProvider(registerAtThemeManager: false));
        host.Window.Resources.MergedDictionaries.Add(theme!.Resources);
        host.Settle();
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

    /// <summary>
    /// The dictionary a lookup of <paramref name="key"/> in <paramref name="dictionary"/> takes it from, in WPF's
    /// order: the dictionary's own entries, then its merged dictionaries from the last to the first.
    /// </summary>
    private static ResourceDictionary? Owner(
        ResourceDictionary dictionary,
        object key)
    {
        if (dictionary.Keys.Cast<object>().Any(k => Equals(k, key)))
        {
            return dictionary;
        }

        for (var i = dictionary.MergedDictionaries.Count - 1; i >= 0; i--)
        {
            var owner = Owner(dictionary.MergedDictionaries[i], key);
            if (owner is not null)
            {
                return owner;
            }
        }

        return null;
    }

    /// <summary>
    /// Every key in <paramref name="resources"/> and the dictionaries merged into it.
    /// </summary>
    private static HashSet<object> AllKeys(ResourceDictionary resources)
    {
        var keys = new HashSet<object>();
        Collect(resources);
        return keys;

        void Collect(ResourceDictionary dictionary)
        {
            foreach (var key in dictionary.Keys)
            {
                keys.Add(key);
            }

            foreach (var merged in dictionary.MergedDictionaries)
            {
                Collect(merged);
            }
        }
    }

    /// <summary>
    /// The <c>PART_*</c> names in a XAML file, which code finds in a template by name.
    /// </summary>
    private static HashSet<string> PartNames(string file)
        => System.Text.RegularExpressions.Regex
            .Matches(System.IO.File.ReadAllText(file), "x:Name=\"(?<part>PART_[A-Za-z0-9_]+)\"", System.Text.RegularExpressions.RegexOptions.ExplicitCapture, TimeSpan.FromSeconds(5))
            .Select(match => match.Groups["part"].Value)
            .ToHashSet(StringComparer.Ordinal);

    private static Type? TargetType(object? resource)
        => resource is Style style ? style.TargetType : resource?.GetType();

    private static string Name(object key)
        => key is Type type ? "{x:Type " + type.Name + "}" : key.ToString() ?? string.Empty;
}