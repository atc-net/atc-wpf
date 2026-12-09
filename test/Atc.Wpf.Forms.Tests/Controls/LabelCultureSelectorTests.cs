namespace Atc.Wpf.Forms.Tests.Controls;

public sealed class LabelCultureSelectorTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaFact]
    public void LabelCountrySelector_SwitchesUiCulture_IsOffByDefaultLikeCountrySelector()
    {
        var sut = new LabelCountrySelector();

        Assert.False(sut.SwitchesUiCulture);
        Assert.Equal(new CountrySelector().SwitchesUiCulture, sut.SwitchesUiCulture);
    }

    [StaFact]
    public void The_old_name_UpdateUiCultureOnChangeEvent_still_sets_SwitchesUiCulture()
    {
#pragma warning disable CS0618 // The name released in 5.2.0, tested on purpose.
        var country = new LabelCountrySelector { UpdateUiCultureOnChangeEvent = true };
        var language = new LabelLanguageSelector { UpdateUiCultureOnChangeEvent = false };

        Assert.True(country.SwitchesUiCulture);
        Assert.False(language.SwitchesUiCulture);
        Assert.False(language.UpdateUiCultureOnChangeEvent);
#pragma warning restore CS0618
    }

    [StaFact]
    public void LabelLanguageSelector_SwitchesUiCulture_IsOnByDefaultLikeLanguageSelector()
    {
        var sut = new LabelLanguageSelector();

        Assert.True(sut.SwitchesUiCulture);
        Assert.Equal(new LanguageSelector().SwitchesUiCulture, sut.SwitchesUiCulture);
    }

    [StaFact]
    public void LabelCountrySelector_SwitchesUiCulture_IsBoundToTheInnerSelector()
    {
        var sut = new LabelCountrySelector();

        var binding = BindingOperations.GetBinding(
            FindLogicalChild<CountrySelector>(sut),
            CountrySelector.SwitchesUiCultureProperty);

        Assert.NotNull(binding);
        Assert.Equal(nameof(LabelCountrySelector.SwitchesUiCulture), binding.Path.Path);
        Assert.Equal(typeof(LabelCountrySelector), binding.RelativeSource.AncestorType);
    }

    [StaFact]
    public void LabelLanguageSelector_SwitchesUiCulture_IsBoundToTheInnerSelector()
    {
        var sut = new LabelLanguageSelector();

        var binding = BindingOperations.GetBinding(
            FindLogicalChild<LanguageSelector>(sut),
            LanguageSelector.SwitchesUiCultureProperty);

        Assert.NotNull(binding);
        Assert.Equal(nameof(LabelLanguageSelector.SwitchesUiCulture), binding.Path.Path);
        Assert.Equal(typeof(LabelLanguageSelector), binding.RelativeSource.AncestorType);
    }

    private static T FindLogicalChild<T>(DependencyObject parent)
        where T : DependencyObject
        => TryFindLogicalChild<T>(parent)
           ?? throw new InvalidOperationException($"No {typeof(T).Name} found.");

    private static T? TryFindLogicalChild<T>(DependencyObject parent)
        where T : DependencyObject
    {
        foreach (var child in LogicalTreeHelper.GetChildren(parent).OfType<DependencyObject>())
        {
            if (child is T match)
            {
                return match;
            }

            var found = TryFindLogicalChild<T>(child);
            if (found is not null)
            {
                return found;
            }
        }

        return null;
    }
}