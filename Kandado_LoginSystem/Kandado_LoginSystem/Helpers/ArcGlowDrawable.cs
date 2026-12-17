using Microsoft.Maui.Graphics;

namespace Kandado_LoginSystem.Helpers;

public enum ArcPosition
{
    Top,
    Bottom
}

/// <summary>
/// Draws a full-width dark dome with a soft green glow along its curved edge.
/// The glow is a real gradient: theme green at the arc edge, then it fades
/// smoothly to transparent so it blends into the page background.
/// The glow breathes slowly when <see cref="Phase"/> changes.
/// </summary>
public sealed class ArcGlowDrawable : IDrawable
{
    public ArcPosition Position { get; set; } = ArcPosition.Bottom;
    public Color ArcColor { get; set; } = Color.FromArgb("#0F172A");
    public Color GlowColor { get; set; } = Color.FromArgb("#16A34A");
    public Color EdgeColor { get; set; } = Color.FromArgb("#22C55E");

    /// <summary>Peak glow opacity at the arc edge (0..1).</summary>
    public float GlowStrength { get; set; } = 0.5f;

    /// <summary>Time in seconds, used for the slow breathing pulse.</summary>
    public float Phase { get; set; }

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        var w = dirtyRect.Width;
        var h = dirtyRect.Height;
        if (w <= 0 || h <= 0)
            return;

        // Slow, calm pulse (period about 3.3 s).
        var pulse = 0.82f + 0.18f * MathF.Sin(Phase * 1.9f);

        // The dark dome edge stays fixed. Only the glow grows and shrinks.
        var baseGlow = MathF.Min(30f, h * 0.20f);
        var apex = baseGlow + 4f;
        var glowWidth = baseGlow * (0.88f + 0.12f * pulse);

        // Wide, tall ellipse: the visible cap forms the arc.
        var rx = w * 0.9f;
        var ry = h * 1.2f;
        var cy = Position == ArcPosition.Bottom
            ? apex + ry
            : (h - apex) - ry;

        // Outer glow ellipse: base ellipse scaled up so the glow wraps the edge evenly.
        var outer = 1f + (glowWidth / ry);
        var edge = 1f / outer;
        var peak = GlowStrength * pulse;

        canvas.SaveState();
        canvas.ClipRectangle(dirtyRect);
        canvas.Antialias = true;

        // 1) Gradient glow: green at the arc edge, fading to transparent.
        var stops = new PaintGradientStop[]
        {
            new PaintGradientStop(0f, GlowColor.WithAlpha(0f)),
            new PaintGradientStop(edge, GlowColor.WithAlpha(peak)),
            new PaintGradientStop(edge + ((1f - edge) * 0.22f), GlowColor.WithAlpha(peak * 0.55f)),
            new PaintGradientStop(edge + ((1f - edge) * 0.50f), GlowColor.WithAlpha(peak * 0.22f)),
            new PaintGradientStop(edge + ((1f - edge) * 0.78f), GlowColor.WithAlpha(peak * 0.07f)),
            new PaintGradientStop(1f, GlowColor.WithAlpha(0f))
        };
        var glowPaint = new RadialGradientPaint(stops, new Point(0.5f, 0.5f), 0.5f);

        canvas.SaveState();
        canvas.Translate(w / 2f, cy);
        canvas.Scale(rx * outer, ry * outer);
        canvas.SetFillPaint(glowPaint, new RectF(-1f, -1f, 2f, 2f));
        canvas.FillCircle(0f, 0f, 1f);
        canvas.RestoreState();

        // 2) Dark dome fill.
        canvas.FillColor = ArcColor;
        canvas.FillEllipse(w / 2f - rx, cy - ry, rx * 2f, ry * 2f);
        if (Position == ArcPosition.Bottom)
            canvas.FillRectangle(0f, cy, w, h - cy + 1f);
        else
            canvas.FillRectangle(0f, -1f, w, cy + 1f);

        // 3) Soft crisp edge on top of the glow.
        canvas.StrokeColor = EdgeColor.WithAlpha(0.35f);
        canvas.StrokeSize = 5f;
        canvas.DrawEllipse(w / 2f - rx, cy - ry, rx * 2f, ry * 2f);

        canvas.StrokeColor = EdgeColor;
        canvas.StrokeSize = 2.2f;
        canvas.DrawEllipse(w / 2f - rx, cy - ry, rx * 2f, ry * 2f);

        canvas.RestoreState();
    }
}
