namespace Atc.Wpf.Controls.Buttons;

/// <summary>The built-in icon pairs of <see cref="IconToggleButton"/>, one per <see cref="IconToggleKind"/>; labels translated (en, da-DK, de-DE).</summary>
public static class IconTogglePresets
{
    /// <summary>Gets the <see cref="IconToggleKind.Lock"/> pair.</summary>
    public static IconTogglePreset Lock { get; } = new(
        IconToggleIcons.LockClosed, IconToggleIcons.LockOpen, () => Resources.Miscellaneous.IconToggleLocked, () => Resources.Miscellaneous.IconToggleUnlocked, IconToggleIcons.LockedBrush, IconToggleIcons.UnlockedBrush);

    /// <summary>Gets the <see cref="IconToggleKind.Visibility"/> pair.</summary>
    public static IconTogglePreset Visibility { get; } = new(
        IconToggleIcons.EyeOpen, IconToggleIcons.EyeClosed, () => Resources.Miscellaneous.IconToggleVisible, () => Resources.Miscellaneous.IconToggleHidden, IconToggleIcons.OnBrush, IconToggleIcons.OffBrush);

    /// <summary>Gets the <see cref="IconToggleKind.Number"/> pair.</summary>
    public static IconTogglePreset Number { get; } = new(
        IconToggleIcons.NumberOn, IconToggleIcons.NumberOff, () => Resources.Miscellaneous.IconToggleNumbersShown, () => Resources.Miscellaneous.IconToggleNumbersHidden, IconToggleIcons.OnBrush, IconToggleIcons.OffBrush);

    /// <summary>Gets the <see cref="IconToggleKind.Text"/> pair.</summary>
    public static IconTogglePreset Text { get; } = new(
        IconToggleIcons.TextOn, IconToggleIcons.TextOff, () => Resources.Miscellaneous.IconToggleLabelsShown, () => Resources.Miscellaneous.IconToggleLabelsHidden, IconToggleIcons.OnBrush, IconToggleIcons.OffBrush);

    /// <summary>Gets the <see cref="IconToggleKind.Pin"/> pair.</summary>
    public static IconTogglePreset Pin { get; } = new(
        IconToggleIcons.PinOn, IconToggleIcons.PinOff, () => Resources.Miscellaneous.IconTogglePinned, () => Resources.Miscellaneous.IconToggleUnpinned, IconToggleIcons.OnBrush, IconToggleIcons.OffBrush);

    /// <summary>Gets the <see cref="IconToggleKind.Favorite"/> pair.</summary>
    public static IconTogglePreset Favorite { get; } = new(
        IconToggleIcons.StarFilled, IconToggleIcons.StarOutline, () => Resources.Miscellaneous.IconToggleFavorite, () => Resources.Miscellaneous.IconToggleNotFavorite, IconToggleIcons.AmberBrush, IconToggleIcons.OffBrush, isOnIconFilled: true);

    /// <summary>Gets the <see cref="IconToggleKind.Sound"/> pair.</summary>
    public static IconTogglePreset Sound { get; } = new(
        IconToggleIcons.SoundOn, IconToggleIcons.SoundOff, () => Resources.Miscellaneous.IconToggleSoundOn, () => Resources.Miscellaneous.IconToggleMuted, IconToggleIcons.OnBrush, IconToggleIcons.OffBrush);

    /// <summary>Gets the <see cref="IconToggleKind.Power"/> pair.</summary>
    public static IconTogglePreset Power { get; } = new(
        IconToggleIcons.PowerOn, IconToggleIcons.PowerOff, () => Resources.Miscellaneous.IconTogglePowerOn, () => Resources.Miscellaneous.IconTogglePowerOff, IconToggleIcons.GoodBrush, IconToggleIcons.OffBrush);

    /// <summary>Gets the <see cref="IconToggleKind.Link"/> pair.</summary>
    public static IconTogglePreset Link { get; } = new(
        IconToggleIcons.LinkOn, IconToggleIcons.LinkOff, () => Resources.Miscellaneous.IconToggleLinked, () => Resources.Miscellaneous.IconToggleUnlinked, IconToggleIcons.OnBrush, IconToggleIcons.OffBrush);

    /// <summary>Gets the <see cref="IconToggleKind.Snap"/> pair.</summary>
    public static IconTogglePreset Snap { get; } = new(
        IconToggleIcons.SnapOn, IconToggleIcons.SnapOff, () => Resources.Miscellaneous.IconToggleSnapOn, () => Resources.Miscellaneous.IconToggleSnapOff, IconToggleIcons.OnBrush, IconToggleIcons.OffBrush);

    /// <summary>Gets the <see cref="IconToggleKind.Grid"/> pair.</summary>
    public static IconTogglePreset Grid { get; } = new(
        IconToggleIcons.GridOn, IconToggleIcons.GridOff, () => Resources.Miscellaneous.IconToggleGridOn, () => Resources.Miscellaneous.IconToggleGridOff, IconToggleIcons.OnBrush, IconToggleIcons.OffBrush);

    /// <summary>Gets the <see cref="IconToggleKind.Expand"/> pair.</summary>
    public static IconTogglePreset Expand { get; } = new(
        IconToggleIcons.ChevronDown, IconToggleIcons.ChevronRight, () => Resources.Miscellaneous.IconToggleExpanded, () => Resources.Miscellaneous.IconToggleCollapsed, IconToggleIcons.OnBrush, IconToggleIcons.OffBrush, isDirectional: true);

    /// <summary>Gets the <see cref="IconToggleKind.Notification"/> pair.</summary>
    public static IconTogglePreset Notification { get; } = new(
        IconToggleIcons.BellOn, IconToggleIcons.BellOff, () => Resources.Miscellaneous.IconToggleNotificationsOn, () => Resources.Miscellaneous.IconToggleNotificationsOff, IconToggleIcons.OnBrush, IconToggleIcons.OffBrush);

    /// <summary>Gets the <see cref="IconToggleKind.Connection"/> pair.</summary>
    public static IconTogglePreset Connection { get; } = new(
        IconToggleIcons.PlugIn, IconToggleIcons.PlugOut, () => Resources.Miscellaneous.IconToggleConnected, () => Resources.Miscellaneous.IconToggleDisconnected, IconToggleIcons.GoodBrush, IconToggleIcons.BadBrush);

    /// <summary>Gets the <see cref="IconToggleKind.Play"/> pair.</summary>
    public static IconTogglePreset Play { get; } = new(
        IconToggleIcons.PlayOn, IconToggleIcons.Pause, () => Resources.Miscellaneous.IconTogglePlaying, () => Resources.Miscellaneous.IconTogglePaused, IconToggleIcons.OnBrush, IconToggleIcons.OffBrush);

    /// <summary>Gets the <see cref="IconToggleKind.Filter"/> pair.</summary>
    public static IconTogglePreset Filter { get; } = new(
        IconToggleIcons.FilterOn, IconToggleIcons.FilterOff, () => Resources.Miscellaneous.IconToggleFilterOn, () => Resources.Miscellaneous.IconToggleFilterOff, IconToggleIcons.OnBrush, IconToggleIcons.OffBrush);

    /// <summary>Gets the <see cref="IconToggleKind.Edit"/> pair.</summary>
    public static IconTogglePreset Edit { get; } = new(
        IconToggleIcons.EditOn, IconToggleIcons.EditOff, () => Resources.Miscellaneous.IconToggleEditing, () => Resources.Miscellaneous.IconToggleReadOnly, IconToggleIcons.OnBrush, IconToggleIcons.OffBrush);

    /// <summary>Gets the <see cref="IconToggleKind.AutoScroll"/> pair.</summary>
    public static IconTogglePreset AutoScroll { get; } = new(
        IconToggleIcons.AutoScrollOn, IconToggleIcons.AutoScrollOff, () => Resources.Miscellaneous.IconToggleAutoScrollOn, () => Resources.Miscellaneous.IconToggleAutoScrollOff, IconToggleIcons.OnBrush, IconToggleIcons.OffBrush);

    /// <summary>Gets the <see cref="IconToggleKind.Theme"/> pair.</summary>
    public static IconTogglePreset Theme { get; } = new(
        IconToggleIcons.Moon, IconToggleIcons.Sun, () => Resources.Miscellaneous.IconToggleDarkTheme, () => Resources.Miscellaneous.IconToggleLightTheme, IconToggleIcons.OnBrush, IconToggleIcons.AmberBrush);

    /// <summary>Gets the <see cref="IconToggleKind.DayNight"/> pair.</summary>
    public static IconTogglePreset DayNight { get; } = new(
        IconToggleIcons.Sun, IconToggleIcons.Moon, () => Resources.Miscellaneous.IconToggleDay, () => Resources.Miscellaneous.IconToggleNight, IconToggleIcons.AmberBrush, IconToggleIcons.OnBrush);

    /// <summary>Gets the <see cref="IconToggleKind.Measure"/> pair.</summary>
    public static IconTogglePreset Measure { get; } = new(
        IconToggleIcons.MeasureOn, IconToggleIcons.MeasureOff, () => Resources.Miscellaneous.IconToggleMeasureOn, () => Resources.Miscellaneous.IconToggleMeasureOff, IconToggleIcons.OnBrush, IconToggleIcons.OffBrush);

    /// <summary>Gets the <see cref="IconToggleKind.Ruler"/> pair.</summary>
    public static IconTogglePreset Ruler { get; } = new(
        IconToggleIcons.RulersOn, IconToggleIcons.RulersOff, () => Resources.Miscellaneous.IconToggleRulersOn, () => Resources.Miscellaneous.IconToggleRulersOff, IconToggleIcons.OnBrush, IconToggleIcons.OffBrush);

    /// <summary>Gets the <see cref="IconToggleKind.ViewMode"/> pair.</summary>
    public static IconTogglePreset ViewMode { get; } = new(
        IconToggleIcons.Cube, IconToggleIcons.Square, () => Resources.Miscellaneous.IconToggleView3D, () => Resources.Miscellaneous.IconToggleView2D, IconToggleIcons.OnBrush, IconToggleIcons.OnBrush);

    /// <summary>Gets the <see cref="IconToggleKind.Direction"/> pair.</summary>
    public static IconTogglePreset Direction { get; } = new(
        IconToggleIcons.ArrowRight, IconToggleIcons.ArrowLeft, () => Resources.Miscellaneous.IconToggleForward, () => Resources.Miscellaneous.IconToggleReverse, IconToggleIcons.OnBrush, IconToggleIcons.OnBrush, isDirectional: true);

    /// <summary>Gets the <see cref="IconToggleKind.Light"/> pair.</summary>
    public static IconTogglePreset Light { get; } = new(
        IconToggleIcons.LampOn, IconToggleIcons.LampOff, () => Resources.Miscellaneous.IconToggleLightsOn, () => Resources.Miscellaneous.IconToggleLightsOff, IconToggleIcons.AmberBrush, IconToggleIcons.OffBrush);

    /// <summary>Gets the <see cref="IconToggleKind.Invert"/> pair.</summary>
    public static IconTogglePreset Invert { get; } = new(
        IconToggleIcons.ArrowsOpposite, IconToggleIcons.ArrowSingle, () => Resources.Miscellaneous.IconToggleInverted, () => Resources.Miscellaneous.IconToggleNormal, IconToggleIcons.AmberBrush, IconToggleIcons.OffBrush);

    /// <summary>Gets the <see cref="IconToggleKind.Simulator"/> pair.</summary>
    public static IconTogglePreset Simulator { get; } = new(
        IconToggleIcons.Flask, IconToggleIcons.Chip, () => Resources.Miscellaneous.IconToggleSimulated, () => Resources.Miscellaneous.IconToggleRealHardware, IconToggleIcons.AmberBrush, IconToggleIcons.OnBrush);

    /// <summary>Gets the <see cref="IconToggleKind.Live"/> pair.</summary>
    public static IconTogglePreset Live { get; } = new(
        IconToggleIcons.Broadcast, IconToggleIcons.BroadcastOff, () => Resources.Miscellaneous.IconToggleLive, () => Resources.Miscellaneous.IconToggleOffline, IconToggleIcons.BadBrush, IconToggleIcons.OffBrush);

    /// <summary>Gets the <see cref="IconToggleKind.Follow"/> pair.</summary>
    public static IconTogglePreset Follow { get; } = new(
        IconToggleIcons.CrosshairOn, IconToggleIcons.CrosshairOff, () => Resources.Miscellaneous.IconToggleFollowing, () => Resources.Miscellaneous.IconToggleFreeView, IconToggleIcons.OnBrush, IconToggleIcons.OffBrush);

    /// <summary>Gets the <see cref="IconToggleKind.Record"/> pair.</summary>
    public static IconTogglePreset Record { get; } = new(
        IconToggleIcons.Dot, IconToggleIcons.DotOutline, () => Resources.Miscellaneous.IconToggleRecording, () => Resources.Miscellaneous.IconToggleNotRecording, IconToggleIcons.BadBrush, IconToggleIcons.OffBrush, isOnIconFilled: true);

    /// <summary>Gets the <see cref="IconToggleKind.Clock"/> pair.</summary>
    public static IconTogglePreset Clock { get; } = new(
        IconToggleIcons.ClockAnalog, IconToggleIcons.ClockDigital, () => Resources.Miscellaneous.IconToggleAnalog, () => Resources.Miscellaneous.IconToggleDigital, IconToggleIcons.OnBrush, IconToggleIcons.OnBrush);

    /// <summary>Gets the <see cref="IconToggleKind.SidePanel"/> pair.</summary>
    public static IconTogglePreset SidePanel { get; } = new(
        IconToggleIcons.ChevronsLeft, IconToggleIcons.ChevronsRight, () => Resources.Miscellaneous.IconToggleSidePanelExpanded, () => Resources.Miscellaneous.IconToggleSidePanelCollapsed, IconToggleIcons.OnBrush, IconToggleIcons.OffBrush, isDirectional: true);

    /// <summary>Gets the <see cref="IconToggleKind.ExpandAll"/> pair.</summary>
    public static IconTogglePreset ExpandAll { get; } = new(
        IconToggleIcons.ArrowsOut, IconToggleIcons.ArrowsIn, () => Resources.Miscellaneous.IconToggleAllExpanded, () => Resources.Miscellaneous.IconToggleAllCollapsed, IconToggleIcons.OnBrush, IconToggleIcons.OffBrush);

    /// <summary>Gets the pair of a kind; null for <see cref="IconToggleKind.Custom"/>.</summary>
    /// <param name="kind">The kind.</param>
    /// <returns>The pair, or null.</returns>
    public static IconTogglePreset? For(IconToggleKind kind)
        => kind switch
        {
            IconToggleKind.Lock => Lock,
            IconToggleKind.Visibility => Visibility,
            IconToggleKind.Number => Number,
            IconToggleKind.Text => Text,
            IconToggleKind.Pin => Pin,
            IconToggleKind.Favorite => Favorite,
            IconToggleKind.Sound => Sound,
            IconToggleKind.Power => Power,
            IconToggleKind.Link => Link,
            IconToggleKind.Snap => Snap,
            IconToggleKind.Grid => Grid,
            IconToggleKind.Expand => Expand,
            IconToggleKind.Notification => Notification,
            IconToggleKind.Connection => Connection,
            IconToggleKind.Play => Play,
            IconToggleKind.Filter => Filter,
            IconToggleKind.Edit => Edit,
            IconToggleKind.AutoScroll => AutoScroll,
            IconToggleKind.Theme => Theme,
            IconToggleKind.DayNight => DayNight,
            IconToggleKind.Measure => Measure,
            IconToggleKind.Ruler => Ruler,
            IconToggleKind.ViewMode => ViewMode,
            IconToggleKind.Direction => Direction,
            IconToggleKind.Light => Light,
            IconToggleKind.Invert => Invert,
            IconToggleKind.Simulator => Simulator,
            IconToggleKind.Live => Live,
            IconToggleKind.Follow => Follow,
            IconToggleKind.Record => Record,
            IconToggleKind.Clock => Clock,
            IconToggleKind.SidePanel => SidePanel,
            IconToggleKind.ExpandAll => ExpandAll,
            _ => null,
        };
}