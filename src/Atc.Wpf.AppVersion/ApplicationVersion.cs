namespace Atc.Wpf.AppVersion;

/// <summary>
/// A version of an application, compared the way Semantic Versioning orders versions.
/// </summary>
/// <remarks>
/// Parses the forms release tags and assembly versions use: an optional <c>v</c> prefix, one to four numeric
/// parts (<c>1</c>, <c>1.4</c>, <c>1.4.0</c>, <c>1.4.0.12</c>), an optional prerelease label (<c>1.4.0-beta.2</c>)
/// and optional build metadata (<c>1.4.0+abc123</c>), which is ignored. Numeric parts are compared as numbers
/// (<c>1.10.0</c> is newer than <c>1.9.0</c>), and a prerelease is older than its release
/// (<c>1.4.0-beta.2</c> is older than <c>1.4.0</c>).
/// </remarks>
[TypeConverter(typeof(ApplicationVersionTypeConverter))]
[SuppressMessage("Major Code Smell", "S4035:Classes implementing IEquatable<T> should be sealed", Justification = "A struct is sealed.")]
public readonly record struct ApplicationVersion :
    IComparable<ApplicationVersion>,
    IComparable
{
    private const int MaxNumericParts = 4;

    /// <summary>
    /// Initializes a new instance of the <see cref="ApplicationVersion"/> struct.
    /// </summary>
    /// <param name="major">The major version.</param>
    /// <param name="minor">The minor version.</param>
    /// <param name="patch">The patch version.</param>
    /// <param name="revision">The fourth, revision part; 0 when the version has three parts.</param>
    /// <param name="prerelease">The prerelease label without the leading dash, e.g. <c>beta.2</c>; <see langword="null"/> for a release.</param>
    /// <exception cref="ArgumentOutOfRangeException">A numeric part is negative.</exception>
    /// <exception cref="ArgumentException">The prerelease label is not made of dot-separated letters, digits and dashes.</exception>
    public ApplicationVersion(
        int major,
        int minor = 0,
        int patch = 0,
        int revision = 0,
        string? prerelease = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(major);
        ArgumentOutOfRangeException.ThrowIfNegative(minor);
        ArgumentOutOfRangeException.ThrowIfNegative(patch);
        ArgumentOutOfRangeException.ThrowIfNegative(revision);

        var label = string.IsNullOrWhiteSpace(prerelease)
            ? null
            : prerelease.Trim();

        if (label is not null && !IsValidPrerelease(label))
        {
            throw new ArgumentException("The prerelease label must be dot-separated letters, digits and dashes.", nameof(prerelease));
        }

        Major = major;
        Minor = minor;
        Patch = patch;
        Revision = revision;
        Prerelease = label;
    }

    /// <summary>
    /// Gets the version 0.0.0, used when an application has no version.
    /// </summary>
    public static ApplicationVersion Zero { get; } = new(0);

    /// <summary>
    /// Gets the major version.
    /// </summary>
    public int Major { get; }

    /// <summary>
    /// Gets the minor version.
    /// </summary>
    public int Minor { get; }

    /// <summary>
    /// Gets the patch version (the third part).
    /// </summary>
    public int Patch { get; }

    /// <summary>
    /// Gets the revision (the fourth part); 0 for a three-part version.
    /// </summary>
    public int Revision { get; }

    /// <summary>
    /// Gets the prerelease label without the leading dash, e.g. <c>beta.2</c>; <see langword="null"/> for a release.
    /// </summary>
    public string? Prerelease { get; }

    /// <summary>
    /// Gets a value indicating whether this is a prerelease version.
    /// </summary>
    public bool IsPrerelease => Prerelease is not null;

    /// <summary>
    /// Parses a version such as <c>v1.4.0</c>, <c>1.4.0.12</c> or <c>1.4.0-beta.2</c>.
    /// </summary>
    /// <param name="text">The text to parse.</param>
    /// <returns>The parsed version.</returns>
    /// <exception cref="FormatException">The text is not a version.</exception>
    public static ApplicationVersion Parse(string text)
        => TryParse(text, out var version)
            ? version
            : throw new FormatException($"'{text}' is not a version.");

    /// <summary>
    /// Tries to parse a version such as <c>v1.4.0</c>, <c>1.4.0.12</c> or <c>1.4.0-beta.2</c>.
    /// </summary>
    /// <param name="text">The text to parse.</param>
    /// <param name="version">The parsed version, or <see langword="default"/> when the text is not a version.</param>
    /// <returns><see langword="true"/> when the text is a version.</returns>
    public static bool TryParse(
        [NotNullWhen(true)] string? text,
        out ApplicationVersion version)
    {
        version = default;

        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        var span = text.AsSpan().Trim();
        if (span[0] is 'v' or 'V')
        {
            span = span[1..];
        }

        var plusIndex = span.IndexOf('+');
        if (plusIndex >= 0)
        {
            span = span[..plusIndex];
        }

        string? prerelease = null;
        var dashIndex = span.IndexOf('-');
        if (dashIndex >= 0)
        {
            prerelease = span[(dashIndex + 1)..].ToString();
            if (!IsValidPrerelease(prerelease))
            {
                return false;
            }

            span = span[..dashIndex];
        }

        Span<Range> ranges = stackalloc Range[MaxNumericParts + 1];
        var count = span.Split(ranges, '.');
        if (count is < 1 or > MaxNumericParts)
        {
            return false;
        }

        Span<int> parts = stackalloc int[MaxNumericParts];

        for (var i = 0; i < count; i++)
        {
            if (!int.TryParse(span[ranges[i]], NumberStyles.None, CultureInfo.InvariantCulture, out parts[i]))
            {
                return false;
            }
        }

        version = new ApplicationVersion(parts[0], parts[1], parts[2], parts[3], prerelease);
        return true;
    }

    /// <summary>
    /// Creates an application version from a <see cref="Version"/>; undefined parts become 0.
    /// </summary>
    /// <param name="version">The version.</param>
    /// <returns>The application version.</returns>
    public static ApplicationVersion FromVersion(Version version)
    {
        ArgumentNullException.ThrowIfNull(version);

        return new ApplicationVersion(
            version.Major,
            version.Minor,
            System.Math.Max(version.Build, 0),
            System.Math.Max(version.Revision, 0));
    }

    /// <summary>
    /// Determines whether one version is older than another.
    /// </summary>
    /// <param name="left">The first version.</param>
    /// <param name="right">The second version.</param>
    /// <returns><see langword="true"/> when <paramref name="left"/> is older.</returns>
    public static bool operator <(
        ApplicationVersion left,
        ApplicationVersion right)
        => left.CompareTo(right) < 0;

    /// <summary>
    /// Determines whether one version is older than or equal to another.
    /// </summary>
    /// <param name="left">The first version.</param>
    /// <param name="right">The second version.</param>
    /// <returns><see langword="true"/> when <paramref name="left"/> is older or equal.</returns>
    public static bool operator <=(
        ApplicationVersion left,
        ApplicationVersion right)
        => left.CompareTo(right) <= 0;

    /// <summary>
    /// Determines whether one version is newer than another.
    /// </summary>
    /// <param name="left">The first version.</param>
    /// <param name="right">The second version.</param>
    /// <returns><see langword="true"/> when <paramref name="left"/> is newer.</returns>
    public static bool operator >(
        ApplicationVersion left,
        ApplicationVersion right)
        => left.CompareTo(right) > 0;

    /// <summary>
    /// Determines whether one version is newer than or equal to another.
    /// </summary>
    /// <param name="left">The first version.</param>
    /// <param name="right">The second version.</param>
    /// <returns><see langword="true"/> when <paramref name="left"/> is newer or equal.</returns>
    public static bool operator >=(
        ApplicationVersion left,
        ApplicationVersion right)
        => left.CompareTo(right) >= 0;

    /// <inheritdoc />
    public int CompareTo(ApplicationVersion other)
    {
        var result = Major.CompareTo(other.Major);
        if (result != 0)
        {
            return result;
        }

        result = Minor.CompareTo(other.Minor);
        if (result != 0)
        {
            return result;
        }

        result = Patch.CompareTo(other.Patch);
        if (result != 0)
        {
            return result;
        }

        result = Revision.CompareTo(other.Revision);
        return result != 0
            ? result
            : ComparePrerelease(Prerelease, other.Prerelease);
    }

    /// <inheritdoc />
    public int CompareTo(object? obj)
        => obj switch
        {
            null => 1,
            ApplicationVersion other => CompareTo(other),
            _ => throw new ArgumentException($"Object must be of type {nameof(ApplicationVersion)}.", nameof(obj)),
        };

    /// <summary>
    /// Returns the version as text: three parts, a fourth when the revision is not 0, and the prerelease label,
    /// e.g. <c>1.4.0</c>, <c>1.4.0.12</c> or <c>1.4.0-beta.2</c>. There is no <c>v</c> prefix.
    /// </summary>
    /// <returns>The version as text.</returns>
    public override string ToString()
    {
        var text = Revision == 0
            ? string.Create(CultureInfo.InvariantCulture, $"{Major}.{Minor}.{Patch}")
            : string.Create(CultureInfo.InvariantCulture, $"{Major}.{Minor}.{Patch}.{Revision}");

        return Prerelease is null
            ? text
            : $"{text}-{Prerelease}";
    }

    private static bool IsValidPrerelease(string label)
    {
        if (label.Length == 0)
        {
            return false;
        }

        foreach (var identifier in label.Split('.'))
        {
            if (identifier.Length == 0)
            {
                return false;
            }

            foreach (var c in identifier)
            {
                if (!char.IsAsciiLetterOrDigit(c) && c != '-')
                {
                    return false;
                }
            }
        }

        return true;
    }

    private static int ComparePrerelease(
        string? left,
        string? right)
    {
        if (left is null)
        {
            return right is null ? 0 : 1;
        }

        if (right is null)
        {
            return -1;
        }

        var leftIdentifiers = left.Split('.');
        var rightIdentifiers = right.Split('.');
        var count = System.Math.Min(leftIdentifiers.Length, rightIdentifiers.Length);

        for (var i = 0; i < count; i++)
        {
            var result = CompareIdentifier(leftIdentifiers[i], rightIdentifiers[i]);
            if (result != 0)
            {
                return result;
            }
        }

        return leftIdentifiers.Length.CompareTo(rightIdentifiers.Length);
    }

    private static int CompareIdentifier(
        string left,
        string right)
    {
        var leftIsNumber = long.TryParse(left, NumberStyles.None, CultureInfo.InvariantCulture, out var leftNumber);
        var rightIsNumber = long.TryParse(right, NumberStyles.None, CultureInfo.InvariantCulture, out var rightNumber);

        return (leftIsNumber, rightIsNumber) switch
        {
            (true, true) => leftNumber.CompareTo(rightNumber),
            (true, false) => -1,
            (false, true) => 1,
            _ => string.CompareOrdinal(left, right),
        };
    }
}