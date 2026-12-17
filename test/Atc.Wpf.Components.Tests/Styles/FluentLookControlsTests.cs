namespace Atc.Wpf.Components.Tests.Styles;

/// <summary>
/// Atc's own controls take the base styles of the look in use (the text box inside a number box, the drop-down of a
/// selector), so every control of Atc.Wpf.Controls, Atc.Wpf.Forms and Atc.Wpf.Components is shown in the Fluent look,
/// where it must give no exception and no binding error that it does not give in the Classic look.
/// </summary>
public sealed class FluentLookControlsTests
{
    [StaFact]
    public void The_fluent_look_adds_no_binding_error_or_exception_to_any_atc_control()
    {
        var types = ControlTypes();
        Assert.True(types.Count > 50, $"Only {types.Count} control types were found");

        var added = new List<string>();

        foreach (var type in types)
        {
            var classic = Show(type, AtcLook.Classic);
            var fluent = Show(type, AtcLook.Fluent);

            added.AddRange(fluent.Where(message => !classic.Contains(message)).Select(message => $"{type.Name}: {message}"));
        }

        Assert.True(added.Count == 0, string.Join(Environment.NewLine, added));
    }

    /// <summary>
    /// The public controls with a parameterless constructor that can be made without an app around them.
    /// </summary>
    private static List<Type> ControlTypes()
        => new[]
            {
                typeof(Atc.Wpf.Controls.IAssemblyMarkerAtcWpfControls).Assembly,
                typeof(Atc.Wpf.Forms.IAssemblyMarkerAtcWpfForms).Assembly,
                typeof(Flyout).Assembly,
            }
            .SelectMany(assembly => assembly.GetExportedTypes())
            .Where(type => typeof(Control).IsAssignableFrom(type) &&
                           !type.IsAbstract &&
                           !type.ContainsGenericParameters &&
                           !typeof(Window).IsAssignableFrom(type) &&
                           !typeof(ToolTip).IsAssignableFrom(type) &&
                           !typeof(ContextMenu).IsAssignableFrom(type) &&
                           type.GetConstructor(Type.EmptyTypes) is not null)
            .Where(CanCreate)
            .OrderBy(type => type.FullName, StringComparer.Ordinal)
            .ToList();

    private static bool CanCreate(Type type)
    {
        try
        {
            _ = Activator.CreateInstance(type);
            return true;
        }
        catch (TargetInvocationException)
        {
            return false;
        }
    }

    /// <summary>
    /// Shows <paramref name="type"/> in <paramref name="look"/> in a window of its own and gives the binding errors
    /// and the exception, without the hash codes that differ from one object to the next.
    /// </summary>
    /// <remarks>
    /// Some templates find a style of another dictionary with a static resource, which an app has in its application
    /// resources but a test window may not; such a control fails in both looks alike.
    /// </remarks>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Any exception is a result to compare.")]
    private static HashSet<string> Show(
        Type type,
        AtcLook look)
    {
        using var capture = BindingTraceCapture.Start();
        var results = new HashSet<string>(StringComparer.Ordinal);

        try
        {
            var view = new Border { Width = 320, Height = 160, Child = (Control)Activator.CreateInstance(type)! };
            OffScreenHost.Show(view, new OffScreenHostOptions { Look = look }).Dispose();
        }
        catch (Exception ex)
        {
            results.Add("Exception: " + (ex.InnerException ?? ex).Message);
        }

        foreach (var e in capture.Events)
        {
            results.Add(System.Text.RegularExpressions.Regex.Replace(e.Message, "HashCode=-?[0-9]+", "HashCode=*", System.Text.RegularExpressions.RegexOptions.None, TimeSpan.FromSeconds(1)));
        }

        return results;
    }
}