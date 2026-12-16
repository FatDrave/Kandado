namespace Kandado_LoginSystem.Helpers;

/// <summary>
/// Listens to the ViewModel ShakeRequested event and shakes the page content.
/// Attach in XAML: ContentPage.Behaviors > ShakeBehavior.
/// </summary>
public sealed class ShakeBehavior : Behavior<ContentPage>
{
    private ContentPage? _page;
    private IShakeSource? _source;

    protected override void OnAttachedTo(ContentPage bindable)
    {
        base.OnAttachedTo(bindable);
        _page = bindable;
        bindable.BindingContextChanged += OnBindingContextChanged;
        BindingContext = bindable.BindingContext;
    }

    protected override void OnDetachingFrom(ContentPage bindable)
    {
        bindable.BindingContextChanged -= OnBindingContextChanged;
        DetachSource();
        _page = null;
        base.OnDetachingFrom(bindable);
    }

    private void OnBindingContextChanged(object? sender, EventArgs e)
    {
        if (_page is null)
            return;

        BindingContext = _page.BindingContext;
        AttachSource(_page.BindingContext as IShakeSource);
    }

    private void AttachSource(IShakeSource? source)
    {
        if (ReferenceEquals(_source, source))
            return;

        DetachSource();
        _source = source;
        if (_source is not null)
            _source.ShakeRequested += OnShakeRequested;
    }

    private void DetachSource()
    {
        if (_source is not null)
            _source.ShakeRequested -= OnShakeRequested;
        _source = null;
    }

    private async void OnShakeRequested(object? sender, EventArgs e)
    {
        var target = _page?.Content as VisualElement;
        if (target is null)
            return;

        try
        {
            await target.TranslateTo(-14, 0, 40, Easing.Linear);
            await target.TranslateTo(14, 0, 60, Easing.Linear);
            await target.TranslateTo(-10, 0, 50, Easing.Linear);
            await target.TranslateTo(10, 0, 50, Easing.Linear);
            await target.TranslateTo(-5, 0, 40, Easing.Linear);
            await target.TranslateTo(0, 0, 40, Easing.Linear);
        }
        catch
        {
            target.TranslationX = 0;
        }
    }
}
