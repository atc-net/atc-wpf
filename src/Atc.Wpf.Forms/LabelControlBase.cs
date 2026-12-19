namespace Atc.Wpf.Forms;

/// <summary>
/// Base class for labeled form controls, providing the label, layout, identifier and information-text settings.
/// </summary>
public partial class LabelControlBase : UserControl, ILabelControlBase
{
    private static readonly DependencyPropertyKey DataErrorTextPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(DataErrorText),
        typeof(string),
        typeof(LabelControlBase),
        new FrameworkPropertyMetadata(string.Empty));

    /// <summary>Identifies the <see cref="DataErrorText"/> property.</summary>
    public static readonly DependencyProperty DataErrorTextProperty = DataErrorTextPropertyKey.DependencyProperty;

    /// <summary>
    /// The view models the field's errors come from, listened to (weakly) while the field shows their errors.
    /// </summary>
    private readonly List<INotifyDataErrorInfo> errorSources = [];

    private ReadOnlyObservableCollection<ValidationError>? followedErrors;

    /// <summary>
    /// WPF's red frame, drawn around an element whose binding reports an error.
    /// </summary>
    private static readonly ControlTemplate? WpfErrorTemplate =
        Validation.ErrorTemplateProperty.DefaultMetadata.DefaultValue as ControlTemplate;

    static LabelControlBase()
    {
        // The field shows its bindings' errors in its own message row, so WPF's red frame around the whole control is
        // not drawn while the row is shown. With the row hidden (HideAreas) the frame is drawn, as the only sign of the
        // error (UpdateErrorTemplate). An application's own Validation.ErrorTemplate (a style, a local value or
        // {x:Null}) always wins.
        Validation.ErrorTemplateProperty.OverrideMetadata(
            typeof(LabelControlBase),
            new FrameworkPropertyMetadata(defaultValue: null));
    }

    /// <summary>
    /// Gets the first error message the control's bindings report: a bound view model's
    /// <see cref="INotifyDataErrorInfo"/> error, a binding validation rule, or a value WPF could not convert.
    /// Empty when there is none, or when the errors have no text.
    /// </summary>
    public string DataErrorText
    {
        get => (string)GetValue(DataErrorTextProperty);
        private set => SetValue(DataErrorTextPropertyKey, value);
    }

    /// <summary>
    /// Gets a value indicating whether a binding of the control reports an error (<see cref="Validation.GetHasError"/>),
    /// also one without text.
    /// </summary>
    protected bool HasDataErrors
        => Validation.GetHasError(this);

    /// <summary>
    /// Gets the identifier of the control: its <c>Name</c> or <c>Tag</c> when one is set, else the last part of
    /// <see cref="ModelPropertyPath"/> when that is set, else the <c>LabelText</c> in PascalCase.
    /// </summary>
    public string Identifier
    {
        get
        {
            var path = ModelPropertyPath;
            if (string.IsNullOrEmpty(Name) &&
                Tag is null &&
                !string.IsNullOrEmpty(path))
            {
                return path[(path.LastIndexOf('.') + 1)..];
            }

            return LabelText == Constants.DefaultLabelControlLabel
                ? LabelText
                : ControlHelper.GetIdentifier(this, LabelText.PascalCase(removeSeparators: true));
        }
    }

    [DependencyProperty]
    private string? groupIdentifier;

    /// <summary>
    /// The path, from the model's root, of the property this field reads and writes, such as <c>FirstName</c> or
    /// <c>Address.Street</c>. A form generated from a model sets it, so the field writes back to its property whatever
    /// its label says (in any language); empty for a field that is not tied to a property.
    /// </summary>
    [DependencyProperty(DefaultValue = "")]
    private string modelPropertyPath;

    /// <summary>
    /// The text a form shows as the heading of the group box this field is in; when it is empty, the heading is the
    /// <see cref="GroupIdentifier"/>. A form generated from a model sets it from the model's attributes, in the app's
    /// language.
    /// </summary>
    [DependencyProperty(DefaultValue = "")]
    private string groupHeader;

    [DependencyProperty]
    private Type? inputDataType;

    [DependencyProperty(DefaultValue = LabelControlHideAreasType.None)]
    private LabelControlHideAreasType hideAreas;

    [DependencyProperty(DefaultValue = Orientation.Horizontal)]
    private Orientation orientation;

    [DependencyProperty(DefaultValue = LabelPosition.Left)]
    private LabelPosition labelPosition;

    [DependencyProperty(DefaultValue = 120)]
    private int labelWidthNumber;

    [DependencyProperty(DefaultValue = SizeDefinitionType.Pixel)]
    private SizeDefinitionType labelWidthSizeDefinition;

    [DependencyProperty(DefaultValue = "")]
    private string labelText;

    [DependencyProperty(DefaultValue = 26d)]
    private double contentMinHeight;

    [DependencyProperty(DefaultValue = "")]
    private string informationText;

    [DependencyProperty(Flags = FrameworkPropertyMetadataOptions.AffectsMeasure)]
    private object? informationContent;

    [DependencyProperty(DefaultValue = nameof(Colors.DodgerBlue))]
    private Color informationColor;

    /// <summary>
    /// Gets the full identifier, which is the <see cref="Identifier"/> prefixed with the <c>GroupIdentifier</c> when one is set.
    /// </summary>
    /// <returns>The identifier, as <c>GroupIdentifier.Identifier</c> when a group identifier is set.</returns>
    public string GetFullIdentifier()
        => string.IsNullOrEmpty(GroupIdentifier)
            ? Identifier
            : $"{GroupIdentifier}.{Identifier}";

    /// <summary>
    /// Gets the texts this field takes from the attributes of the model property it was made from; null for a field that
    /// was not made from a property.
    /// </summary>
    internal ModelFieldTexts? ModelTexts { get; private set; }

    /// <summary>
    /// Gives the field the texts of the model property it was made from, applies them, and applies them again in the
    /// app's language each time it changes.
    /// </summary>
    internal void AttachModelTexts(ModelFieldTexts texts)
    {
        ArgumentNullException.ThrowIfNull(texts);

        var isFirst = ModelTexts is null;
        ModelTexts = texts;
        texts.Apply(this);

        if (isFirst)
        {
            // An instance handler: the event holds it weakly and calls it on this field's thread.
            CultureManager.UiCultureChanged += OnModelTextsUiCultureChanged;
        }
    }

    /// <summary>
    /// Applies the model texts again, after what they are read from has changed.
    /// </summary>
    internal void RefreshModelTexts()
        => ModelTexts?.Apply(this);

    /// <inheritdoc />
    protected override void OnPropertyChanged(
        DependencyPropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);

        if (e.Property == Validation.ErrorsProperty)
        {
            // WPF makes a new collection when the first error comes and clears the property when the last one goes.
            FollowErrors(e.NewValue as ReadOnlyObservableCollection<ValidationError>);
            UpdateDataErrorText();
            FollowErrorSources();
        }
        else if (e.Property == Validation.HasErrorProperty)
        {
            UpdateDataErrorText();
            FollowErrorSources();
        }
        else if (e.Property == HideAreasProperty)
        {
            UpdateErrorTemplate();
        }
    }

    /// <inheritdoc />
    protected override void OnContentChanged(
        object oldContent,
        object newContent)
    {
        base.OnContentChanged(oldContent, newContent);

        // A LabelContent that is the field's content is its message row. It also shows the field's bindings' errors,
        // so a field whose row shows only its ValidationText (an application's own field) shows them too.
        if (oldContent is LabelContent oldRow)
        {
            BindingOperations.ClearBinding(oldRow, LabelControl.FieldDataErrorTextProperty);
        }

        if (newContent is LabelContent row)
        {
            row.SetBinding(
                LabelControl.FieldDataErrorTextProperty,
                new Binding(nameof(DataErrorText)) { Source = this, Mode = BindingMode.OneWay });
        }
    }

    private void OnModelTextsUiCultureChanged(
        object? sender,
        UiCultureEventArgs e)
        => RefreshModelTexts();

    private void UpdateErrorTemplate()
    {
        // Only a template nobody gave is changed, and only as a current value: a template the application gives
        // (a style, a local value or {x:Null}), before or after, wins.
        if (DependencyPropertyHelper.GetValueSource(this, Validation.ErrorTemplateProperty).BaseValueSource
            != BaseValueSource.Default)
        {
            return;
        }

        SetCurrentValue(
            Validation.ErrorTemplateProperty,
            HideAreas.HasFlag(LabelControlHideAreasType.Validation) ? WpfErrorTemplate : null);
    }

    private void FollowErrors(
        ReadOnlyObservableCollection<ValidationError>? errors)
    {
        if (ReferenceEquals(followedErrors, errors))
        {
            return;
        }

        // Weak: with no errors the property holds WPF's one shared empty collection, which must not hold the control.
        if (followedErrors is not null)
        {
            CollectionChangedEventManager.RemoveHandler(followedErrors, OnErrorsCollectionChanged);
        }

        followedErrors = errors;

        if (followedErrors is not null)
        {
            CollectionChangedEventManager.AddHandler(followedErrors, OnErrorsCollectionChanged);
        }
    }

    private void OnErrorsCollectionChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
    {
        UpdateDataErrorText();
        FollowErrorSources();
    }

    /// <summary>
    /// Listens to the view models the field's errors come from. WPF's binding reads a view model's errors again only when
    /// its <see cref="INotifyDataErrorInfo.ErrorsChanged"/> names the bound property; a view model that clears its errors
    /// with an event that names none (as some validators do) would leave them shown, so the field reads them again
    /// itself (<see cref="ReadErrorsAgain"/>).
    /// </summary>
    private void FollowErrorSources()
    {
        var sources = new List<INotifyDataErrorInfo>();

        foreach (var binding in BindingsInError())
        {
            if (binding.ResolvedSource is INotifyDataErrorInfo source &&
                !sources.Exists(x => ReferenceEquals(x, source)))
            {
                sources.Add(source);
            }
        }

        // Weak: a view model outlives its views.
        foreach (var source in errorSources)
        {
            if (!sources.Exists(x => ReferenceEquals(x, source)))
            {
                ErrorsChangedEventManager.RemoveHandler(source, OnErrorSourceErrorsChanged);
            }
        }

        foreach (var source in sources)
        {
            if (!errorSources.Exists(x => ReferenceEquals(x, source)))
            {
                ErrorsChangedEventManager.AddHandler(source, OnErrorSourceErrorsChanged);
            }
        }

        errorSources.Clear();
        errorSources.AddRange(sources);
    }

    private List<BindingExpression> BindingsInError()
    {
        var bindings = new List<BindingExpression>();

        foreach (var error in Validation.GetErrors(this))
        {
            if (error.BindingInError is BindingExpression binding &&
                !bindings.Contains(binding))
            {
                bindings.Add(binding);
            }
        }

        return bindings;
    }

    private void OnErrorSourceErrorsChanged(
        object? sender,
        DataErrorsChangedEventArgs e)
    {
        // WPF reads the errors of the property an event names.
        if (sender is null ||
            !string.IsNullOrEmpty(e.PropertyName))
        {
            return;
        }

        // On the field's thread (the event may come from another), after WPF has handled the events raised before it.
        _ = Dispatcher.InvokeAsync(
            () => ReadErrorsAgain(sender),
            System.Windows.Threading.DispatcherPriority.DataBind);
    }

    /// <summary>
    /// Makes the field's bindings to <paramref name="source"/> that show its errors read them again:
    /// <see cref="BindingExpression.UpdateTarget"/> passes the view model's value to the field again, which reads them.
    /// A binding with an edit not written back yet, or with an error that is not the view model's (a value WPF could
    /// not convert, a validation rule's), is left alone, so what the user typed stays.
    /// </summary>
    private void ReadErrorsAgain(object source)
    {
        var errors = Validation.GetErrors(this).ToList();

        foreach (var binding in BindingsInError())
        {
            if (!ReferenceEquals(binding.ResolvedSource, source) ||
                binding.IsDirty ||
                errors.Exists(x => ReferenceEquals(x.BindingInError, binding) &&
                                   x.RuleInError is not (NotifyDataErrorValidationRule or DataErrorValidationRule)))
            {
                continue;
            }

            binding.UpdateTarget();
        }
    }

    private void UpdateDataErrorText()
    {
        var text = string.Empty;

        if (Validation.GetHasError(this))
        {
            foreach (var error in Validation.GetErrors(this))
            {
                var errorText = error.ErrorContent?.ToString();
                if (!string.IsNullOrEmpty(errorText))
                {
                    text = errorText;
                    break;
                }
            }
        }

        if (!string.Equals(DataErrorText, text, StringComparison.Ordinal))
        {
            DataErrorText = text;
        }
    }
}