namespace Atc.Wpf.Components.Layers;

/// <summary>
/// The single flags of a <see cref="FlagsAttribute"/> enum with their names, in the order of their values: the keys of
/// a <see cref="LayersPanel"/>'s switches for an owner that keeps what is on a layer as flags. A member that combines
/// flags, and a member that is no flag (zero), is no key of its own; of two names for one flag, the first is the key.
/// </summary>
internal static class LayerFlags
{
    /// <summary>
    /// Gets the single flags of an enum.
    /// </summary>
    /// <typeparam name="TEnum">The enum.</typeparam>
    /// <returns>The flags with their names and bits.</returns>
    public static IReadOnlyList<LayerFlag<TEnum>> Of<TEnum>()
        where TEnum : struct, Enum
        => Members<TEnum>.Flags;

    /// <summary>
    /// Gets the bits of an enum value.
    /// </summary>
    /// <typeparam name="TEnum">The enum.</typeparam>
    /// <param name="value">The value.</param>
    /// <returns>The bits, of the enum's own size.</returns>
    public static ulong BitsOf<TEnum>(TEnum value)
        where TEnum : struct, Enum
        => Unsafe.SizeOf<TEnum>() switch
        {
            1 => Unsafe.As<TEnum, byte>(ref value),
            2 => Unsafe.As<TEnum, ushort>(ref value),
            4 => Unsafe.As<TEnum, uint>(ref value),
            _ => Unsafe.As<TEnum, ulong>(ref value),
        };

    /// <summary>
    /// Gets the enum value of some bits.
    /// </summary>
    /// <typeparam name="TEnum">The enum.</typeparam>
    /// <param name="bits">The bits, of the enum's own size.</param>
    /// <returns>The value.</returns>
    public static TEnum ValueOf<TEnum>(ulong bits)
        where TEnum : struct, Enum
    {
        switch (Unsafe.SizeOf<TEnum>())
        {
            case 1:
                var oneByte = (byte)bits;
                return Unsafe.As<byte, TEnum>(ref oneByte);
            case 2:
                var twoBytes = (ushort)bits;
                return Unsafe.As<ushort, TEnum>(ref twoBytes);
            case 4:
                var fourBytes = (uint)bits;
                return Unsafe.As<uint, TEnum>(ref fourBytes);
            default:
                return Unsafe.As<ulong, TEnum>(ref bits);
        }
    }

    private static class Members<TEnum>
        where TEnum : struct, Enum
    {
        public static readonly IReadOnlyList<LayerFlag<TEnum>> Flags = Enum.GetNames<TEnum>()
            .Select(name => (Name: name, Value: Enum.Parse<TEnum>(name)))
            .Select(x => new LayerFlag<TEnum>(x.Value, x.Name, BitsOf(x.Value)))
            .Where(x => x.Bits != 0 && (x.Bits & (x.Bits - 1)) == 0)
            .DistinctBy(x => x.Bits)
            .OrderBy(x => x.Bits)
            .ToList();
    }
}

/// <summary>
/// A single flag of a <see cref="FlagsAttribute"/> enum.
/// </summary>
/// <typeparam name="TEnum">The enum.</typeparam>
/// <param name="Flag">The flag.</param>
/// <param name="Name">Its name: the key.</param>
/// <param name="Bits">Its bit.</param>
internal readonly record struct LayerFlag<TEnum>(
    TEnum Flag,
    string Name,
    ulong Bits)
    where TEnum : struct, Enum;