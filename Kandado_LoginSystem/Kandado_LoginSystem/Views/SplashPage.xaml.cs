using Kandado_LoginSystem.ViewModels;

namespace Kandado_LoginSystem.Views;

public partial class SplashPage : ContentPage
{
    private readonly SplashViewModel _viewModel;
    private CancellationTokenSource? _animCts;

    public SplashPage(SplashViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _animCts?.Cancel();
        var cts = new CancellationTokenSource();
        _animCts = cts;
        _ = AnimateAsync(cts.Token);
        _ = _viewModel.StartAsync();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _animCts?.Cancel();
    }

    private async Task AnimateAsync(CancellationToken ct)
    {
        try
        {
            LogoImage.Opacity = 0;
            LogoImage.Scale = 0.84;
            BrandLabel.Opacity = 0;
            BrandLabel.TranslationY = 12;
            Tagline.Opacity = 0;
            Tagline.TranslationY = 12;

            // Clean entrance: the logo fades and settles softly, then the text follows.
            await Task.WhenAll(
                LogoImage.FadeTo(1, 420, Easing.CubicOut),
                LogoImage.ScaleTo(1, 640, Easing.CubicOut));

            if (ct.IsCancellationRequested)
                return;

            await Task.WhenAll(
                BrandLabel.FadeTo(1, 280, Easing.CubicOut),
                BrandLabel.TranslateTo(0, 0, 280, Easing.CubicOut),
                Tagline.FadeTo(1, 320, Easing.CubicOut),
                Tagline.TranslateTo(0, 0, 320, Easing.CubicOut));
        }
        catch (OperationCanceledException)
        {
        }
    }
}
