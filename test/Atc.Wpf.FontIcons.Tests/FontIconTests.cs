namespace Atc.Wpf.FontIcons.Tests;

public sealed class FontIconTests
{
    public static TheoryData<Type> FontIconTypes => new()
    {
        typeof(FontAwesomeSolid),
        typeof(FontAwesomeRegular),
        typeof(FontAwesomeBrand),
        typeof(FontAwesomeSolid7),
        typeof(FontAwesomeRegular7),
        typeof(FontAwesomeBrand7),
        typeof(FontBootstrap),
        typeof(FontMaterialDesign),
        typeof(FontWeather),
        typeof(IcoFont),
    };

    [StaTheory]
    [MemberData(nameof(FontIconTypes))]
    public void FontFamily_ParentSetsAnInheritedFontFamilyLater_KeepsTheIconFont(
        Type iconType)
    {
        ArgumentNullException.ThrowIfNull(iconType);

        var icon = CreateIcon(iconType);
        var iconFont = icon.FontFamily;
        var parent = new StackPanel();
        parent.Children.Add(icon);

        parent.SetValue(TextElement.FontFamilyProperty, new FontFamily("Segoe UI"));
        parent.SetValue(Block.TextAlignmentProperty, TextAlignment.Right);

        Assert.Same(iconFont, icon.FontFamily);
        Assert.Equal(TextAlignment.Center, icon.TextAlignment);
    }

    [StaTheory]
    [MemberData(nameof(FontIconTypes))]
    public void FontFamily_IconAddedUnderAnInheritedFontFamily_UsesTheIconFont(
        Type iconType)
    {
        ArgumentNullException.ThrowIfNull(iconType);

        var parent = new StackPanel();
        parent.SetValue(TextElement.FontFamilyProperty, new FontFamily("Segoe UI"));
        var icon = CreateIcon(iconType);

        parent.Children.Add(icon);

        Assert.NotEqual("Segoe UI", icon.FontFamily.Source, StringComparer.Ordinal);
        Assert.Equal(TextAlignment.Center, icon.TextAlignment);
    }

    [StaTheory]
    [InlineData(typeof(FontAwesomeSolid7), 900)]
    [InlineData(typeof(FontAwesomeRegular7), 400)]
    public void FontWeight_FontAwesome7_KeepsTheWeightOfItsStyle(
        Type iconType,
        int expectedWeight)
    {
        ArgumentNullException.ThrowIfNull(iconType);

        var icon = CreateIcon(iconType);
        var parent = new StackPanel();
        parent.Children.Add(icon);

        parent.SetValue(TextElement.FontWeightProperty, FontWeights.Light);

        Assert.Equal(expectedWeight, icon.FontWeight.ToOpenTypeWeight());
    }

    [StaTheory]
    [MemberData(nameof(FontIconTypes))]
    public void TextAlignment_SetOnTheIcon_IsKept(Type iconType)
    {
        ArgumentNullException.ThrowIfNull(iconType);

        var icon = CreateIcon(iconType);
        var parent = new StackPanel();
        parent.Children.Add(icon);

        icon.TextAlignment = TextAlignment.Left;
        parent.SetValue(TextElement.FontFamilyProperty, new FontFamily("Segoe UI"));

        Assert.Equal(TextAlignment.Left, icon.TextAlignment);
        Assert.NotEqual("Segoe UI", icon.FontFamily.Source, StringComparer.Ordinal);
    }

    [StaFact]
    public void FontWeight_SetOnAFontAwesome7Icon_IsKept()
    {
        var icon = CreateIcon(typeof(FontAwesomeSolid7));

        icon.FontWeight = FontWeights.Normal;

        Assert.Equal(FontWeights.Normal, icon.FontWeight);
    }

    private static TextBlock CreateIcon(Type iconType)
    {
        var icon = (TextBlock)Activator.CreateInstance(iconType)!;
        var iconProperty = (DependencyProperty)iconType
            .GetField("IconProperty", BindingFlags.Public | BindingFlags.Static)!
            .GetValue(null)!;
        var firstIcon = Enum.GetValues(iconProperty.PropertyType).GetValue(1)!;
        icon.SetValue(iconProperty, firstIcon);
        return icon;
    }
}