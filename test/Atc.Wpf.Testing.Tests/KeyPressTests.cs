namespace Atc.Wpf.Testing.Tests;

public sealed class KeyPressTests
{
    [Fact]
    public void A_press_raises_the_preview_and_then_the_key_down()
    {
        // Act
        var (seen, handled) = StaRunner.Run(() =>
        {
            var events = new List<string>();
            var target = new Border { Focusable = true };
            target.PreviewKeyDown += (_, e) => events.Add("Preview " + e.Key);
            target.KeyDown += (_, e) => events.Add("Down " + e.Key);
            using var host = OffScreenHost.Show(target, new OffScreenHostOptions { IncludeAtcStyles = false });
            return (events, KeyPress.Send(target, Key.Enter));
        });

        // Assert
        seen.Should().Equal("Preview Return", "Down Return");
        handled.Should().BeFalse();
    }

    [Fact]
    public void A_handled_preview_stops_the_key_down()
    {
        // Act
        var (seen, handled) = StaRunner.Run(() =>
        {
            var events = new List<string>();
            var target = new Border();
            target.PreviewKeyDown += (_, e) => e.Handled = true;
            target.KeyDown += (_, _) => events.Add("Down");
            return (events, KeyPress.Send(target, Key.Escape));
        });

        // Assert
        seen.Should().BeEmpty();
        handled.Should().BeTrue();
    }

    [Fact]
    public void A_key_event_can_be_made_for_an_element_that_is_not_shown()
    {
        // Act
        var (key, routedEvent, source) = StaRunner.Run(() =>
        {
            var args = KeyPress.CreateArgs(Keyboard.KeyUpEvent, Key.F2);
            return (args.Key, args.RoutedEvent, args.InputSource);
        });

        // Assert
        key.Should().Be(Key.F2);
        routedEvent.Should().BeSameAs(Keyboard.KeyUpEvent);
        source.Should().NotBeNull();
    }
}