namespace Atc.Wpf.DependencyObjects;

/// <summary>
/// What <see cref="SplashProgress.Report(string, double?)"/> reported, for logging.
/// </summary>
public sealed class SplashProgressEventArgs : EventArgs
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SplashProgressEventArgs"/> class.
    /// </summary>
    /// <param name="message">The message.</param>
    /// <param name="percent">The percent from 0 to 100, or <see langword="null"/> when only the message changed.</param>
    public SplashProgressEventArgs(
        string message,
        double? percent)
    {
        Message = message;
        Percent = percent;
    }

    /// <summary>
    /// Gets the message.
    /// </summary>
    public string Message { get; }

    /// <summary>
    /// Gets the percent from 0 to 100, or <see langword="null"/> when only the message changed.
    /// </summary>
    public double? Percent { get; }
}