namespace Atc.Wpf.Controls.Internal;

/// <summary>
/// Whether a command is running now: the toolkit's async commands (and any command with a public
/// <c>bool IsExecuting</c> property) tell it, and raise <see cref="ICommand.CanExecuteChanged"/> when it starts and
/// ends.
/// </summary>
internal static class CommandExecution
{
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<Type, PropertyInfo?> IsExecutingByType = new();

    public static bool IsExecuting(ICommand? command)
        => command switch
        {
            null => false,
            RelayCommandAsyncBase asyncCommand => asyncCommand.IsExecuting,
            _ => IsExecutingByType.GetOrAdd(command.GetType(), static type => type.GetProperty("IsExecuting", typeof(bool)))
                     ?.GetValue(command) is true,
        };
}