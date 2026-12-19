// ReSharper disable ConvertIfStatementToReturnStatement
namespace Atc.Wpf.Forms.PropertyEditing.Editors;

/// <summary>
/// Property editor for <see cref="DateTime"/>, <see cref="DateOnly"/> and <see cref="DateTimeOffset"/> values using
/// a DatePicker control. The picker changes the date only: the time of day, the <see cref="DateTime.Kind"/> and the
/// offset of the value are kept.
/// </summary>
public sealed class DateTimePropertyEditor : PropertyGridEditorBase
{
    /// <inheritdoc />
    public override IReadOnlyList<Type> SupportedTypes { get; } =
    [
        typeof(DateTime),
        typeof(DateOnly),
        typeof(DateTimeOffset),
    ];

    /// <inheritdoc />
    public override int Priority => 100;

    /// <inheritdoc />
    public override FrameworkElement CreateEditor(PropertyGridItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        var datePicker = new DatePicker
        {
            IsEnabled = !item.IsReadOnly,
            VerticalAlignment = VerticalAlignment.Center,
            VerticalContentAlignment = VerticalAlignment.Center,
        };

        return datePicker;
    }

    /// <inheritdoc />
    [SuppressMessage("Design", "MA0051:Method is too long", Justification = "OK.")]
    public override void BindToProperty(
        FrameworkElement editor,
        PropertyGridItem item)
    {
        ArgumentNullException.ThrowIfNull(editor);
        ArgumentNullException.ThrowIfNull(item);

        if (editor is not DatePicker datePicker)
        {
            return;
        }

        var isShowingValue = false;

        // Set initial value
        ShowValue();

        // Bind for two-way updates: the picker edits the date only, so the time of day, the kind and the offset
        // of the value are kept
        datePicker.SelectedDateChanged += (_, _) =>
        {
            if (isShowingValue)
            {
                return;
            }

            if (datePicker.SelectedDate is null)
            {
                if (IsNullable(item.PropertyType))
                {
                    item.Value = null;
                }
                else
                {
                    // A value type can't be empty: show its value again
                    ShowValue();
                }

                return;
            }

            var underlyingType = GetNonNullableType(item.PropertyType);
            var newValue = WithDate(item.Value, datePicker.SelectedDate.Value, underlyingType);
            if (!Equals(newValue, item.Value))
            {
                item.Value = newValue;
            }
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
            isShowingValue = true;

            try
            {
                datePicker.SelectedDate = ConvertToDateTime(item.Value);
            }
            finally
            {
                isShowingValue = false;
            }
        }
    }

    private static DateTime? ConvertToDateTime(object? value)
        => value switch
        {
            DateTime dt => dt,
            DateOnly d => d.ToDateTime(TimeOnly.MinValue),
            DateTimeOffset dto => dto.DateTime,
            _ => null,
        };

    /// <summary>
    /// Gives the value with the date picked: the time of day and the <see cref="DateTime.Kind"/> of a
    /// <see cref="DateTime"/>, and the time of day and the offset of a <see cref="DateTimeOffset"/>, are kept.
    /// </summary>
    private static object WithDate(
        object? currentValue,
        DateTime pickedDate,
        Type targetType)
    {
        var date = pickedDate.Date;

        if (targetType == typeof(DateOnly))
        {
            return DateOnly.FromDateTime(date);
        }

        if (targetType == typeof(DateTimeOffset))
        {
            return currentValue is DateTimeOffset current
                ? new DateTimeOffset(DateTime.SpecifyKind(date, DateTimeKind.Unspecified) + current.TimeOfDay, current.Offset)
                : new DateTimeOffset(DateTime.SpecifyKind(date, DateTimeKind.Unspecified), TimeZoneInfo.Local.GetUtcOffset(date));
        }

        return currentValue is DateTime currentDateTime
            ? DateTime.SpecifyKind(date + currentDateTime.TimeOfDay, currentDateTime.Kind)
            : date;
    }
}