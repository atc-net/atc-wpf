namespace Atc.Wpf.Components.Notifications;

/// <summary>
/// A single toast notification shown in a <see cref="ToastNotificationArea"/>, which closes with an animation.
/// </summary>
[SuppressMessage("Design", "CA1062:Validate arguments of public methods", Justification = "OK.")]
[TemplatePart(Name = "PART_CloseButton", Type = typeof(Button))]
[DefaultStyleKey]
public sealed partial class ToastNotification : ContentControl
{
    private TimeSpan closingAnimationTime = TimeSpan.Zero;
    private Action? clickAction;

    /// <summary>
    /// Occurs when closing of the notification starts, before the closing animation runs.
    /// </summary>
    [RoutedEvent(
        RoutingStrategy.Bubble,
        HandlerType = typeof(RoutedEventHandler),
        GenerateRaiseMethod = true)]
    private static readonly RoutedEvent notificationCloseInvoked;

    /// <summary>
    /// Occurs when the notification has closed, after the closing animation has finished.
    /// </summary>
    [RoutedEvent(
        RoutingStrategy.Bubble,
        HandlerType = typeof(RoutedEventHandler),
        GenerateRaiseMethod = true)]
    private static readonly RoutedEvent notificationClosed;

    /// <summary>
    /// Gets or sets a value indicating whether clicking the notification closes it.
    /// A click that a button inside the notification has already handled does not close it.
    /// </summary>
    [DependencyProperty(DefaultValue = false)]
    private bool closeOnClick;

    /// <summary>
    /// Initializes a new instance of the <see cref="ToastNotification"/> class.
    /// </summary>
    public ToastNotification()
    {
        Focusable = false;
        IsTabStop = false;
        Loaded += OnLoaded;
    }

    /// <summary>
    /// Gets or sets what happens when the notification is clicked, or activated with Enter or Space while it has the
    /// focus, or invoked through UI Automation; the notification closes after it. A toast with an action is a tab stop.
    /// </summary>
    public Action? ClickAction
    {
        get => clickAction;
        set
        {
            clickAction = value;
            Focusable = value is not null;
            IsTabStop = value is not null;
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether the notification is closing.
    /// </summary>
    public bool IsClosing { get; set; }

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        if (GetTemplateChild("PART_CloseButton") is Button closeButton)
        {
            // A re-templated toast can get the same button again: subscribe once.
            closeButton.Click -= OnCloseButtonOnClick;
            closeButton.Click += OnCloseButtonOnClick;
        }

        var storyboards = Template.Triggers
            .OfType<EventTrigger>()
            .FirstOrDefault(x => x.RoutedEvent == NotificationCloseInvokedEvent)?
            .Actions
            .OfType<BeginStoryboard>()
            .Select(a => a.Storyboard)
            .Where(x => x is not null);

        closingAnimationTime = GetClosingAnimationTime(storyboards ?? []);
    }

    /// <summary>
    /// How long the closing storyboards run: the notification is removed when the longest has ended. A storyboard
    /// without animations takes no time, an animation without a duration WPF's one second, and one that runs
    /// forever is not waited for.
    /// </summary>
    internal static TimeSpan GetClosingAnimationTime(
        IEnumerable<Storyboard> storyboards)
        => storyboards
            .Select(GetEnd)
            .DefaultIfEmpty(TimeSpan.Zero)
            .Max();

    /// <summary>
    /// When a timeline ends, counted from when its parent begins.
    /// </summary>
    private static TimeSpan GetEnd(Timeline timeline)
    {
        if (timeline.BeginTime is not { } begin)
        {
            // A timeline without a begin time never runs.
            return TimeSpan.Zero;
        }

        if (timeline.Duration.HasTimeSpan)
        {
            return begin + timeline.Duration.TimeSpan;
        }

        if (timeline.Duration == Duration.Forever)
        {
            return TimeSpan.Zero;
        }

        return timeline switch
        {
            TimelineGroup group => begin + group.Children
                .Select(GetEnd)
                .DefaultIfEmpty(TimeSpan.Zero)
                .Max(),
            AnimationTimeline => begin + TimeSpan.FromSeconds(1),
            _ => begin,
        };
    }

    /// <summary>
    /// Closes the notification with animation. Fire-and-forget wrapper for <see cref="CloseAsync"/>.
    /// </summary>
    public void Close()
        => _ = CloseAsync();

    /// <summary>
    /// Closes the notification with animation asynchronously.
    /// </summary>
    /// <returns>A task that completes when the notification is fully closed.</returns>
    public async Task CloseAsync()
    {
        if (IsClosing)
        {
            return;
        }

        IsClosing = true;

        RaiseNotificationCloseInvoked();
        await Task.Delay(closingAnimationTime).ConfigureAwait(true);
        RaiseNotificationClosed();
    }

    /// <summary>
    /// What a screen reader says for a toast: "Warning: Porch. Connection lost" for a
    /// <see cref="ToastNotificationContent"/>, the text for a text, and nothing for other content.
    /// </summary>
    internal static string GetAnnouncement(object? content)
    {
        switch (content)
        {
            case ToastNotificationContent toastContent:
            {
                var builder = new StringBuilder();
                builder
                    .Append(ToastNotificationRecordText.TypeText(toastContent.Type))
                    .Append(": ")
                    .Append(toastContent.Title);

                if (!string.IsNullOrWhiteSpace(toastContent.Message))
                {
                    builder.Append(". ").Append(toastContent.Message);
                }

                return builder.ToString();
            }

            case string text:
                return text;

            default:
                return string.Empty;
        }
    }

    /// <inheritdoc />
    protected override AutomationPeer? OnCreateAutomationPeer()
        => clickAction is null
            ? base.OnCreateAutomationPeer()
            : new ToastNotificationAutomationPeer(this);

    /// <inheritdoc />
    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        base.OnMouseLeftButtonDown(e);

        if (e.Handled)
        {
            return;
        }

        if (clickAction is not null)
        {
            Activate();
        }
        else if (CloseOnClick)
        {
            Close();
        }
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (e.Handled ||
            clickAction is null ||
            e.Key is not (Key.Enter or Key.Space))
        {
            return;
        }

        e.Handled = true;
        Activate();
    }

    /// <summary>
    /// Runs the <see cref="ClickAction"/> and closes the notification.
    /// </summary>
    internal void Activate()
    {
        if (clickAction is null || IsClosing)
        {
            return;
        }

        clickAction.Invoke();
        Close();
    }

    /// <summary>
    /// Completes when the notification has been shown for <paramref name="expirationTime"/>, or when it starts closing.
    /// With <paramref name="pauseOnHover"/>, the time does not run while the mouse is over the notification.
    /// </summary>
    /// <param name="expirationTime">How long the notification is shown.</param>
    /// <param name="pauseOnHover">Whether the time stops running while the mouse is over the notification.</param>
    /// <returns>A task that completes when the notification has expired.</returns>
    internal Task WaitForExpiryAsync(
        TimeSpan expirationTime,
        bool pauseOnHover)
        => new ToastNotificationExpiry(this, expirationTime, pauseOnHover).Task;

    /// <summary>
    /// Tells a screen reader about the toast once, when it appears; it does not take the focus. The toast has no
    /// automation peer of its own (its title and close button are children of the area to UI Automation), so the
    /// notification is raised from its close button.
    /// </summary>
    private void OnLoaded(
        object sender,
        RoutedEventArgs e)
    {
        Loaded -= OnLoaded;

        var announcement = GetAnnouncement(Content);
        if (announcement.Length == 0 ||
            GetTemplateChild("PART_CloseButton") is not UIElement closeButton ||
            UIElementAutomationPeer.CreatePeerForElement(closeButton) is not { } peer)
        {
            return;
        }

        peer.RaiseNotificationEvent(
            AutomationNotificationKind.Other,
            AutomationNotificationProcessing.ImportantAll,
            announcement,
            "AtcToastNotification");
    }

    private void OnCloseButtonOnClick(
        object sender,
        RoutedEventArgs args)
    {
        if (sender is not Button button)
        {
            return;
        }

        button.Click -= OnCloseButtonOnClick;
        Close();
    }
}