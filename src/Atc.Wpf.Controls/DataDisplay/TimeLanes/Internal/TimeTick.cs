#pragma warning disable IDE0130
namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// A tick of a time ruler: where it is, its label, and whether it starts a larger unit (a midnight among hours).
/// </summary>
internal readonly record struct TimeTick(
    DateTimeOffset At,
    double X,
    string Label,
    bool IsMajor);