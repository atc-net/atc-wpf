namespace Atc.Wpf.Forms.PropertyEditing.Editors;

/// <summary>
/// Property editor for <see cref="TimeOnly"/> and <see cref="TimeSpan"/> values using a TextBox.
/// A <see cref="TimeOnly"/> is shown as <c>HH:mm:ss</c> and a <see cref="TimeSpan"/> as <c>[-][d.]hh:mm:ss</c>, both
/// with the fraction of a second when there is one. Only a text the user changed is written back, so tabbing through
/// keeps the value as it is; clearing the text of a nullable property sets it to <see langword="null"/>.
/// </summary>
public sealed class TimeOnlyPropertyEditor : PropertyGridEditorBase
{
    /// <inheritdoc />
    public override IReadOnlyList<Type> SupportedTypes { get; } = [typeof(TimeOnly), typeof(TimeSpan)];

    /// <inheritdoc />
    public override int Priority => 100;

    /// <inheritdoc />
    public override FrameworkElement CreateEditor(PropertyGridItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        var textBox = new TextBox
        {
            IsReadOnly = item.IsReadOnly,
            VerticalAlignment = VerticalAlignment.Center,
            VerticalContentAlignment = VerticalAlignment.Center,
        };

        return textBox;
    }

    /// <inheritdoc />
    public override void BindToProperty(
        FrameworkElement editor,
        PropertyGridItem item)
    {
        ArgumentNullException.ThrowIfNull(editor);
        ArgumentNullException.ThrowIfNull(item);

        if (editor is not TextBox textBox)
        {
            return;
        }

        // Set initial value
        var shownText = FormatTimeValue(item.Value);
        textBox.Text = shownText;

        // Bind for two-way updates: only a text the user changed is parsed and written back
        textBox.LostFocus += (_, _) =>
        {
            if (string.Equals(textBox.Text, shownText, StringComparison.Ordinal))
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox.Text) &&
                IsNullable(item.PropertyType))
            {
                item.Value = null;
                ShowValue();
                return;
            }

            var underlyingType = GetNonNullableType(item.PropertyType);
            var parsedValue = ParseTimeValue(textBox.Text, underlyingType);
            if (parsedValue is not null)
            {
                item.Value = parsedValue;
            }

            // Show the value as written, or the original value on a parse failure
            ShowValue();
        };

        // Subscribe to property changes
        SubscribeToItemChanges(
            editor,
            item,
            (_, e) =>
            {
                if (e.PropertyName == nameof(PropertyGridItem.Value))
                {
                    ShowValue();
                }
            });

        void ShowValue()
        {
            shownText = FormatTimeValue(item.Value);
            textBox.Text = shownText;
        }
    }

    private static string FormatTimeValue(object? value)
        => value switch
        {
            TimeOnly t => t.ToString("HH:mm:ss.FFFFFFF", CultureInfo.InvariantCulture),
            TimeSpan ts => ts.ToString("c", CultureInfo.InvariantCulture),
            _ => string.Empty,
        };

    private static object? ParseTimeValue(
        string text,
        Type targetType)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        text = text.Trim();

        if (targetType == typeof(TimeOnly))
        {
            if (TimeOnly.TryParse(text, CultureInfo.InvariantCulture, out var timeOnly))
            {
                return timeOnly;
            }
        }
        else if (targetType == typeof(TimeSpan) &&
                 TimeSpan.TryParse(text, CultureInfo.InvariantCulture, out var timeSpan))
        {
            return timeSpan;
        }

        return null;
    }
}