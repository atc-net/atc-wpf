namespace Atc.Wpf.MarkupExtensions;

/// <summary>
/// The list of an enum binding source in XAML, made again in the new language when
/// <see cref="Translation.CultureManager.UiCulture"/> changes.
/// </summary>
/// <remarks>
/// <para>
/// WPF seals a <see cref="Binding"/> once it is used, so the list given to <c>{Binding Source=...}</c> can't be
/// replaced through the binding, as the translating markup extensions replace their value on the target. A
/// <see cref="DataSourceProvider"/> as the source is followed by the binding engine instead: the binding shows
/// <see cref="DataSourceProvider.Data"/>, and takes up a new list when the data changes. A property or a style setter
/// gets a one-way binding to it.
/// </para>
/// <para>
/// The provider follows the language weakly: it lives as long as the binding that uses it. The list is made on the
/// provider's own thread, in <see cref="Translation.CultureManager.UiCulture"/>.
/// </para>
/// </remarks>
internal sealed class EnumBindingSourceProvider : DataSourceProvider
{
    private readonly Func<object> createList;
    private string? languageOfData;

    private EnumBindingSourceProvider(Func<object> createList)
    {
        this.createList = createList;

        // Made at once, so an extension without an enum type fails where it is written, as before.
        MakeList();

        Translation.CultureManager.UiCultureChanged += OnUiCultureChanged;
    }

    /// <summary>
    /// Gives the value of an enum binding source for its target: a provider for <c>{Binding Source=...}</c>, a binding
    /// to one for a property or a style setter, and the list itself where nothing can follow a language switch (code,
    /// or a property that is not a dependency property).
    /// </summary>
    /// <param name="extension">The markup extension, given back for a template that sets the property later.</param>
    /// <param name="serviceProvider">The XAML services; <see langword="null"/> in code.</param>
    /// <param name="createList">Makes the list in the current UI culture.</param>
    /// <returns>The value for the target.</returns>
    public static object ProvideValue(
        MarkupExtension extension,
        IServiceProvider? serviceProvider,
        Func<object> createList)
    {
        if (serviceProvider?.GetService(typeof(IProvideValueTarget)) is not IProvideValueTarget { TargetObject: { } targetObject } target)
        {
            return createList();
        }

        switch (targetObject)
        {
            case Binding when target.TargetProperty is PropertyInfo { Name: nameof(Binding.Source) }:
                return new EnumBindingSourceProvider(createList);

            case Setter when target.TargetProperty is PropertyInfo { Name: nameof(Setter.Value) }:
                return CreateBinding(createList);

            case DependencyObject when target.TargetProperty is DependencyProperty { ReadOnly: false }:
                return CreateBinding(createList).ProvideValue(serviceProvider);

            // A template sets the property when it is applied: asked again then, with the element as the target.
            case not DependencyObject when target.TargetProperty is DependencyProperty:
                return extension;

            default:
                return createList();
        }
    }

    /// <summary>
    /// Makes the list again when the language has changed since it was made. The binding engine asks for the data
    /// when it attaches the binding.
    /// </summary>
    protected override void BeginQuery()
    {
        if (!string.Equals(languageOfData, Translation.CultureManager.UiCulture.Name, StringComparison.Ordinal))
        {
            MakeList();
        }
    }

    private static Binding CreateBinding(Func<object> createList)
        => new()
        {
            Source = new EnumBindingSourceProvider(createList),
            Mode = BindingMode.OneWay,
        };

    private static object InUiCulture(
        CultureInfo culture,
        Func<object> create)
    {
        // The [LocalizedDescription] texts and the "please select" item are read in the thread's UI culture, which
        // can differ from the app's language on this thread or in this async flow.
        var previous = CultureInfo.CurrentUICulture;
        if (previous.Equals(culture))
        {
            return create();
        }

        CultureInfo.CurrentUICulture = culture;

        try
        {
            return create();
        }
        finally
        {
            CultureInfo.CurrentUICulture = previous;
        }
    }

    private void MakeList()
    {
        var culture = Translation.CultureManager.UiCulture;
        var list = InUiCulture(culture, createList);
        languageOfData = culture.Name;
        OnQueryFinished(list);
    }

    private void OnUiCultureChanged(
        object? sender,
        Translation.UiCultureEventArgs e)
    {
        var dispatcher = Dispatcher;
        if (dispatcher.CheckAccess())
        {
            BeginQuery();
            return;
        }

        if (!dispatcher.HasShutdownStarted)
        {
            _ = dispatcher.BeginInvoke(BeginQuery);
        }
    }
}