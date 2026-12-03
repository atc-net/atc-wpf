namespace Atc.Wpf.Controls.Buttons;

/// <summary>The icon, translated label, colour and direction of each built-in <see cref="IconButtonKind"/>.</summary>
internal static class IconButtonKinds
{
    public static IconButtonKindInfo? For(IconButtonKind kind)
        => kind switch
        {
            IconButtonKind.Add => new(ActionIcons.Plus, Resources.IconLabels.ActionAdd, IconBrushes.Good, IsDirectional: false),
            IconButtonKind.Remove => new(ActionIcons.Minus, Resources.IconLabels.ActionRemove, IconBrushes.On, IsDirectional: false),
            IconButtonKind.Delete => new(ActionIcons.Trash, Resources.IconLabels.ActionDelete, IconBrushes.Bad, IsDirectional: false),
            IconButtonKind.Edit => new(ActionIcons.Edit, Resources.IconLabels.ActionEdit, IconBrushes.On, IsDirectional: false),
            IconButtonKind.Save => new(ActionIcons.Save, Resources.IconLabels.ActionSave, IconBrushes.Good, IsDirectional: false),
            IconButtonKind.Open => new(FileIcons.Folder, Resources.IconLabels.ActionOpen, IconBrushes.On, IsDirectional: false),
            IconButtonKind.Close => new(ActionIcons.Cross, Resources.IconLabels.ActionClose, IconBrushes.On, IsDirectional: false),
            IconButtonKind.Refresh => new(ActionIcons.Refresh, Resources.IconLabels.ActionRefresh, IconBrushes.On, IsDirectional: false),
            IconButtonKind.Copy => new(ActionIcons.Copy, Resources.IconLabels.ActionCopy, IconBrushes.On, IsDirectional: false),
            IconButtonKind.Cut => new(ActionIcons.Scissors, Resources.IconLabels.ActionCut, IconBrushes.On, IsDirectional: false),
            IconButtonKind.Paste => new(ActionIcons.Clipboard, Resources.IconLabels.ActionPaste, IconBrushes.On, IsDirectional: false),
            IconButtonKind.Undo => new(ActionIcons.Undo, Resources.IconLabels.ActionUndo, IconBrushes.On, IsDirectional: true),
            IconButtonKind.Redo => new(ActionIcons.Redo, Resources.IconLabels.ActionRedo, IconBrushes.On, IsDirectional: true),
            IconButtonKind.Search => new(ActionIcons.Search, Resources.IconLabels.ActionSearch, IconBrushes.On, IsDirectional: false),
            IconButtonKind.Filter => new(ActionIcons.Filter, Resources.IconLabels.ActionFilter, IconBrushes.On, IsDirectional: false),
            IconButtonKind.Clear => new(ActionIcons.Eraser, Resources.IconLabels.ActionClear, IconBrushes.On, IsDirectional: false),
            IconButtonKind.Apply => new(ActionIcons.Check, Resources.IconLabels.ActionApply, IconBrushes.Good, IsDirectional: false),
            IconButtonKind.Settings => new(ActionIcons.Gear, Resources.IconLabels.ActionSettings, IconBrushes.On, IsDirectional: false),
            IconButtonKind.Info => new(StatusIcons.Information, Resources.IconLabels.StatusInformation, IconBrushes.On, IsDirectional: false),
            IconButtonKind.Help => new(StatusIcons.Help, Resources.IconLabels.StatusHelp, IconBrushes.On, IsDirectional: false),
            IconButtonKind.Print => new(ActionIcons.Printer, Resources.IconLabels.ActionPrint, IconBrushes.On, IsDirectional: false),
            IconButtonKind.Export => new(ActionIcons.Export, Resources.IconLabels.ActionExport, IconBrushes.On, IsDirectional: false),
            IconButtonKind.Import => new(ActionIcons.Import, Resources.IconLabels.ActionImport, IconBrushes.On, IsDirectional: false),
            IconButtonKind.Download => new(ActionIcons.Download, Resources.IconLabels.ActionDownload, IconBrushes.On, IsDirectional: false),
            IconButtonKind.Upload => new(ActionIcons.Upload, Resources.IconLabels.ActionUpload, IconBrushes.On, IsDirectional: false),
            IconButtonKind.Back => new(NavigationIcons.ArrowLeft, Resources.IconLabels.NavigationBack, IconBrushes.On, IsDirectional: true),
            IconButtonKind.Forward => new(NavigationIcons.ArrowRight, Resources.IconLabels.NavigationForward, IconBrushes.On, IsDirectional: true),
            IconButtonKind.MoveUp => new(NavigationIcons.ArrowUp, Resources.IconLabels.NavigationMoveUp, IconBrushes.On, IsDirectional: false),
            IconButtonKind.MoveDown => new(NavigationIcons.ArrowDown, Resources.IconLabels.NavigationMoveDown, IconBrushes.On, IsDirectional: false),
            IconButtonKind.ZoomIn => new(ActionIcons.ZoomIn, Resources.IconLabels.ActionZoomIn, IconBrushes.On, IsDirectional: false),
            IconButtonKind.ZoomOut => new(ActionIcons.ZoomOut, Resources.IconLabels.ActionZoomOut, IconBrushes.On, IsDirectional: false),
            IconButtonKind.ZoomToFit => new(ActionIcons.ZoomToFit, Resources.IconLabels.ActionZoomToFit, IconBrushes.On, IsDirectional: false),
            IconButtonKind.Home => new(NavigationIcons.Home, Resources.IconLabels.NavigationHome, IconBrushes.On, IsDirectional: false),
            IconButtonKind.Menu => new(NavigationIcons.Menu, Resources.IconLabels.NavigationMenu, IconBrushes.On, IsDirectional: false),
            IconButtonKind.More => new(NavigationIcons.More, Resources.IconLabels.NavigationMore, IconBrushes.On, IsDirectional: false),
            IconButtonKind.Play => new(MediaIcons.Play, Resources.IconLabels.MediaPlay, IconBrushes.Good, IsDirectional: false),
            IconButtonKind.Pause => new(MediaIcons.Pause, Resources.IconLabels.MediaPause, IconBrushes.On, IsDirectional: false),
            IconButtonKind.Stop => new(MediaIcons.Stop, Resources.IconLabels.MediaStop, IconBrushes.Bad, IsDirectional: false),
            _ => null,
        };
}