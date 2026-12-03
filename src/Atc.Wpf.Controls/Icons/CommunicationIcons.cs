namespace Atc.Wpf.Controls.Icons;

/// <summary>
/// Icons for communication: mail, a comment, an inbox, a megaphone, news, … Line drawings in a 24 × 24 box,
/// drawn with a 2-unit round stroke; frozen, so any number of controls share them.
/// </summary>
public static class CommunicationIcons
{
    /// <summary>Gets an envelope (mail).</summary>
    public static Geometry Mail { get; } = IconGeometries.Create("M3,5 H21 V19 H3 Z M3,6 L12,13 L21,6");

    /// <summary>Gets a speech bubble (comment, chat).</summary>
    public static Geometry Comment { get; } = IconGeometries.Create("M4,4 H20 V16 H10 L5,20 V16 H4 Z");

    /// <summary>Gets an inbox tray.</summary>
    public static Geometry Inbox { get; } = IconGeometries.Create("M3,13 L6,4 H18 L21,13 V20 H3 Z M3,13 H8 L9.5,16 H14.5 L16,13 H21");

    /// <summary>Gets a megaphone (announcement).</summary>
    public static Geometry Megaphone { get; } = IconGeometries.Create("M3,10 H7 L17,5 V19 L7,14 H3 Z M7,14 L9,20 H11 L10,15 M20,9.5 V14.5");

    /// <summary>Gets a newspaper (news).</summary>
    public static Geometry Newspaper { get; } = IconGeometries.Create("M4,4 H18 V20 H6 A2,2 0 0 1 4,18 Z M18,8 H20 V18 A2,2 0 0 1 18,20 M7,8 H15 M7,12 H15 M7,16 H12");

    /// <summary>Gets a paper plane (send).</summary>
    public static Geometry Send { get; } = IconGeometries.Create("M21,3 L3,10.5 L10,13.5 L13.5,21 Z M10,13.5 L21,3");

    /// <summary>Gets an open envelope (read mail).</summary>
    public static Geometry MailOpen { get; } = IconGeometries.Create("M3,10 L12,4 L21,10 V20 H3 Z M3,10 L12,16 L21,10");
}