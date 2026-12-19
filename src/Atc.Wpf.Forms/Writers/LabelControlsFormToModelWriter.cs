namespace Atc.Wpf.Forms.Writers;

/// <summary>
/// Writes the values of a label controls form back into a model, using a JSON round-trip.
/// </summary>
public static class LabelControlsFormToModelWriter
{
    /// <summary>
    /// Returns a copy of the model updated with the form's current values.
    /// </summary>
    /// <typeparam name="T">The model type.</typeparam>
    /// <param name="instance">The model to start from.</param>
    /// <param name="labelControlsForm">The form to read values from.</param>
    /// <returns>A new model instance with the form values applied.</returns>
    public static T Update<T>(
        T instance,
        ILabelControlsForm labelControlsForm)
    {
        ArgumentNullException.ThrowIfNull(instance);
        ArgumentNullException.ThrowIfNull(labelControlsForm);

        return Update<T>(
            instance,
            labelControlsForm.GetKeyValues());
    }

    /// <summary>
    /// Returns a copy of the model updated with the given values, using default JSON options with converters for colors,
    /// brushes (also a property declared as <see cref="Brush"/>, which keeps a gradient the form leaves alone), cultures,
    /// files, directories, URIs, time zones and fonts (family, weight, style, stretch and text decorations), so the values
    /// of every Label control can be written.
    /// </summary>
    /// <typeparam name="T">The model type.</typeparam>
    /// <param name="instance">The model to start from.</param>
    /// <param name="keyValues">The values to apply, keyed by identifier; any group prefix before the first dot is ignored.</param>
    /// <returns>A new model instance with the values applied.</returns>
    public static T Update<T>(
        T instance,
        Dictionary<string, object> keyValues)
    {
        ArgumentNullException.ThrowIfNull(instance);
        ArgumentNullException.ThrowIfNull(keyValues);

        var serializerOptions = JsonSerializerOptionsFactory.Create();
        serializerOptions.PropertyNamingPolicy = null;
        serializerOptions.Converters.Add(new ColorToHexJsonConverter());
        serializerOptions.Converters.Add(new CultureInfoToNameJsonConverter());
        serializerOptions.Converters.Add(new DirectoryInfoToFullNameJsonConverter());
        serializerOptions.Converters.Add(new FileInfoToFullNameJsonConverter());
        serializerOptions.Converters.Add(new UriToAbsoluteUriJsonConverter());
        serializerOptions.Converters.Add(new SolidColorBrushToHexJsonConverter());
        serializerOptions.Converters.Add(new Internal.BrushJsonConverter());
        serializerOptions.Converters.Add(new TimeZoneInfoToIdJsonConverter());
        serializerOptions.Converters.Add(new InvariantStringJsonConverter<FontFamily>());
        serializerOptions.Converters.Add(new InvariantStringJsonConverter<FontWeight>());
        serializerOptions.Converters.Add(new InvariantStringJsonConverter<FontStyle>());
        serializerOptions.Converters.Add(new InvariantStringJsonConverter<FontStretch>());
        serializerOptions.Converters.Add(new TextDecorationCollectionJsonConverter());

        return Update(instance, keyValues, serializerOptions);
    }

    /// <summary>
    /// Returns a copy of the model updated with the given values, using a copy of the specified JSON options. A property
    /// whose getter throws is left out, with a trace warning, as the form leaves it out: the copy gets the value the form
    /// gives it, or else the value its type starts with.
    /// </summary>
    /// <typeparam name="T">The model type.</typeparam>
    /// <param name="instance">The model to start from.</param>
    /// <param name="keyValues">The values to apply, keyed by identifier; any group prefix before the first dot is ignored.</param>
    /// <param name="serializerOptions">The JSON options used to serialize and deserialize the model.</param>
    /// <returns>A new model instance with the values applied.</returns>
    public static T Update<T>(
        T instance,
        Dictionary<string, object> keyValues,
        JsonSerializerOptions serializerOptions)
    {
        ArgumentNullException.ThrowIfNull(instance);
        ArgumentNullException.ThrowIfNull(keyValues);
        ArgumentNullException.ThrowIfNull(serializerOptions);

        var (json, options) = FailingGetterJsonSerializer.Serialize(instance, serializerOptions);

        var dynamicJson = new DynamicJson(json);

        foreach (var item in keyValues)
        {
            var key = item.Key;
            var indexOfFirstDot = item.Key.IndexOf('.', StringComparison.Ordinal);
            if (indexOfFirstDot != -1)
            {
                key = key[(indexOfFirstDot + 1)..];
            }

            dynamicJson.SetValue(key, item.Value);
        }

        var newJson = dynamicJson.ToJson(options);
        return JsonSerializer.Deserialize<T>(newJson, options)!;
    }
}