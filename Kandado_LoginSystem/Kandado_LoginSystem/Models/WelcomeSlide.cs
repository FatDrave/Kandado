namespace Kandado_LoginSystem.Models;

public sealed class WelcomeSlide
{
    public WelcomeSlide(string glyph, string title, string body)
    {
        Glyph = glyph;
        Title = title;
        Body = body;
    }

    public string Glyph { get; }
    public string Title { get; }
    public string Body { get; }
}
