using Kandado_LoginSystem.ViewModels;

namespace Kandado_LoginSystem.Views;

public partial class RegisterPage : ContentPage
{
    private const string AnimName = "TransitionArc";
    private readonly RegisterViewModel _viewModel;
    private bool _animating;

    public RegisterPage(RegisterViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
        _viewModel.TransitionRequested += OnTransitionRequested;
    }

    private double OffscreenY => RootGrid.Height > 0 ? RootGrid.Height : 2400;

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ResetTransition();
        _viewModel.OnAppearing();
        _ = PlayEntranceAsync();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        this.AbortAnimation(AnimName);
    }

    private Task OnTransitionRequested(string direction) => PlayExitAsync();

    private void ResetTransition()
    {
        this.AbortAnimation(AnimName);
        _animating = false;
        TransitionOverlay.InputTransparent = true;
        TransitionOverlay.TranslationY = -OffscreenY;
        ContentRoot.Opacity = 1;
        ContentRoot.TranslationY = 0;
    }

    private async Task PlayEntranceAsync()
    {
        ContentRoot.Opacity = 0;
        ContentRoot.TranslationY = -10;
        await Task.WhenAll(
            ContentRoot.FadeTo(1, 240, Easing.CubicOut),
            ContentRoot.TranslateTo(0, 0, 240, Easing.CubicOut));
    }

    private async Task PlayExitAsync()
    {
        if (_animating)
            return;

        _animating = true;
        try
        {
            TransitionOverlay.InputTransparent = false;
            TransitionOverlay.TranslationY = -OffscreenY;

            await Task.WhenAll(
                TransitionOverlay.TranslateTo(0, 0, 340, Easing.CubicInOut),
                ContentRoot.FadeTo(0, 200, Easing.CubicIn));
        }
        finally
        {
            _animating = false;
        }
    }
}
