namespace Atc.Wpf.Components.Layers;

/// <summary>
/// One layer as a <see cref="LayersPanel"/> shows it. The owner maps its own layers to this and back; the panel never
/// changes the owner's layers, it reports a changed copy (<see cref="LayersPanelViewModel.LayersChanged"/>).
/// </summary>
/// <remarks>
/// Two layers are equal when their values are: <see cref="SwitchesOn"/> and <see cref="HiddenContent"/> are compared as
/// sets of keys (<see langword="null"/> is the same as empty), so handing the panel the same layers in new sets changes
/// nothing.
/// </remarks>
/// <param name="Id">The owner's id of the layer; unique among the layers shown.</param>
/// <param name="Name">The name shown.</param>
/// <param name="IsShown">Whether the layer is shown.</param>
/// <param name="IsLocked">Whether the layer is locked. What that means for its content is the owner's; on the panel's row it freezes the parts in <see cref="LayersPanelViewModel.LockedParts"/>, nothing by default.</param>
/// <param name="Elevation">How high the layer lies, in the owner's unit (see <see cref="LayersPanelViewModel.FormatElevation"/>).</param>
/// <param name="SwitchesOn">The keys of the owner's switches (<see cref="LayersPanelViewModel.Switches"/>) that are on; <see langword="null"/> for none.</param>
/// <param name="HiddenContent">The keys of the content switches (<see cref="LayersPanelViewModel.ContentSwitches"/>) that are off: what on the layer is hidden even when the layer is shown; <see langword="null"/> for none.</param>
/// <param name="Tag">The owner's own object for the row, given to <see cref="LayersPanel.RowExtrasTemplate"/>; the panel never changes it.</param>
/// <param name="Color">The layer's color, shown with <see cref="LayersPanelViewModel.ShowColor"/>; <see langword="null"/> when the layer has no color of its own (see <see cref="LayersPanelViewModel.DefaultColor"/>).</param>
public sealed record LayersPanelLayer(
    string Id,
    string Name,
    bool IsShown = true,
    bool IsLocked = false,
    double Elevation = 0,
    IReadOnlySet<string>? SwitchesOn = null,
    IReadOnlySet<string>? HiddenContent = null,
    object? Tag = null,
    Color? Color = null)
{
    /// <summary>
    /// Gets a value indicating whether one of the owner's switches is on.
    /// </summary>
    /// <param name="key">The switch's key.</param>
    /// <returns><see langword="true"/> when <see cref="SwitchesOn"/> holds the key.</returns>
    public bool IsSwitchOn(string key)
        => SwitchesOn?.Contains(key) == true;

    /// <summary>
    /// Gets a value indicating whether a kind of content on the layer is shown.
    /// </summary>
    /// <param name="key">The content switch's key.</param>
    /// <returns><see langword="true"/> unless <see cref="HiddenContent"/> holds the key.</returns>
    public bool IsContentShown(string key)
        => HiddenContent?.Contains(key) != true;

    /// <inheritdoc />
    public bool Equals(LayersPanelLayer? other)
        => other is not null &&
           (ReferenceEquals(this, other) ||
            (string.Equals(Id, other.Id, StringComparison.Ordinal) &&
             string.Equals(Name, other.Name, StringComparison.Ordinal) &&
             IsShown == other.IsShown &&
             IsLocked == other.IsLocked &&
             EqualityComparer<double>.Default.Equals(Elevation, other.Elevation) &&
             SameKeys(SwitchesOn, other.SwitchesOn) &&
             SameKeys(HiddenContent, other.HiddenContent) &&
             Equals(Tag, other.Tag) &&
             Nullable.Equals(Color, other.Color)));

    /// <inheritdoc />
    public override int GetHashCode()
    {
        var hash = default(HashCode);
        hash.Add(Id, StringComparer.Ordinal);
        hash.Add(Name, StringComparer.Ordinal);
        hash.Add(IsShown);
        hash.Add(IsLocked);
        hash.Add(Elevation);
        hash.Add(SwitchesOn?.Count ?? 0);
        hash.Add(HiddenContent?.Count ?? 0);
        hash.Add(Tag);
        hash.Add(Color);
        return hash.ToHashCode();
    }

    /// <summary>
    /// Gets the keys of the flags set in a <see cref="FlagsAttribute"/> enum value, their names: for
    /// <see cref="HiddenContent"/> or <see cref="SwitchesOn"/> of an owner that keeps them as flags, with the switches
    /// from <see cref="LayerSwitch.FromFlags{TEnum}"/>. A member that combines flags gives each of its own.
    /// </summary>
    /// <typeparam name="TEnum">The flags enum.</typeparam>
    /// <param name="flags">The flags.</param>
    /// <returns>The keys, compared by ordinal; empty for no flags.</returns>
    public static IReadOnlySet<string> KeysOf<TEnum>(TEnum flags)
        where TEnum : struct, Enum
    {
        var bits = LayerFlags.BitsOf(flags);
        return LayerFlags.Of<TEnum>()
            .Where(x => (bits & x.Bits) != 0)
            .Select(x => x.Name)
            .ToHashSet(StringComparer.Ordinal);
    }

    /// <summary>
    /// Gets the flags of a <see cref="FlagsAttribute"/> enum that a set of keys names, the reverse of
    /// <see cref="KeysOf{TEnum}"/>: a key that names no single flag (another switch's) is left out.
    /// </summary>
    /// <typeparam name="TEnum">The flags enum.</typeparam>
    /// <param name="keys">The keys, such as <see cref="HiddenContent"/>; <see langword="null"/> for none.</param>
    /// <returns>The flags.</returns>
    public static TEnum FlagsOf<TEnum>(IReadOnlySet<string>? keys)
        where TEnum : struct, Enum
    {
        var bits = 0UL;

        if (keys is not null)
        {
            foreach (var flag in LayerFlags.Of<TEnum>())
            {
                if (keys.Contains(flag.Name))
                {
                    bits |= flag.Bits;
                }
            }
        }

        return LayerFlags.ValueOf<TEnum>(bits);
    }

    /// <summary>
    /// Gets a copy of a set of keys with one key put in or taken out.
    /// </summary>
    /// <param name="keys">The keys, or <see langword="null"/> for none.</param>
    /// <param name="key">The key.</param>
    /// <param name="isIn">Whether the key is in the copy.</param>
    /// <returns>The new set, compared by ordinal.</returns>
    internal static IReadOnlySet<string> With(
        IReadOnlySet<string>? keys,
        string key,
        bool isIn)
    {
        var copy = keys is null
            ? new HashSet<string>(StringComparer.Ordinal)
            : new HashSet<string>(keys, StringComparer.Ordinal);

        if (isIn)
        {
            copy.Add(key);
        }
        else
        {
            copy.Remove(key);
        }

        return copy;
    }

    private static bool SameKeys(
        IReadOnlySet<string>? a,
        IReadOnlySet<string>? b)
    {
        var countA = a?.Count ?? 0;
        var countB = b?.Count ?? 0;

        if (countA != countB)
        {
            return false;
        }

        return countA == 0 || a!.SetEquals(b!);
    }
}