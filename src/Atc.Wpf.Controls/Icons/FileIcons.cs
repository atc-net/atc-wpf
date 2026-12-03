namespace Atc.Wpf.Controls.Icons;

/// <summary>
/// Icons for files and folders: a document, text, a picture, code, an open folder, … Line drawings in a 24 × 24 box,
/// drawn with a 2-unit round stroke; frozen, so any number of controls share them.
/// </summary>
public static class FileIcons
{
    /// <summary>Gets a folder.</summary>
    public static Geometry Folder { get; } = IconGeometries.Create("M3,6 H9 L11,8 H21 V19 H3 Z");

    /// <summary>Gets a document.</summary>
    public static Geometry File { get; } = IconGeometries.Create("M5,2 H14 L19,7 V22 H5 Z M14,2 V7 H19");

    /// <summary>Gets a document with lines of text.</summary>
    public static Geometry FileText { get; } = IconGeometries.Create("M5,2 H14 L19,7 V22 H5 Z M14,2 V7 H19 M8,12 H16 M8,15 H16 M8,18 H13");

    /// <summary>Gets a document with a picture.</summary>
    public static Geometry FileImage { get; } = IconGeometries.Create("M5,2 H14 L19,7 V22 H5 Z M14,2 V7 H19 M8,19 L11.5,14.5 L15,19 Z M15,11 H15.1");

    /// <summary>Gets a document with code.</summary>
    public static Geometry FileCode { get; } = IconGeometries.Create("M5,2 H14 L19,7 V22 H5 Z M14,2 V7 H19 M10,12 L8,15 L10,18 M14,12 L16,15 L14,18");

    /// <summary>Gets an open folder.</summary>
    public static Geometry FolderOpen { get; } = IconGeometries.Create("M3,19 V5 H9 L11,7 H19 V10 M3,19 L6,11 H22 L19,19 Z");
}