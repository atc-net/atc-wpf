namespace Atc.Wpf.Controls.Tests.DataDisplay;

[Collection(nameof(PackResourceTestGroup))]
public sealed class CardTests
{
    private const string Dictionary = "DataDisplay/Card.xaml";

    /// <summary>
    /// An invisible shadow still makes WPF draw the card in an extra pass (and left marks in pictures of it).
    /// </summary>
    [StaFact]
    public void Card_AtElevationZero_HasNoEffect()
    {
        var card = new Card { Header = "Track", Content = "Track colour", Elevation = 0 };
        var window = Show(card);

        try
        {
            Assert.Null(card.Effect);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(1, 3.0)]
    [InlineData(2, 6.0)]
    [InlineData(5, 16.0)]
    public void Card_AboveElevationZero_HasTheShadowOfItsLevel(
        int elevation,
        double blurRadius)
    {
        var card = new Card { Header = "Track", Content = "Track colour", Elevation = elevation };
        var window = Show(card);

        try
        {
            var shadow = Assert.IsType<DropShadowEffect>(card.Effect);
            Assert.Equal(blurRadius, shadow.BlurRadius);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void Card_HasAPeer_WithItsAutomationId_AndItsContentUnderIt()
    {
        var inside = new Button { Content = "Apply" };
        AutomationProperties.SetAutomationId(inside, "Inside");
        var card = new Card { Header = "Display name", Content = inside };
        AutomationProperties.SetAutomationId(card, "Section");
        var host = new StackPanel { Children = { card } };
        var window = ThemedHost.Show(host, Dictionary, (typeof(Card), "AtcApps.Styles.Card"));

        try
        {
            var peer = UIElementAutomationPeer.CreatePeerForElement(card);

            Assert.IsType<CardAutomationPeer>(peer);
            Assert.Equal(AutomationControlType.Group, peer.GetAutomationControlType());
            Assert.Equal("Section", peer.GetAutomationId());
            Assert.Equal("Display name", peer.GetName());
            Assert.Equal(nameof(Card), peer.GetClassName());
            Assert.Contains(Descendants(peer), x => x.GetAutomationId() == "Inside");

            // The window sees the card, not the button directly
            var windowPeer = UIElementAutomationPeer.CreatePeerForElement(window);
            Assert.DoesNotContain(Descendants(windowPeer).Where(x => x != peer && !Descendants(peer).Contains(x)), x => x.GetAutomationId() == "Inside");
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void Card_NamedInXaml_KeepsItsName()
    {
        var card = new Card { Header = "Display name" };
        AutomationProperties.SetName(card, "Track name");
        var window = Show(card);

        try
        {
            Assert.Equal("Track name", UIElementAutomationPeer.CreatePeerForElement(card).GetName());
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void ExpandableCard_OffersExpandCollapse_FollowingIsExpanded()
    {
        var card = new Card { Header = "Display name", Content = "Text", IsExpandable = true };
        var window = Show(card);

        try
        {
            var peer = UIElementAutomationPeer.CreatePeerForElement(card);
            var expandCollapse = Assert.IsAssignableFrom<IExpandCollapseProvider>(peer.GetPattern(PatternInterface.ExpandCollapse));

            Assert.Equal(ExpandCollapseState.Expanded, expandCollapse.ExpandCollapseState);

            expandCollapse.Collapse();
            Assert.False(card.IsExpanded);
            Assert.Equal(ExpandCollapseState.Collapsed, expandCollapse.ExpandCollapseState);

            expandCollapse.Expand();
            Assert.True(card.IsExpanded);

            card.IsExpanded = false;
            Assert.Equal(ExpandCollapseState.Collapsed, expandCollapse.ExpandCollapseState);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void CardThatDoesNotFold_OffersNoExpandCollapse()
    {
        var card = new Card { Header = "Display name", Content = "Text" };
        var window = Show(card);

        try
        {
            Assert.Null(UIElementAutomationPeer.CreatePeerForElement(card).GetPattern(PatternInterface.ExpandCollapse));
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void ExpandableCard_TheToggleIsNamedAfterTheCard()
    {
        var card = new Card { Header = "Display name", Content = "Text", IsExpandable = true };
        var window = Show(card);

        try
        {
            var toggle = Descendants(UIElementAutomationPeer.CreatePeerForElement(card))
                .Single(x => x.GetAutomationId() == "CardExpanderToggle");

            Assert.Equal(AutomationControlType.Button, toggle.GetAutomationControlType());
            Assert.Equal("Display name", toggle.GetName());
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void Rendering_AndFolding_LogsNoBindingErrors()
    {
        using var trace = BindingTraceCapture.Start();
        var card = new Card { Header = "Display name", Content = "Text", Footer = "Footer", IsExpandable = true };
        var window = Show(card);

        try
        {
            card.IsExpanded = false;
            card.IsExpanded = true;
            card.Elevation = 0;
            ThemedHost.Pump();

            Assert.True(
                trace.Events.Count == 0,
                string.Join(Environment.NewLine, trace.Events.Select(x => $"{x.Id}: {x.Message}")));
        }
        finally
        {
            window.Close();
        }
    }

    private static List<AutomationPeer> Descendants(AutomationPeer peer)
    {
        var result = new List<AutomationPeer>();

        foreach (var child in peer.GetChildren() ?? [])
        {
            result.Add(child);
            result.AddRange(Descendants(child));
        }

        return result;
    }

    private static Window Show(Card card)
        => ThemedHost.Show(card, Dictionary, (typeof(Card), "AtcApps.Styles.Card"));
}