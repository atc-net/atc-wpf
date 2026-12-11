namespace Atc.Wpf.FontIcons;

// The dependency property that every image icon control declares in addition to IconTransformMembers.
// The Icon property is not here: its default value is the None member of the control's own icon enumeration.
[DependencyPropertyTemplate]
internal abstract class ImageIconMembers
{
    /// <summary>
    /// Gets or sets the foreground brush of the icon. Changing this property will cause the icon to be redrawn.
    /// </summary>
    [DependencyProperty(DefaultValueExpression = "Brushes.Black", PropertyChangedCallback = "OnIconPropertyChanged")]
#pragma warning disable CS8618 // A template field: the generator reads its attribute, nothing ever sets the field.
    private Brush foreground;
#pragma warning restore CS8618
}