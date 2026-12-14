namespace Atc.Wpf.Sample.SamplesWpf.Navigation;

public sealed class HomeViewModel : ViewModelBase, INavigationAware
{
    private string message = "Welcome to the Navigation Demo!";
    private int shownCount;

    public string Message
    {
        get => message;
        set
        {
            message = value;
            RaisePropertyChanged();
        }
    }

    public void OnNavigatedTo(NavigationParameters? parameters)
    {
        // The service keeps this view model, so the count goes on when Home is shown again by Back, Forward or the Home button
        shownCount++;
        Message = $"Welcome to the Navigation Demo! This view model has been shown {shownCount} time(s).";
    }

    public void OnNavigatedFrom()
    {
        // Clean up if needed
    }
}