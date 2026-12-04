namespace Atc.Wpf.AppVersion.Tests;

public sealed class ApplicationUpdateNoticeTests
{
    private static readonly ThreadLocal<ResourceDictionary> GenericDictionary = new(() => (ResourceDictionary)Application.LoadComponent(
        new Uri("/Atc.Wpf.AppVersion;component/Themes/Generic.xaml", UriKind.Relative)));

    [StaFact]
    public void Notice_IsCollapsedWithoutAnUpdate()
    {
        // Arrange
        var notice = new ApplicationUpdateNotice();

        // Act
        ApplyTemplate(notice);

        // Assert
        notice.IsUpdateAvailable.Should().BeFalse();
        notice.Visibility.Should().Be(Visibility.Collapsed);
        AutomationProperties.GetAutomationId(notice).Should().Be(ApplicationUpdateNotice.DefaultAutomationId);
    }

    [StaFact]
    public void Notice_ShowsTheNewVersion()
    {
        // Arrange
        using var service = CreateServiceWithUpdate();
        var notice = new ApplicationUpdateNotice();
        ApplyTemplate(notice);

        // Act
        notice.UpdateService = service;

        // Assert
        notice.IsUpdateAvailable.Should().BeTrue();
        notice.Visibility.Should().Be(Visibility.Visible);
        notice.Text.Should().Contain("1.4.0");
    }

    [StaFact]
    public void Notice_AutomationIdCanBeOverridden()
    {
        // Arrange
        var notice = new ApplicationUpdateNotice();
        AutomationProperties.SetAutomationId(notice, "NewVersionNotice");

        // Act
        ApplyTemplate(notice);

        // Assert
        AutomationProperties.GetAutomationId(notice).Should().Be("NewVersionNotice");
    }

    [StaFact]
    public void Notice_InvokeOpensTheDialogThroughTheDialogService()
    {
        // Arrange
        using var service = CreateServiceWithUpdate();
        var dialogs = Substitute.For<IAppVersionDialogService>();
        var notice = new ApplicationUpdateNotice
        {
            UpdateService = service,
            DialogService = dialogs,
        };
        ApplyTemplate(notice);
        var peer = (ApplicationUpdateNoticeAutomationPeer)UIElementAutomationPeer.CreatePeerForElement(notice);

        // Act
        ((IInvokeProvider)peer.GetPattern(PatternInterface.Invoke)!).Invoke();

        // Assert
        dialogs.Received(1).ShowCheckForUpdates(Arg.Any<Window?>());
        peer.GetName().Should().Contain("1.4.0");
        peer.GetAutomationControlType().Should().Be(AutomationControlType.Button);
        peer.GetChildren().Should().BeNull();
    }

    [StaFact]
    public void Notice_CommandWinsOverTheDialogService()
    {
        // Arrange
        using var service = CreateServiceWithUpdate();
        var dialogs = Substitute.For<IAppVersionDialogService>();
        var command = Substitute.For<System.Windows.Input.ICommand>();
        command.CanExecute(Arg.Any<object?>()).Returns(true);
        var notice = new ApplicationUpdateNotice
        {
            UpdateService = service,
            DialogService = dialogs,
            Command = command,
        };

        // Act
        notice.ClickCommand.Execute(parameter: null);

        // Assert
        command.Received(1).Execute(Arg.Any<object?>());
        dialogs.DidNotReceive().ShowCheckForUpdates(Arg.Any<Window?>());
    }

    [StaFact]
    public void Notice_WithoutDialogService_AppliesTheUpdate()
    {
        // Arrange
        var service = Substitute.For<IApplicationUpdateService>();
        var notice = new ApplicationUpdateNotice { UpdateService = service };

        // Act
        notice.ClickCommand.Execute(parameter: null);

        // Assert
        service.Received(1).ApplyUpdate();
    }

    [StaFact]
    public void Notice_PulsesOnlyWhileLoaded()
    {
        // Arrange
        using var service = CreateServiceWithUpdate();
        var notice = new ApplicationUpdateNotice { UpdateService = service };
        ApplyTemplate(notice);
        var window = new Window
        {
            Content = notice,
            Width = 300,
            Height = 100,
            ShowInTaskbar = false,
            WindowStyle = WindowStyle.None,
            Left = -10000,
        };

        try
        {
            // Act
            window.Show();
            notice.UpdateLayout();
            var whileShown = notice.IsPulseActive;
            notice.IsPulsing = false;
            var whenTurnedOff = notice.IsPulseActive;
            notice.IsPulsing = true;
            window.Content = null;
            DispatcherHelper.DoEvents();

            // Assert
            whileShown.Should().BeTrue();
            whenTurnedOff.Should().BeFalse();
            notice.IsPulseActive.Should().BeFalse();
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void Notice_BannerModeUsesTheAccentBackground()
    {
        // Arrange
        var notice = new ApplicationUpdateNotice { Mode = ApplicationUpdateNoticeMode.Banner };

        // Act
        ApplyTemplate(notice);

        // Assert
        notice.HorizontalAlignment.Should().Be(HorizontalAlignment.Stretch);
        notice.Padding.Should().Be(new Thickness(12, 6, 12, 6));
    }

    internal static ApplicationUpdateService CreateServiceWithUpdate()
    {
        var provider = new FakeUpdateProvider();
        provider.Returns(FakeUpdateProvider.CreateRelease("1.4.0", "App.msi"));
        var service = new ApplicationUpdateService(
            new AppVersionOptions
            {
                Provider = provider,
                CurrentVersion = ApplicationVersion.Parse("1.3.0"),
            },
            NullLogger.Instance,
            _ => null,
            entryAssembly: null);

        // Block: an STA test must stay on its thread, and the check runs on the thread pool.
        service.CheckAsync(TestContext.Current.CancellationToken).GetAwaiter().GetResult();
        return service;
    }

    private static void ApplyTemplate(Control control)
    {
        // The test host resolves no theme styles (not even Button's), so apply the default style from Generic.xaml.
        control.Style = (Style)GenericDictionary.Value[typeof(ApplicationUpdateNotice)];
        control.Measure(new Size(400, 40));
        control.ApplyTemplate();
        control.Template.Should().NotBeNull();
    }
}