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

    /// <summary>Gets two speech bubbles (chat, conversation).</summary>
    public static Geometry Chat { get; } = IconGeometries.Create("M15,9 V3 H3 V12 H5 V15 L8,12 H9 M9,9 H21 V18 H19 V21 L16,18 H9 Z");

    /// <summary>Gets a speech bubble with a plus (add a comment).</summary>
    public static Geometry CommentAdd { get; } = IconGeometries.Create("M4,4 H20 V16 H10 L5,20 V16 H4 Z M12,7 V13 M9,10 H15");

    /// <summary>Gets a speech bubble with a check mark (comment resolved).</summary>
    public static Geometry CommentCheck { get; } = IconGeometries.Create("M4,4 H20 V16 H10 L5,20 V16 H4 Z M8.5,10 L11,12.5 L15.5,8");

    /// <summary>Gets a speech bubble crossed out (comments off).</summary>
    public static Geometry CommentOff { get; } = IconGeometries.Create("M4,4 H20 V16 H10 L5,20 V16 H4 Z M3,3 L21,21");

    /// <summary>Gets an envelope with a plus (new mail).</summary>
    public static Geometry MailAdd { get; } = IconGeometries.Create("M12,19 H3 V5 H21 V12 M3,6 L12,13 L21,6 M18,14 V22 M14,18 H22");

    /// <summary>Gets an envelope with a check mark (mail read, sent).</summary>
    public static Geometry MailCheck { get; } = IconGeometries.Create("M12,19 H3 V5 H21 V12 M3,6 L12,13 L21,6 M14,18 L16.5,20.5 L21,16");

    /// <summary>Gets a tray with an arrow going out (outbox).</summary>
    public static Geometry Outbox { get; } = IconGeometries.Create("M3,13 V20 H21 V13 H16 L14.5,16 H9.5 L8,13 H3 M12,12 V3 M8.5,6.5 L12,3 L15.5,6.5");

    /// <summary>Gets a telephone handset ringing (call).</summary>
    public static Geometry PhoneCall { get; } = IconGeometries.Create("M5,3 H9 L11,8 L8.5,9.5 A11,11 0 0 0 14.5,15.5 L16,13 L21,15 V19 A2,2 0 0 1 19,21 A16,16 0 0 1 3,5 A2,2 0 0 1 5,3 Z M15,3 A6,6 0 0 1 21,9 M15,6.5 A2.5,2.5 0 0 1 17.5,9");

    /// <summary>Gets a telephone handset with a cross (missed call).</summary>
    public static Geometry PhoneMissed { get; } = IconGeometries.Create("M5,3 H9 L11,8 L8.5,9.5 A11,11 0 0 0 14.5,15.5 L16,13 L21,15 V19 A2,2 0 0 1 19,21 A16,16 0 0 1 3,5 A2,2 0 0 1 5,3 Z M16,3 L21,8 M21,3 L16,8");

    /// <summary>Gets a telephone handset crossed out (calls off).</summary>
    public static Geometry PhoneOff { get; } = IconGeometries.Create("M5,3 H9 L11,8 L8.5,9.5 A11,11 0 0 0 14.5,15.5 L16,13 L21,15 V19 A2,2 0 0 1 19,21 A16,16 0 0 1 3,5 A2,2 0 0 1 5,3 Z M3,3 L21,21");

    /// <summary>Gets a voicemail sign (two reels joined).</summary>
    public static Geometry Voicemail { get; } = IconGeometries.Create("M6.5,8.5 A3.5,3.5 0 1 1 6.49,8.5 Z M17.5,8.5 A3.5,3.5 0 1 1 17.49,8.5 Z M6.5,15.5 H17.5");

    /// <summary>Gets a video camera with a person (video call).</summary>
    public static Geometry VideoCall { get; } = IconGeometries.Create("M3,6 H15 V18 H3 Z M15,10.5 L21,7 V17 L15,13.5 M9,8.5 A2,2 0 1 1 8.99,8.5 Z M5.5,16 A3.5,3.5 0 0 1 12.5,16");

    /// <summary>Gets two letters of different scripts (translate).</summary>
    public static Geometry Translate { get; } = IconGeometries.Create("M2,21 L6.5,10 L11,21 M3.5,17.5 H9.5 M13,4 H22 M17.5,2 V4 M20,4 C19,9 16,12 13,13 M15,7 C16,10 18.5,12 22,13");

    /// <summary>Gets a speech bubble with an at sign (mention).</summary>
    public static Geometry Mention { get; } = IconGeometries.Create("M3,3 H21 V17 H11 L6,21 V17 H3 Z M12,8 A2,2 0 1 1 11.99,8 Z M14,9 V11 A1.5,1.5 0 0 0 17,11 V10 A5,5 0 1 0 15,14");

    /// <summary>Gets a postcard.</summary>
    public static Geometry Postcard { get; } = IconGeometries.Create("M2,5 H22 V19 H2 Z M13,8 V16 M16,8 H19 V11 H16 Z M5,9 H10 M5,12 H10 M5,15 H8");

    /// <summary>Gets a mailbox with a flag.</summary>
    public static Geometry Letterbox { get; } = IconGeometries.Create("M7,6 H17 A4,4 0 0 1 21,10 V17 H3 V10 A4,4 0 0 1 7,6 Z M7,6 A4,4 0 0 1 11,10 V17 M12,17 V22 M15,13 V9 H18 V11");

    /// <summary>Gets a speech bubble with an exclamation mark (important).</summary>
    public static Geometry CommentImportant { get; } = IconGeometries.Create("M4,4 H20 V16 H10 L5,20 V16 H4 Z M12,6.5 V10.5 M12,13.5 H12.1");

    /// <summary>Gets a speech bubble with a lightning bolt (a message event).</summary>
    public static Geometry MessageEvent { get; } = IconGeometries.Create("M3,3 H21 V17 H10 L6,21 V17 H3 Z M13.5,6 L9.5,10.5 H14.5 L10.5,15");
}