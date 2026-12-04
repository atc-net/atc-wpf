namespace Atc.Wpf.AppVersion.Tests;

public sealed class ApplicationVersionTests
{
    [Theory]
    [InlineData("1.4.0", 1, 4, 0, 0, null)]
    [InlineData("v1.4.0", 1, 4, 0, 0, null)]
    [InlineData("V2.0.0", 2, 0, 0, 0, null)]
    [InlineData("1.4.0.12", 1, 4, 0, 12, null)]
    [InlineData("1.4", 1, 4, 0, 0, null)]
    [InlineData("7", 7, 0, 0, 0, null)]
    [InlineData("1.4.0-beta.2", 1, 4, 0, 0, "beta.2")]
    [InlineData("1.4.0-rc-1", 1, 4, 0, 0, "rc-1")]
    [InlineData("1.4.0+abc123", 1, 4, 0, 0, null)]
    [InlineData("1.4.0-beta.2+abc123", 1, 4, 0, 0, "beta.2")]
    [InlineData("  v1.4.0  ", 1, 4, 0, 0, null)]
    public void TryParse_ReadsTheParts(
        string text,
        int major,
        int minor,
        int patch,
        int revision,
        string? prerelease)
    {
        // Act
        var parsed = ApplicationVersion.TryParse(text, out var version);

        // Assert
        parsed.Should().BeTrue();
        version.Major.Should().Be(major);
        version.Minor.Should().Be(minor);
        version.Patch.Should().Be(patch);
        version.Revision.Should().Be(revision);
        version.Prerelease.Should().Be(prerelease);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("v")]
    [InlineData("abc")]
    [InlineData("1.2.3.4.5")]
    [InlineData("1..2")]
    [InlineData("1.2.x")]
    [InlineData("1.2.3-")]
    [InlineData("1.2.3-beta..1")]
    [InlineData("1.2.3-beta_1")]
    [InlineData("-1.2.3")]
    [InlineData("atc-soft-log-viewer-v1.2.3")]
    public void TryParse_RejectsNonVersions(string? text)
        => ApplicationVersion.TryParse(text, out _).Should().BeFalse();

    [Theory]
    [InlineData("1.10.0", "1.9.0")]
    [InlineData("2.0.0", "1.99.99")]
    [InlineData("1.4.0", "1.4.0-beta.2")]
    [InlineData("1.4.0-beta.2", "1.4.0-beta.1")]
    [InlineData("1.4.0-beta.10", "1.4.0-beta.2")]
    [InlineData("1.4.0-beta", "1.4.0-alpha")]
    [InlineData("1.4.0-alpha.1", "1.4.0-alpha")]
    [InlineData("1.4.0-alpha.beta", "1.4.0-alpha.1")]
    [InlineData("1.4.0-rc.1", "1.4.0-beta.11")]
    [InlineData("1.4.0.1", "1.4.0")]
    [InlineData("1.4.1", "1.4.0.99")]
    [InlineData("v1.7.0", "1.6.0")]
    public void CompareTo_OrdersNewerAfterOlder(
        string newer,
        string older)
    {
        // Arrange
        var newerVersion = ApplicationVersion.Parse(newer);
        var olderVersion = ApplicationVersion.Parse(older);

        // Act & Assert
        newerVersion.CompareTo(olderVersion).Should().BePositive();
        olderVersion.CompareTo(newerVersion).Should().BeNegative();
        (newerVersion > olderVersion).Should().BeTrue();
        (olderVersion < newerVersion).Should().BeTrue();
        (newerVersion >= olderVersion).Should().BeTrue();
        (olderVersion <= newerVersion).Should().BeTrue();
    }

    [Theory]
    [InlineData("1.4.0", "v1.4.0")]
    [InlineData("1.4", "1.4.0")]
    [InlineData("1.4.0.0", "1.4.0")]
    [InlineData("1.4.0+abc", "1.4.0")]
    public void SameVersions_AreEqual(
        string left,
        string right)
    {
        // Arrange
        var leftVersion = ApplicationVersion.Parse(left);
        var rightVersion = ApplicationVersion.Parse(right);

        // Act & Assert
        leftVersion.Should().Be(rightVersion);
        leftVersion.CompareTo(rightVersion).Should().Be(0);
    }

    [Theory]
    [InlineData("v1.4.0", "1.4.0")]
    [InlineData("1.4.0.12", "1.4.0.12")]
    [InlineData("1.4.0.0", "1.4.0")]
    [InlineData("1.4.0-beta.2+sha", "1.4.0-beta.2")]
    public void ToString_WritesTheVersion(
        string text,
        string expected)
        => ApplicationVersion.Parse(text).ToString().Should().Be(expected);

    [Fact]
    public void FromVersion_FillsUndefinedPartsWithZero()
    {
        // Act
        var version = ApplicationVersion.FromVersion(new Version(1, 2));

        // Assert
        version.Should().Be(new ApplicationVersion(1, 2));
    }

    [Fact]
    public void Parse_ThrowsForNonVersions()
    {
        // Act
        var act = () => ApplicationVersion.Parse("not a version");

        // Assert
        act.Should().Throw<FormatException>();
    }

    [Fact]
    public void Constructor_RejectsAnInvalidPrerelease()
    {
        // Act
        var act = () => new ApplicationVersion(1, 0, 0, 0, "beta 1");

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void CompareTo_Object_HandlesNullAndOtherTypes()
    {
        // Arrange
        var version = new ApplicationVersion(1);

        // Act & Assert
        version.CompareTo((object?)null).Should().BePositive();
        version.CompareTo((object)new ApplicationVersion(1)).Should().Be(0);
        var act = () => version.CompareTo("1.0.0");
        act.Should().Throw<ArgumentException>();
    }
}