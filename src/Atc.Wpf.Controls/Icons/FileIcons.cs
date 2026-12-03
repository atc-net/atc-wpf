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

    /// <summary>Gets a document with a plus (new file).</summary>
    public static Geometry FileAdd { get; } = IconGeometries.Create("M5,2 H14 L19,7 V22 H5 Z M14,2 V7 H19 M12,11 V19 M8,15 H16");

    /// <summary>Gets a document with a minus (remove a file).</summary>
    public static Geometry FileRemove { get; } = IconGeometries.Create("M5,2 H14 L19,7 V22 H5 Z M14,2 V7 H19 M8,15 H16");

    /// <summary>Gets a document with a check mark.</summary>
    public static Geometry FileCheck { get; } = IconGeometries.Create("M5,2 H14 L19,7 V22 H5 Z M14,2 V7 H19 M8.5,15 L11,17.5 L15.5,12.5");

    /// <summary>Gets a document with an exclamation mark.</summary>
    public static Geometry FileWarning { get; } = IconGeometries.Create("M5,2 H14 L19,7 V22 H5 Z M14,2 V7 H19 M12,10.5 V15 M12,18.5 H12.1");

    /// <summary>Gets a document with a magnifier (find in files).</summary>
    public static Geometry FileSearch { get; } = IconGeometries.Create("M19,11 V7 L14,2 H5 V22 H11 M14,2 V7 H19 M15,13 A3,3 0 1 1 14.99,13 Z M17.2,18.2 L21,22");

    /// <summary>Gets a document with a lock.</summary>
    public static Geometry FileLock { get; } = IconGeometries.Create("M19,11 V7 L14,2 H5 V22 H11 M14,2 V7 H19 M13,16 H21 V22 H13 Z M15,16 V14 A2,2 0 0 1 19,14 V16");

    /// <summary>Gets a document with a zipper (archive).</summary>
    public static Geometry FileZip { get; } = IconGeometries.Create("M5,2 H14 L19,7 V22 H5 Z M14,2 V7 H19 M10,4.5 H12 M12,7 H14 M10,9.5 H12 M12,12 H14 M10,15 H14 V19 H10 Z");

    /// <summary>Gets a document with a music note.</summary>
    public static Geometry FileAudio { get; } = IconGeometries.Create("M5,2 H14 L19,7 V22 H5 Z M14,2 V7 H19 M10,15 A2,2 0 1 1 9.99,15 Z M12,17 V10 L15,11");

    /// <summary>Gets a document with a play sign.</summary>
    public static Geometry FileVideo { get; } = IconGeometries.Create("M5,2 H14 L19,7 V22 H5 Z M14,2 V7 H19 M10,11 V19 L16,15 Z");

    /// <summary>Gets a document with a table (spreadsheet).</summary>
    public static Geometry FileSpreadsheet { get; } = IconGeometries.Create("M5,2 H14 L19,7 V22 H5 Z M14,2 V7 H19 M8,11 H16 V19 H8 Z M8,15 H16 M12,11 V19");

    /// <summary>Gets a document with a bar chart (report).</summary>
    public static Geometry FileChart { get; } = IconGeometries.Create("M5,2 H14 L19,7 V22 H5 Z M14,2 V7 H19 M8.5,19 V15 M12,19 V11 M15.5,19 V13");

    /// <summary>Gets two documents (copy files).</summary>
    public static Geometry FileCopy { get; } = IconGeometries.Create("M8,6 V2 H15 L20,7 V18 H17 M15,2 V7 H20 M4,6 H12 L17,11 V22 H4 Z M12,6 V11 H17");

    /// <summary>Gets a document with an arrow going out (export a file).</summary>
    public static Geometry FileExport { get; } = IconGeometries.Create("M19,10 V7 L14,2 H5 V22 H19 V18 M14,2 V7 H19 M10,14 H22 M18,10 L22,14 L18,18");

    /// <summary>Gets a document with an arrow coming in (import a file).</summary>
    public static Geometry FileImport { get; } = IconGeometries.Create("M5,10 V2 H14 L19,7 V22 H5 V18 M14,2 V7 H19 M2,14 H13 M9,10 L13,14 L9,18");

    /// <summary>Gets a document with a down arrow (download a file).</summary>
    public static Geometry FileDownload { get; } = IconGeometries.Create("M5,2 H14 L19,7 V22 H5 Z M14,2 V7 H19 M12,10 V18 M8.5,14.5 L12,18 L15.5,14.5");

    /// <summary>Gets a document with an up arrow (upload a file).</summary>
    public static Geometry FileUpload { get; } = IconGeometries.Create("M5,2 H14 L19,7 V22 H5 Z M14,2 V7 H19 M12,18 V10 M8.5,13.5 L12,10 L15.5,13.5");

    /// <summary>Gets a folder with a plus (new folder).</summary>
    public static Geometry FolderAdd { get; } = IconGeometries.Create("M3,6 H9 L11,8 H21 V19 H3 Z M12,10.5 V16.5 M9,13.5 H15");

    /// <summary>Gets a folder with a minus (remove a folder).</summary>
    public static Geometry FolderRemove { get; } = IconGeometries.Create("M3,6 H9 L11,8 H21 V19 H3 Z M9,13.5 H15");

    /// <summary>Gets a folder with a check mark.</summary>
    public static Geometry FolderCheck { get; } = IconGeometries.Create("M3,6 H9 L11,8 H21 V19 H3 Z M9,13.5 L11,15.5 L15,11.5");

    /// <summary>Gets a folder with a lock.</summary>
    public static Geometry FolderLock { get; } = IconGeometries.Create("M11,19 H3 V6 H9 L11,8 H21 V12 M13,16 H21 V22 H13 Z M15,16 V14 A2,2 0 0 1 19,14 V16");

    /// <summary>Gets a folder with a magnifier (find in a folder).</summary>
    public static Geometry FolderSearch { get; } = IconGeometries.Create("M11,19 H3 V6 H9 L11,8 H21 V11 M16,12 A3.5,3.5 0 1 1 15.99,12 Z M18.5,18 L21.5,21");

    /// <summary>Gets a folder tree.</summary>
    public static Geometry FolderTree { get; } = IconGeometries.Create("M3,2 H6 L7,3 H10 V7 H3 Z M6,7 V18 H12 M6,11 H12 M12,8.5 H15 L16,9.5 H21 V13.5 H12 Z M12,16 H15 L16,17 H21 V21 H12 Z");

    /// <summary>Gets a spiral notebook.</summary>
    public static Geometry Notebook { get; } = IconGeometries.Create("M6,3 H20 V21 H6 Z M3,7 H8 M3,12 H8 M3,17 H8 M11,8 H17 M11,12 H17");

    /// <summary>Gets a file with a pencil (edit the file).</summary>
    public static Geometry FileEdit { get; } = IconGeometries.Create("M11,22 H5 V2 H14 L19,7 V10 M14,2 V7 H19 M19.5,12.5 L21.5,14.5 L15,21 H13 V19 Z");

    /// <summary>Gets a torn file (damaged or corrupt).</summary>
    public static Geometry FileBroken { get; } = IconGeometries.Create("M5,2 H14 L19,7 V9.5 L15.5,12 L12,9.5 L8.5,12 L5,9.5 Z M14,2 V7 H19 M5,13.5 L8.5,16 L12,13.5 L15.5,16 L19,13.5 V22 H5 Z");

    /// <summary>Gets a file drawn with a dashed outline (missing file).</summary>
    public static Geometry FileMissing { get; } = IconGeometries.Create("M5,2 H7.5 M11,2 H14 L15.5,3.5 M17.5,5.5 L19,7 V8.5 M19,12 V14 M19,17.5 V19.5 M19,22 H16.5 M13,22 H11 M7.5,22 H5 V19.5 M5,16 V14 M5,10.5 V8.5 M5,5 V2 M14,2 V7 H19");

    /// <summary>Gets a file with motion lines (move the file).</summary>
    public static Geometry FileMove { get; } = IconGeometries.Create("M9,2 H17 L21,6 V22 H9 Z M17,2 V6 H21 M2,9 H6 M3,13 H6 M2,17 H6");

    /// <summary>Gets a folder with an arrow (move the folder).</summary>
    public static Geometry FolderMove { get; } = IconGeometries.Create("M3,6 H9 L11,8 H21 V19 H3 Z M8,13.5 H16 M13,10.5 L16,13.5 L13,16.5");

    /// <summary>Gets a folder with a cross (folder error).</summary>
    public static Geometry FolderError { get; } = IconGeometries.Create("M3,6 H9 L11,8 H21 V19 H3 Z M9.5,11 L14.5,16 M14.5,11 L9.5,16");

    /// <summary>Gets a folder inside a folder (subfolder).</summary>
    public static Geometry FolderNested { get; } = IconGeometries.Create("M2,4 H8 L10,6 H22 V20 H2 Z M6.5,10 H10.5 L12,11.5 H17.5 V16.5 H6.5 Z");

    /// <summary>Gets a markup file (XML or HTML): a file with &lt;/&gt;.</summary>
    public static Geometry FileXml { get; } = IconGeometries.Create("M5,2 H14 L19,7 V22 H5 Z M14,2 V7 H19 M9,12 L7,15 L9,18 M13,11.5 L11,18.5 M15,12 L17,15 L15,18");

    /// <summary>Gets a file with a diagonal two-way arrow (file size).</summary>
    public static Geometry FileSize { get; } = IconGeometries.Create("M5,2 H14 L19,7 V22 H5 Z M14,2 V7 H19 M8.5,18.5 L15.5,11.5 M8.5,14.5 V18.5 H12.5 M11.5,11.5 H15.5 V15.5");

    /// <summary>Gets a file with a small companion file (sidecar file).</summary>
    public static Geometry FileSidecar { get; } = IconGeometries.Create("M10,20 H4 V2 H12 L16,6 V10 M12,2 V6 H16 M13,13 H18 L21,16 V22 H13 Z");

    /// <summary>Gets a page with a placeholder (template).</summary>
    public static Geometry FileTemplate { get; } = IconGeometries.Create("M5,2 H19 V22 H5 Z M8,8 V6 H10 M14,6 H16 V8 M16,11 V13 H14 M10,13 H8 V11 M8,17.5 H16");
}