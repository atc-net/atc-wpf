namespace Atc.Wpf.Controls.Buttons;

/// <summary>The built-in icon pairs of <see cref="IconToggleButton"/>, one per <see cref="IconToggleKind"/>; labels translated (en, da-DK, de-DE).</summary>
public static class IconTogglePresets
{
    /// <summary>Gets the <see cref="IconToggleKind.Lock"/> pair.</summary>
    public static IconTogglePreset Lock { get; } = new(
        ObjectIcons.LockClosed, ObjectIcons.LockOpen, () => Resources.IconLabels.ObjectLocked, () => Resources.IconLabels.ObjectUnlocked, IconBrushes.Locked, IconBrushes.Unlocked);

    /// <summary>Gets the <see cref="IconToggleKind.Visibility"/> pair.</summary>
    public static IconTogglePreset Visibility { get; } = new(
        ViewIcons.EyeOpen, ViewIcons.EyeClosed, () => Resources.IconLabels.ViewVisible, () => Resources.IconLabels.ViewHidden, IconBrushes.On, IconBrushes.Off);

    /// <summary>Gets the <see cref="IconToggleKind.Number"/> pair.</summary>
    public static IconTogglePreset Number { get; } = new(
        ViewIcons.Number, ViewIcons.NumberOff, () => Resources.IconLabels.ViewNumbersShown, () => Resources.IconLabels.ViewNumbersHidden, IconBrushes.On, IconBrushes.Off);

    /// <summary>Gets the <see cref="IconToggleKind.Text"/> pair.</summary>
    public static IconTogglePreset Text { get; } = new(
        ViewIcons.Tag, ViewIcons.TagOff, () => Resources.IconLabels.ViewLabelsShown, () => Resources.IconLabels.ViewLabelsHidden, IconBrushes.On, IconBrushes.Off);

    /// <summary>Gets the <see cref="IconToggleKind.Pin"/> pair.</summary>
    public static IconTogglePreset Pin { get; } = new(
        ObjectIcons.Pin, ObjectIcons.PinOff, () => Resources.IconLabels.ObjectPinned, () => Resources.IconLabels.ObjectUnpinned, IconBrushes.On, IconBrushes.Off);

    /// <summary>Gets the <see cref="IconToggleKind.Favorite"/> pair.</summary>
    public static IconTogglePreset Favorite { get; } = new(
        ObjectIcons.StarFilled, ObjectIcons.StarOutline, () => Resources.IconLabels.ObjectFavorite, () => Resources.IconLabels.ObjectNotFavorite, IconBrushes.Amber, IconBrushes.Off, isOnIconFilled: true);

    /// <summary>Gets the <see cref="IconToggleKind.Sound"/> pair.</summary>
    public static IconTogglePreset Sound { get; } = new(
        MediaIcons.SoundOn, MediaIcons.SoundOff, () => Resources.IconLabels.MediaSoundOn, () => Resources.IconLabels.MediaMuted, IconBrushes.On, IconBrushes.Off);

    /// <summary>Gets the <see cref="IconToggleKind.Power"/> pair.</summary>
    public static IconTogglePreset Power { get; } = new(
        ConnectivityIcons.Power, ConnectivityIcons.PowerOff, () => Resources.IconLabels.ConnectivityPowerOn, () => Resources.IconLabels.ConnectivityPowerOff, IconBrushes.Good, IconBrushes.Off);

    /// <summary>Gets the <see cref="IconToggleKind.Link"/> pair.</summary>
    public static IconTogglePreset Link { get; } = new(
        ConnectivityIcons.Link, ConnectivityIcons.LinkOff, () => Resources.IconLabels.ConnectivityLinked, () => Resources.IconLabels.ConnectivityUnlinked, IconBrushes.On, IconBrushes.Off);

    /// <summary>Gets the <see cref="IconToggleKind.Snap"/> pair.</summary>
    public static IconTogglePreset Snap { get; } = new(
        ViewIcons.Magnet, ViewIcons.MagnetOff, () => Resources.IconLabels.ViewSnapOn, () => Resources.IconLabels.ViewSnapOff, IconBrushes.On, IconBrushes.Off);

    /// <summary>Gets the <see cref="IconToggleKind.Grid"/> pair.</summary>
    public static IconTogglePreset Grid { get; } = new(
        ViewIcons.Grid, ViewIcons.GridOff, () => Resources.IconLabels.ViewGridOn, () => Resources.IconLabels.ViewGridOff, IconBrushes.On, IconBrushes.Off);

    /// <summary>Gets the <see cref="IconToggleKind.Expand"/> pair.</summary>
    public static IconTogglePreset Expand { get; } = new(
        NavigationIcons.ChevronDown, NavigationIcons.ChevronRight, () => Resources.IconLabels.NavigationExpanded, () => Resources.IconLabels.NavigationCollapsed, IconBrushes.On, IconBrushes.Off, isDirectional: true);

    /// <summary>Gets the <see cref="IconToggleKind.Notification"/> pair.</summary>
    public static IconTogglePreset Notification { get; } = new(
        ObjectIcons.Bell, ObjectIcons.BellOff, () => Resources.IconLabels.ObjectNotificationsOn, () => Resources.IconLabels.ObjectNotificationsOff, IconBrushes.On, IconBrushes.Off);

    /// <summary>Gets the <see cref="IconToggleKind.Connection"/> pair.</summary>
    public static IconTogglePreset Connection { get; } = new(
        ConnectivityIcons.PlugIn, ConnectivityIcons.PlugOut, () => Resources.IconLabels.ConnectivityConnected, () => Resources.IconLabels.ConnectivityDisconnected, IconBrushes.Good, IconBrushes.Bad);

    /// <summary>Gets the <see cref="IconToggleKind.Play"/> pair.</summary>
    public static IconTogglePreset Play { get; } = new(
        MediaIcons.Play, MediaIcons.Pause, () => Resources.IconLabels.MediaPlaying, () => Resources.IconLabels.MediaPaused, IconBrushes.On, IconBrushes.Off);

    /// <summary>Gets the <see cref="IconToggleKind.Filter"/> pair.</summary>
    public static IconTogglePreset Filter { get; } = new(
        ActionIcons.Filter, ActionIcons.FilterOff, () => Resources.IconLabels.ViewFilterOn, () => Resources.IconLabels.ViewFilterOff, IconBrushes.On, IconBrushes.Off);

    /// <summary>Gets the <see cref="IconToggleKind.Edit"/> pair.</summary>
    public static IconTogglePreset Edit { get; } = new(
        ActionIcons.Edit, ActionIcons.EditOff, () => Resources.IconLabels.ActionEditing, () => Resources.IconLabels.ActionReadOnly, IconBrushes.On, IconBrushes.Off);

    /// <summary>Gets the <see cref="IconToggleKind.AutoScroll"/> pair.</summary>
    public static IconTogglePreset AutoScroll { get; } = new(
        ViewIcons.AutoScroll, ViewIcons.AutoScrollOff, () => Resources.IconLabels.ViewAutoScrollOn, () => Resources.IconLabels.ViewAutoScrollOff, IconBrushes.On, IconBrushes.Off);

    /// <summary>Gets the <see cref="IconToggleKind.Theme"/> pair.</summary>
    public static IconTogglePreset Theme { get; } = new(
        WeatherIcons.Moon, WeatherIcons.Sun, () => Resources.IconLabels.WeatherDarkTheme, () => Resources.IconLabels.WeatherLightTheme, IconBrushes.On, IconBrushes.Amber);

    /// <summary>Gets the <see cref="IconToggleKind.DayNight"/> pair.</summary>
    public static IconTogglePreset DayNight { get; } = new(
        WeatherIcons.Sun, WeatherIcons.Moon, () => Resources.IconLabels.WeatherDay, () => Resources.IconLabels.WeatherNight, IconBrushes.Amber, IconBrushes.On);

    /// <summary>Gets the <see cref="IconToggleKind.Measure"/> pair.</summary>
    public static IconTogglePreset Measure { get; } = new(
        ViewIcons.Measure, ViewIcons.MeasureOff, () => Resources.IconLabels.ViewMeasureOn, () => Resources.IconLabels.ViewMeasureOff, IconBrushes.On, IconBrushes.Off);

    /// <summary>Gets the <see cref="IconToggleKind.Ruler"/> pair.</summary>
    public static IconTogglePreset Ruler { get; } = new(
        ViewIcons.Rulers, ViewIcons.RulersOff, () => Resources.IconLabels.ViewRulersOn, () => Resources.IconLabels.ViewRulersOff, IconBrushes.On, IconBrushes.Off);

    /// <summary>Gets the <see cref="IconToggleKind.ViewMode"/> pair.</summary>
    public static IconTogglePreset ViewMode { get; } = new(
        ObjectIcons.Cube, ObjectIcons.Square, () => Resources.IconLabels.ViewView3D, () => Resources.IconLabels.ViewView2D, IconBrushes.On, IconBrushes.On);

    /// <summary>Gets the <see cref="IconToggleKind.Direction"/> pair.</summary>
    public static IconTogglePreset Direction { get; } = new(
        NavigationIcons.ArrowRight, NavigationIcons.ArrowLeft, () => Resources.IconLabels.NavigationForward, () => Resources.IconLabels.NavigationReverse, IconBrushes.On, IconBrushes.On, isDirectional: true);

    /// <summary>Gets the <see cref="IconToggleKind.Light"/> pair.</summary>
    public static IconTogglePreset Light { get; } = new(
        ObjectIcons.Lamp, ObjectIcons.LampOff, () => Resources.IconLabels.ObjectLightsOn, () => Resources.IconLabels.ObjectLightsOff, IconBrushes.Amber, IconBrushes.Off);

    /// <summary>Gets the <see cref="IconToggleKind.Invert"/> pair.</summary>
    public static IconTogglePreset Invert { get; } = new(
        NavigationIcons.ArrowsOpposite, NavigationIcons.ArrowSingle, () => Resources.IconLabels.NavigationInverted, () => Resources.IconLabels.NavigationNormal, IconBrushes.Amber, IconBrushes.Off);

    /// <summary>Gets the <see cref="IconToggleKind.Simulator"/> pair.</summary>
    public static IconTogglePreset Simulator { get; } = new(
        ObjectIcons.Flask, ObjectIcons.Chip, () => Resources.IconLabels.ObjectSimulated, () => Resources.IconLabels.ObjectRealHardware, IconBrushes.Amber, IconBrushes.On);

    /// <summary>Gets the <see cref="IconToggleKind.Live"/> pair.</summary>
    public static IconTogglePreset Live { get; } = new(
        ConnectivityIcons.Broadcast, ConnectivityIcons.BroadcastOff, () => Resources.IconLabels.ConnectivityLive, () => Resources.IconLabels.ConnectivityOffline, IconBrushes.Bad, IconBrushes.Off);

    /// <summary>Gets the <see cref="IconToggleKind.Follow"/> pair.</summary>
    public static IconTogglePreset Follow { get; } = new(
        ViewIcons.Crosshair, ViewIcons.CrosshairOff, () => Resources.IconLabels.ViewFollowing, () => Resources.IconLabels.ViewFreeView, IconBrushes.On, IconBrushes.Off);

    /// <summary>Gets the <see cref="IconToggleKind.Record"/> pair.</summary>
    public static IconTogglePreset Record { get; } = new(
        MediaIcons.Record, MediaIcons.RecordOff, () => Resources.IconLabels.MediaRecording, () => Resources.IconLabels.MediaNotRecording, IconBrushes.Bad, IconBrushes.Off, isOnIconFilled: true);

    /// <summary>Gets the <see cref="IconToggleKind.Clock"/> pair.</summary>
    public static IconTogglePreset Clock { get; } = new(
        ObjectIcons.ClockAnalog, ObjectIcons.ClockDigital, () => Resources.IconLabels.ObjectAnalog, () => Resources.IconLabels.ObjectDigital, IconBrushes.On, IconBrushes.On);

    /// <summary>Gets the <see cref="IconToggleKind.SidePanel"/> pair.</summary>
    public static IconTogglePreset SidePanel { get; } = new(
        NavigationIcons.ChevronsLeft, NavigationIcons.ChevronsRight, () => Resources.IconLabels.NavigationSidePanelExpanded, () => Resources.IconLabels.NavigationSidePanelCollapsed, IconBrushes.On, IconBrushes.Off, isDirectional: true);

    /// <summary>Gets the <see cref="IconToggleKind.ExpandAll"/> pair.</summary>
    public static IconTogglePreset ExpandAll { get; } = new(
        NavigationIcons.ArrowsOut, NavigationIcons.ArrowsIn, () => Resources.IconLabels.NavigationAllExpanded, () => Resources.IconLabels.NavigationAllCollapsed, IconBrushes.On, IconBrushes.Off);

    /// <summary>Gets the <see cref="IconToggleKind.Regex"/> pair.</summary>
    public static IconTogglePreset Regex { get; } = new(
        TextIcons.Regex, TextIcons.RegexOff, () => Resources.IconLabels.TextRegexOn, () => Resources.IconLabels.TextRegexOff, IconBrushes.On, IconBrushes.Off);

    /// <summary>Gets the <see cref="IconToggleKind.Wrap"/> pair.</summary>
    public static IconTogglePreset Wrap { get; } = new(
        TextIcons.Wrap, TextIcons.WrapOff, () => Resources.IconLabels.TextWrapOn, () => Resources.IconLabels.TextWrapOff, IconBrushes.On, IconBrushes.Off);

    /// <summary>Gets the <see cref="IconToggleKind.Microphone"/> pair.</summary>
    public static IconTogglePreset Microphone { get; } = new(
        MediaIcons.Microphone, MediaIcons.MicrophoneOff, () => Resources.IconLabels.MediaMicrophoneOn, () => Resources.IconLabels.MediaMicrophoneOff, IconBrushes.Good, IconBrushes.Bad);

    /// <summary>Gets the <see cref="IconToggleKind.Camera"/> pair.</summary>
    public static IconTogglePreset Camera { get; } = new(
        MediaIcons.Camera, MediaIcons.CameraOff, () => Resources.IconLabels.MediaCameraOn, () => Resources.IconLabels.MediaCameraOff, IconBrushes.Good, IconBrushes.Off);

    /// <summary>Gets the <see cref="IconToggleKind.Video"/> pair.</summary>
    public static IconTogglePreset Video { get; } = new(
        MediaIcons.Video, MediaIcons.VideoOff, () => Resources.IconLabels.MediaVideoOn, () => Resources.IconLabels.MediaVideoOff, IconBrushes.Good, IconBrushes.Off);

    /// <summary>Gets the <see cref="IconToggleKind.Wifi"/> pair.</summary>
    public static IconTogglePreset Wifi { get; } = new(
        ConnectivityIcons.Wifi, ConnectivityIcons.WifiOff, () => Resources.IconLabels.ConnectivityWifiOn, () => Resources.IconLabels.ConnectivityWifiOff, IconBrushes.On, IconBrushes.Off);

    /// <summary>Gets the <see cref="IconToggleKind.Bluetooth"/> pair.</summary>
    public static IconTogglePreset Bluetooth { get; } = new(
        ConnectivityIcons.Bluetooth, ConnectivityIcons.BluetoothOff, () => Resources.IconLabels.ConnectivityBluetoothOn, () => Resources.IconLabels.ConnectivityBluetoothOff, IconBrushes.On, IconBrushes.Off);

    /// <summary>Gets the <see cref="IconToggleKind.Cloud"/> pair.</summary>
    public static IconTogglePreset Cloud { get; } = new(
        ConnectivityIcons.Cloud, ConnectivityIcons.CloudOff, () => Resources.IconLabels.ConnectivityCloudOn, () => Resources.IconLabels.ConnectivityCloudOff, IconBrushes.On, IconBrushes.Off);

    /// <summary>Gets the <see cref="IconToggleKind.Bookmark"/> pair.</summary>
    public static IconTogglePreset Bookmark { get; } = new(
        ActionIcons.BookmarkFilled, ActionIcons.Bookmark, () => Resources.IconLabels.ActionBookmarked, () => Resources.IconLabels.ActionNotBookmarked, IconBrushes.Amber, IconBrushes.Off, isOnIconFilled: true);

    /// <summary>Gets the <see cref="IconToggleKind.Like"/> pair.</summary>
    public static IconTogglePreset Like { get; } = new(
        StatusIcons.HeartFilled, StatusIcons.Heart, () => Resources.IconLabels.StatusLiked, () => Resources.IconLabels.StatusNotLiked, IconBrushes.Bad, IconBrushes.Off, isOnIconFilled: true);

    /// <summary>Gets the <see cref="IconToggleKind.Done"/> pair.</summary>
    public static IconTogglePreset Done { get; } = new(
        StatusIcons.CheckCircle, StatusIcons.Offline, () => Resources.IconLabels.StatusDone, () => Resources.IconLabels.StatusNotDone, IconBrushes.Good, IconBrushes.Off);

    /// <summary>Gets the <see cref="IconToggleKind.SortDirection"/> pair.</summary>
    public static IconTogglePreset SortDirection { get; } = new(
        NavigationIcons.ArrowUp, NavigationIcons.ArrowDown, () => Resources.IconLabels.NavigationAscending, () => Resources.IconLabels.NavigationDescending, IconBrushes.On, IconBrushes.On);

    /// <summary>Gets the <see cref="IconToggleKind.Online"/> pair.</summary>
    public static IconTogglePreset Online { get; } = new(
        StatusIcons.Online, StatusIcons.Offline, () => Resources.IconLabels.StatusOnline, () => Resources.IconLabels.StatusOffline, IconBrushes.Good, IconBrushes.Off);

    /// <summary>Gets the <see cref="IconToggleKind.Protection"/> pair.</summary>
    public static IconTogglePreset Protection { get; } = new(
        StatusIcons.Shield, SecurityIcons.ShieldOff, () => Resources.IconLabels.StatusProtected, () => Resources.IconLabels.StatusUnprotected, IconBrushes.Good, IconBrushes.Bad);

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
            IconToggleKind.Regex => Regex,
            IconToggleKind.Wrap => Wrap,
            IconToggleKind.Microphone => Microphone,
            IconToggleKind.Camera => Camera,
            IconToggleKind.Video => Video,
            IconToggleKind.Wifi => Wifi,
            IconToggleKind.Bluetooth => Bluetooth,
            IconToggleKind.Cloud => Cloud,
            IconToggleKind.Bookmark => Bookmark,
            IconToggleKind.Like => Like,
            IconToggleKind.Done => Done,
            IconToggleKind.SortDirection => SortDirection,
            IconToggleKind.Online => Online,
            IconToggleKind.Protection => Protection,
            _ => null,
        };
}