namespace Atc.Wpf.Dialogs;

/// <summary>
/// The default implementations of the <see cref="IDialogService"/> members added after its first release, built on
/// the members every implementation has.
/// </summary>
internal static class DialogServiceDefaults
{
    /// <summary>
    /// Asks for a text until <paramref name="validate"/> accepts it or the user cancels: a refused text is followed
    /// by its error and the same question with the refused text filled in.
    /// </summary>
    /// <param name="service">The dialog service.</param>
    /// <param name="title">The dialog title.</param>
    /// <param name="label">The label for the input field.</param>
    /// <param name="defaultValue">The default value for the input field.</param>
    /// <param name="validate">Returns the error for a refused text, or null or empty for an accepted one.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The accepted text, or null if cancelled.</returns>
    public static async Task<string?> ShowValidatedInput(
        IDialogService service,
        string title,
        string label,
        string? defaultValue,
        Func<string, string?>? validate,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(service);

        var text = defaultValue;

        while (true)
        {
            // Continued on the caller's thread: validate is the caller's code and may read the UI.
            text = await service
                .ShowInput(title, label, text, cancellationToken)
                .ConfigureAwait(true);

            if (text is null || validate is null)
            {
                return text;
            }

            var error = validate(text);
            if (string.IsNullOrEmpty(error))
            {
                return text;
            }

            await service
                .ShowError(title, error, cancellationToken)
                .ConfigureAwait(true);
        }
    }
}