namespace Atc.Wpf.Controls.Sample;

/// <summary>
/// The header of a category tab in the <see cref="SampleExplorer"/>: the category's name and its badge, in the font
/// and color the tab's template gives its header part, which a selected, hovered or disabled tab changes.
/// </summary>
/// <remarks>
/// The header is the tab's logical child, so it would inherit the tab's own font and color, not those of the
/// template's header part; it binds to that part instead. The bindings are made each time the header is put in a
/// template: a look switch gives the tab a new template, and a binding to an ancestor keeps the part it found first,
/// so the header would go on showing the old template's color, also after a later theme switch.
/// </remarks>
internal sealed class SampleCategoryTabHeader : Grid
{
    private static readonly (DependencyProperty Property, string Path)[] TemplateBindings =
    [
        (TextElement.FontFamilyProperty, nameof(Control.FontFamily)),
        (TextElement.FontSizeProperty, nameof(Control.FontSize)),
        (TextElement.FontWeightProperty, nameof(Control.FontWeight)),
        (TextElement.ForegroundProperty, "(TextElement.Foreground)"),
    ];

    /// <summary>
    /// Initializes a new instance of the <see cref="SampleCategoryTabHeader"/> class.
    /// </summary>
    /// <param name="header">The category's name.</param>
    /// <param name="badge">The badge after the name.</param>
    public SampleCategoryTabHeader(
        string header,
        Badge badge)
    {
        ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        var textBlock = new TextBlock { Text = header };
        SetColumn(textBlock, 0);
        SetColumn(badge, 1);
        Children.Add(textBlock);
        Children.Add(badge);
    }

    /// <inheritdoc />
    protected override void OnVisualParentChanged(DependencyObject oldParent)
    {
        base.OnVisualParentChanged(oldParent);

        foreach (var (property, path) in TemplateBindings)
        {
            if (VisualParent is null)
            {
                BindingOperations.ClearBinding(this, property);
                continue;
            }

            SetBinding(
                property,
                new Binding(path)
                {
                    RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor, typeof(ContentControlEx), 1),
                });
        }
    }
}