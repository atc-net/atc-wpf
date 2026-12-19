namespace Atc.Wpf.Sample.SamplesWpf.Helpers;

public partial class ApplicationLifetimeView
{
    private const string AutoStartName = "Atc.Wpf.Sample";

    private static readonly string ExitWorkFile = Path.Combine(
        Path.GetTempPath(),
        "Atc.Wpf.Sample",
        "exit-work.txt");

    private static bool isExitWorkRegistered;

    public ApplicationLifetimeView()
    {
        InitializeComponent();

        Loaded += (_, _) =>
        {
            ShowAutoStart();
            ShowExitWork();
            TbRestart.Text = string.Empty;
        };
    }

    private void OnAutoStartEnableClick(
        object sender,
        RoutedEventArgs e)
    {
        ApplicationAutoStart.Enable(AutoStartName);
        ShowAutoStart();
    }

    private void OnAutoStartDisableClick(
        object sender,
        RoutedEventArgs e)
    {
        ApplicationAutoStart.Disable(AutoStartName);
        ShowAutoStart();
    }

    private void OnRestartRegisterClick(
        object sender,
        RoutedEventArgs e)
        => TbRestart.Text = ApplicationRestart.Register()
            ? "Registered: Windows starts the sample again after a crash, a hang or an update restart."
            : "Windows did not register it.";

    private void OnRestartUnregisterClick(
        object sender,
        RoutedEventArgs e)
        => TbRestart.Text = ApplicationRestart.Unregister()
            ? "Unregistered."
            : "Windows did not remove the registration.";

    private void OnRestartNowClick(
        object sender,
        RoutedEventArgs e)
        => ApplicationRestart.RestartAfterExit();

    private void OnExitWorkRegisterClick(
        object sender,
        RoutedEventArgs e)
    {
        RegisterExitWork();
        ShowExitWork();
    }

    private static void RegisterExitWork()
    {
        if (isExitWorkRegistered)
        {
            return;
        }

        ApplicationExitWork.Register(
            Application.Current,
            WriteExitFileAsync,
            TimeSpan.FromSeconds(3));
        isExitWorkRegistered = true;
    }

    private void ShowAutoStart()
        => TbAutoStart.Text = ApplicationAutoStart.IsEnabled(AutoStartName)
            ? $"On: {ApplicationAutoStart.GetCommand(AutoStartName)}"
            : "Off";

    private void ShowExitWork()
    {
        BtnExitWorkRegister.IsEnabled = !isExitWorkRegistered;

        var lastExit = File.Exists(ExitWorkFile)
            ? File.ReadAllText(ExitWorkFile)
            : "(nothing written yet)";

        TbExitWork.Text = isExitWorkRegistered
            ? $"Registered; the exit writes {ExitWorkFile}. Last exit: {lastExit}"
            : $"Last exit: {lastExit}";
    }

    private static async Task WriteExitFileAsync(
        CancellationToken cancellationToken)
    {
        // Work that takes a moment, such as stopping a host or flushing a log.
        await Task.Delay(TimeSpan.FromMilliseconds(500), cancellationToken).ConfigureAwait(false);

        Directory.CreateDirectory(Path.GetDirectoryName(ExitWorkFile)!);
        await File.WriteAllTextAsync(
                ExitWorkFile,
                $"the sample exited at {DateTime.Now:G} and the work finished.",
                cancellationToken)
            .ConfigureAwait(false);
    }
}