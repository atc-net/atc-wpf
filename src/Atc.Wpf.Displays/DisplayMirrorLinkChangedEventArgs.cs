namespace Atc.Wpf.Displays;

/// <summary>
/// The data of <see cref="DisplayMirrorReceiver.LinkChanged"/>.
/// </summary>
public sealed class DisplayMirrorLinkChangedEventArgs : EventArgs
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DisplayMirrorLinkChangedEventArgs"/> class.
    /// </summary>
    /// <param name="isConnected">Whether a stream is open and being read.</param>
    /// <param name="error">The exception that ended the stream or kept one from opening, or <see langword="null"/>.</param>
    public DisplayMirrorLinkChangedEventArgs(
        bool isConnected,
        Exception? error)
    {
        IsConnected = isConnected;
        Error = error;
    }

    /// <summary>
    /// Gets a value indicating whether a stream is open and being read: <see langword="true"/> when one has just been opened,
    /// <see langword="false"/> when it has ended or failed, or when opening one failed.
    /// </summary>
    public bool IsConnected { get; }

    /// <summary>
    /// Gets the exception that ended the stream or kept one from opening (a device that is unplugged, a port that is in use),
    /// or <see langword="null"/> when the stream ended by itself or the loop was stopped.
    /// </summary>
    public Exception? Error { get; }
}