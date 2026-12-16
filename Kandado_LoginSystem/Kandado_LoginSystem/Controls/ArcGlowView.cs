using Kandado_LoginSystem.Helpers;
using Microsoft.Maui.Controls.Shapes;

namespace Kandado_LoginSystem.Controls;

/// <summary>
/// GraphicsView that shows the dark arc with a green glow at the top or bottom edge.
/// </summary>
public sealed class ArcGlowView : GraphicsView
{
    public static readonly BindableProperty PositionProperty = BindableProperty.Create(
        nameof(Position), typeof(ArcPosition), typeof(ArcGlowView), ArcPosition.Bottom,
        propertyChanged: (bindable, _, _) => ((ArcGlowView)bindable).UpdateDrawable());

    public ArcGlowView()
    {
        InputTransparent = true;
        BackgroundColor = Colors.Transparent;
        Drawable = new ArcGlowDrawable();
    }

    public ArcPosition Position
    {
        get => (ArcPosition)GetValue(PositionProperty);
        set => SetValue(PositionProperty, value);
    }

    private void UpdateDrawable()
    {
        if (Drawable is ArcGlowDrawable drawable)
            drawable.Position = Position;
        Invalidate();
    }
}
