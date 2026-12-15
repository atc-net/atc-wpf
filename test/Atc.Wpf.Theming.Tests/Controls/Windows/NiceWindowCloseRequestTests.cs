namespace Atc.Wpf.Theming.Tests.Controls.Windows;

/// <summary>
/// NiceWindow.ClosesOnRequest: a NiceWindow whose view model asks to close (IRequestClose, ViewModelDialogBase)
/// closes, with the dialog result when it was shown with ShowDialog.
/// </summary>
[Collection(nameof(DesktopWindowTestGroup))]
public sealed class NiceWindowCloseRequestTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaFact]
    public void A_modal_window_closes_and_ShowDialog_returns_the_result()
    {
        var viewModel = new DialogViewModel();
        var window = CreateWindow(viewModel);
        window.Loaded += (_, _) => _ = window.Dispatcher.BeginInvoke(() => viewModel.Close(dialogResult: true));
        StopAfterAWhile(window);

        var result = window.ShowDialog();

        Assert.True(result);
        Assert.True(viewModel.DialogResult);
    }

    /// <summary>
    /// A dialog that cancels a close while it finishes some work, and whose view model asks to close as soon as the
    /// work is done: the request comes before the cancelled close has settled, and still closes the window.
    /// </summary>
    [StaFact]
    public void A_request_right_after_a_cancelled_close_closes_the_window()
    {
        var viewModel = new DialogViewModel();
        var window = CreateWindow(viewModel);
        var cancelled = false;
        window.Closing += (_, e) =>
        {
            if (!cancelled)
            {
                cancelled = true;
                e.Cancel = true;
            }
        };
        window.Loaded += (_, _) => _ = window.Dispatcher.InvokeAsync(
            () =>
            {
                window.Close();
                viewModel.Close(dialogResult: true);
            },
            DispatcherPriority.Send);
        StopAfterAWhile(window);

        var result = window.ShowDialog();

        Assert.True(cancelled);
        Assert.True(result);
    }

    [StaFact]
    public void A_window_shown_with_Show_just_closes()
    {
        var viewModel = new DialogViewModel();
        var window = CreateWindow(viewModel);
        var closed = false;
        window.Closed += (_, _) => closed = true;
        window.Show();

        viewModel.Close(dialogResult: true);
        NiceWindowFactory.Pump();

        Assert.True(closed);
    }

    [StaFact]
    public void With_ClosesOnRequest_off_the_request_is_ignored()
    {
        var viewModel = new DialogViewModel();
        var window = CreateWindow(viewModel);
        window.ClosesOnRequest = false;
        window.Show();

        try
        {
            viewModel.Close(dialogResult: false);
            NiceWindowFactory.Pump();

            Assert.True(window.IsVisible);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void A_new_DataContext_takes_over_and_the_old_one_no_longer_closes_the_window()
    {
        var oldViewModel = new DialogViewModel();
        var newViewModel = new DialogViewModel();
        var window = CreateWindow(oldViewModel);
        window.Show();

        try
        {
            window.DataContext = newViewModel;

            oldViewModel.Close(dialogResult: null);
            NiceWindowFactory.Pump();
            Assert.True(window.IsVisible);

            newViewModel.Close(dialogResult: null);
            NiceWindowFactory.Pump();
            Assert.False(window.IsVisible);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void A_WindowCloser_Source_set_by_the_app_wins_over_the_DataContext()
    {
        var dataContext = new DialogViewModel();
        var other = new DialogViewModel();
        var window = NiceWindowFactory.Create(w =>
        {
            Atc.XamlToolkit.Mvvm.WindowCloser.SetSource(w, other);
            w.DataContext = dataContext;
            Place(w);
        });
        window.Show();

        try
        {
            Assert.Same(other, Atc.XamlToolkit.Mvvm.WindowCloser.GetSource(window));

            dataContext.Close(dialogResult: null);
            NiceWindowFactory.Pump();
            Assert.True(window.IsVisible);

            other.Close(dialogResult: null);
            NiceWindowFactory.Pump();
            Assert.False(window.IsVisible);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void A_request_from_another_thread_closes_the_window()
    {
        var viewModel = new DialogViewModel();
        var window = CreateWindow(viewModel);
        var closed = false;
        window.Closed += (_, _) => closed = true;
        window.Show();

        Task.Run(() => viewModel.Close(dialogResult: null), TestContext.Current.CancellationToken)
            .Wait(TestContext.Current.CancellationToken);
        var deadline = DateTime.UtcNow.AddSeconds(10);
        while (!closed && DateTime.UtcNow < deadline)
        {
            NiceWindowFactory.Pump();
        }

        Assert.True(closed);
    }

    [StaFact]
    public void A_DataContext_that_cannot_ask_leaves_WindowCloser_unset()
    {
        var window = CreateWindow(new object());

        Assert.Null(Atc.XamlToolkit.Mvvm.WindowCloser.GetSource(window));
        Assert.True(window.ClosesOnRequest);
    }

    private static NiceWindow CreateWindow(object dataContext)
        => NiceWindowFactory.Create(w =>
        {
            w.DataContext = dataContext;
            Place(w);
        });

    private static void Place(Window window)
    {
        window.Left = -10000;
        window.Top = -10000;
        window.Width = 300;
        window.Height = 200;
    }

    /// <summary>
    /// A modal window that does not close would block the test run: close it after a while, so the test fails.
    /// </summary>
    private static void StopAfterAWhile(Window window)
    {
        var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(10) };
        timer.Tick += (_, _) =>
        {
            timer.Stop();
            window.Close();
        };
        timer.Start();
        window.Closed += (_, _) => timer.Stop();
    }

    private sealed class DialogViewModel : Atc.XamlToolkit.Mvvm.ViewModelDialogBase
    {
        public void Close(bool? dialogResult)
            => RequestClose(dialogResult);
    }
}