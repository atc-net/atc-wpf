namespace Atc.Wpf.Sample.SamplesWpfComponents.Progressing;

public partial class SplashWindowView
{
    private readonly SplashWindowViewModel viewModel;

    public SplashWindowView()
    {
        InitializeComponent();

        CustomView.Style = SplashWindowViewModel.LoadSampleLook();

        viewModel = (SplashWindowViewModel)DataContext;
        viewModel.PropertyChanged += (_, _) => UpdateGallery();
        UpdateGallery();
    }

    private void UpdateGallery()
    {
        foreach (var view in new[] { CardView, HeroView, SideView, MinimalView, CustomView })
        {
            viewModel.ApplyTo(view);
        }
    }
}