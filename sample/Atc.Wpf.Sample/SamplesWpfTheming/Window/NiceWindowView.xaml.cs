namespace Atc.Wpf.Sample.SamplesWpfTheming.Window;

public partial class NiceWindowView
{
    public NiceWindowView()
    {
        InitializeComponent();
    }

    private void OnOpenSingleBorderWindowClick(
        object sender,
        RoutedEventArgs e)
    {
        OpenNiceWindow(
            WindowStyle.SingleBorderWindow,
            "SingleBorderWindow");
    }

    private void OnOpenThreeDBorderWindowClick(
        object sender,
        RoutedEventArgs e)
    {
        OpenNiceWindow(
            WindowStyle.ThreeDBorderWindow,
            "ThreeDBorderWindow");
    }

    private void OnOpenToolWindowClick(
        object sender,
        RoutedEventArgs e)
    {
        OpenNiceWindow(
            WindowStyle.ToolWindow,
            "ToolWindow");
    }

    private void OnOpenNoneWindowClick(
        object sender,
        RoutedEventArgs e)
    {
        OpenNiceWindow(
            WindowStyle.None,
            "None (Borderless)");
    }

    private void OnOpenRightWindowCommandsWindowClick(
        object sender,
        RoutedEventArgs e)
    {
        var rightWindowCommands = new WindowCommands();
        rightWindowCommands.Items.Add(new Button { Content = "Settings" });
        rightWindowCommands.Items.Add(new Button { Content = "Help" });

        var window = new NiceWindow
        {
            Title = "NiceWindow - RightWindowCommands",
            Width = 900,
            Height = 400,
            Icon = System.Windows.Window.GetWindow(this)?.Icon,
            RightWindowCommands = rightWindowCommands,
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
        };

        // A panel, not a lone TextBlock, so UI Automation names the window by its title instead of the text.
        var content = new StackPanel
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
        };

        content.Children.Add(new TextBlock
        {
            Text = "The title is centred between the icon and the window buttons, not in the space left of the commands.",
            FontSize = 16,
        });

        window.Content = content;
        window.Show();
    }

    /// <summary>
    /// One file for the sample app's windows; each window has its own key in it.
    /// </summary>
    private static readonly JsonFileWindowPlacementSettings SavedPlacement = new(
        System.IO.Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Atc.Wpf.Sample",
            "window-placement.json"),
        key: "NiceWindowSample");

    private void OnOpenSavedPlacementWindowClick(
        object sender,
        RoutedEventArgs e)
    {
        var window = new NiceWindow
        {
            Title = "NiceWindow - saved placement",
            Width = 600,
            Height = 400,
            Icon = System.Windows.Window.GetWindow(this)?.Icon,
            SaveWindowPosition = true,
            WindowPlacementSettings = SavedPlacement,
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
        };

        var content = new StackPanel
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
        };

        content.Children.Add(new TextBlock
        {
            Text = "Move, resize or maximize this window, then close it and open it again.",
            HorizontalAlignment = HorizontalAlignment.Center,
            FontSize = 16,
        });

        content.Children.Add(new TextBlock
        {
            Text = SavedPlacement.FilePath,
            Margin = new Thickness(0, 10, 0, 0),
            HorizontalAlignment = HorizontalAlignment.Center,
            Foreground = Brushes.Gray,
        });

        window.Content = content;
        window.Show();
    }

    private void OnOpenFullScreenWindowClick(
        object sender,
        RoutedEventArgs e)
    {
        var window = new NiceWindow
        {
            Title = "NiceWindow - full screen",
            Width = 700,
            Height = 450,
            Icon = System.Windows.Window.GetWindow(this)?.Icon,
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            FullScreenKey = Key.F11,
        };

        var state = new TextBlock
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            FontSize = 16,
            Text = "F11 or the button: full screen. F11 or Escape: back.",
        };

        window.FullScreenChanged += (_, _) => state.Text = window.IsFullScreen
            ? "Full screen: F11 or Escape brings the window back."
            : "F11 or the button: full screen. F11 or Escape: back.";

        var content = new StackPanel
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
        };

        content.Children.Add(state);
        content.Children.Add(new Button
        {
            Content = "Toggle full screen",
            Width = 160,
            Margin = new Thickness(0, 20, 0, 0),
            HorizontalAlignment = HorizontalAlignment.Center,
            Command = NiceWindow.ToggleFullScreenCommand,
        });

        window.Content = content;
        window.Show();
    }

    private void OnOpenCloseRequestDialogClick(
        object sender,
        RoutedEventArgs e)
    {
        var viewModel = new CloseRequestDialogViewModel();
        var window = new NiceWindow
        {
            Title = "Edit the name",
            Width = 360,
            SizeToContent = SizeToContent.Height,
            ResizeMode = ResizeMode.NoResize,
            Owner = System.Windows.Window.GetWindow(this),
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            DataContext = viewModel,
        };

        var nameBox = new TextBox { Margin = new Thickness(0, 5, 0, 15) };
        nameBox.SetBinding(TextBox.TextProperty, new Binding(nameof(CloseRequestDialogViewModel.Name)) { UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged });

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        buttons.Children.Add(new Button { Content = "Save", Width = 90, IsDefault = true, Command = viewModel.SaveCommand });
        buttons.Children.Add(new Button { Content = "Cancel", Width = 90, Margin = new Thickness(10, 0, 0, 0), IsCancel = true, Command = viewModel.CancelCommand });

        var content = new StackPanel { Margin = new Thickness(20) };
        content.Children.Add(new TextBlock { Text = "Name" });
        content.Children.Add(nameBox);
        content.Children.Add(buttons);
        window.Content = content;

        var result = window.ShowDialog();
        CloseRequestResult.Text = result == true
            ? $"Saved: {viewModel.Name}"
            : "Cancelled";
    }

    private static void OpenNiceWindow(
        WindowStyle windowStyle,
        string title)
    {
        var window = new NiceWindow
        {
            Title = $"NiceWindow - {title}",
            Width = 600,
            Height = 400,
            WindowStyle = windowStyle,
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
        };

        var content = new StackPanel
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
        };

        content.Children.Add(new TextBlock
        {
            Text = $"This is a NiceWindow with WindowStyle = {windowStyle}",
            HorizontalAlignment = HorizontalAlignment.Center,
            FontSize = 16,
        });

        if (windowStyle == WindowStyle.None)
        {
            // A borderless window has no title bar and therefore no close button of its own.
            var closeButton = new Button
            {
                Content = "Close",
                Width = 120,
                Margin = new Thickness(0, 20, 0, 0),
                HorizontalAlignment = HorizontalAlignment.Center,
            };

            closeButton.Click += (_, _) => window.Close();
            content.Children.Add(closeButton);
        }

        window.Content = content;
        window.Show();
    }
}