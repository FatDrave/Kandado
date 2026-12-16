using Microsoft.Maui.Graphics;

namespace Kandado_LoginSystem.Helpers;

public enum ArcPosition
{
    Top,
    Bottom
}

/// <summary>
/// Draws the dark arc with a green glow along its curved edge (login/register screens).
/// </summary>
public sealed class ArcGlowDrawable : IDrawable
{
    public ArcPosition Position { get; set; } = ArcPosition.Bottom;
    public Color ArcColor { get; set; } = Color.FromArgb("#0F172A");
    public Color GlowColor { get; set; } = Color.FromArgb("#16A34A");

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        var w = dirtyRect.Width;
        var h = dirtyRect.Height;
        if (w <= 0 || h <= 0)
            return;

        var ew = w * 1.45f;
        var eh = h * 1.95f;

        RectF ellipse;
        if (Position == ArcPosition.Bottom)
        {
            // Dome rises from the bottom edge.
            var top = h * 0.04f;
            ellipse = new RectF((w - ew) / 2f, top, ew, eh);
        }
        else
        {
            // Dome hangs from the top edge.
            var bottom = h * 0.96f;
            ellipse = new RectF((w - ew) / 2f, bottom - eh, ew, eh);
        }

        canvas.SaveState();
        canvas.ClipRectangle(dirtyRect);
        canvas.Antialias = true;

        // Soft glow layers along the curve.
        canvas.StrokeColor = GlowColor.WithAlpha(0.10f);
        canvas.StrokeSize = 28;
        canvas.DrawEllipse(ellipse);

        canvas.StrokeColor = GlowColor.WithAlpha(0.22f);
        canvas.StrokeSize = 18;
        canvas.DrawEllipse(ellipse);

        canvas.StrokeColor = GlowColor.WithAlpha(0.50f);
        canvas.StrokeSize = 10;
        canvas.DrawEllipse(ellipse);

        canvas.StrokeColor = GlowColor;
        canvas.StrokeSize = 3.5f;
        canvas.DrawEllipse(ellipse);

        // Dark fill on top of the inner part of the glow.
        canvas.FillColor = ArcColor;
        canvas.FillEllipse(ellipse);

        canvas.RestoreState();
    }
}
