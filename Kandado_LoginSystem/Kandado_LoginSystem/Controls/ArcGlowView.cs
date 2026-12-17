using Kandado_LoginSystem.Helpers;

namespace Kandado_LoginSystem.Controls;

/// <summary>
/// GraphicsView that shows the dark arc with a gradient green glow at the top or bottom edge.
/// The glow follows the light/dark theme and breathes slowly while the view is on screen.
/// </summary>
public sealed class ArcGlowView : GraphicsView
{
    private readonly ArcGlowDrawable _drawable = new();
    private IDispatcherTimer? _timer;
    private DateTime _start;
    private bool _themeHooked;
    private bool _isDark;

    public static readonly BindableProperty PositionProperty = BindableProperty.Create(
        nameof(Position), typeof(ArcPosition), typeof(ArcGlowView), ArcPosition.Bottom,
        propertyChanged: (bindable, _, _) => ((ArcGlowView)bindable).UpdateDrawable());

    public ArcGlowView()
    {
        InputTransparent = true;
        BackgroundColor = Colors.Transparent;
        Drawable = _drawable;

        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    public ArcPosition Position
    {
        get => (ArcPosition)GetValue(PositionProperty);
        set => SetValue(PositionProperty, value);
    }

    private void UpdateDrawable()
    {
        _drawable.Position = Position;
        Invalidate();
    }

    private void OnLoaded(object? sender, EventArgs e)
    {
        ApplyTheme();

        if (!_themeHooked && Application.Current is not null)
        {
            Application.Current.RequestedThemeChanged += OnThemeChanged;
            _themeHooked = true;
        }

        _start = DateTime.UtcNow;
        if (_timer is null)
        {
            _timer = Dispatcher.CreateTimer();
            _timer.Interval = TimeSpan.FromMilliseconds(33);
            _timer.Tick += OnTick;
        }

        _timer.Start();
    }

    private void OnUnloaded(object? sender, EventArgs e)
    {
        _timer?.Stop();

        if (_themeHooked && Application.Current is not null)
        {
            Application.Current.RequestedThemeChanged -= OnThemeChanged;
            _themeHooked = false;
        }
    }

    private void OnThemeChanged(object? sender, AppThemeChangedEventArgs e) => ApplyTheme();

    private void OnTick(object? sender, EventArgs e)
    {
        // Follow theme changes even if the platform event is missed.
        if ((Application.Current?.RequestedTheme == AppTheme.Dark) != _isDark)
            ApplyTheme();

        _drawable.Phase = (float)(DateTime.UtcNow - _start).TotalSeconds;
        Invalidate();
    }

    private void ApplyTheme()
    {
        var dark = Application.Current?.RequestedTheme == AppTheme.Dark;
        _isDark = dark;

        _drawable.ArcColor = Color.FromArgb("#0F172A");
        _drawable.GlowColor = Color.FromArgb(dark ? "#22C55E" : "#16A34A");
        _drawable.EdgeColor = Color.FromArgb(dark ? "#4ADE80" : "#22C55E");
        _drawable.GlowStrength = dark ? 0.85f : 0.70f;
        Invalidate();
    }
}
