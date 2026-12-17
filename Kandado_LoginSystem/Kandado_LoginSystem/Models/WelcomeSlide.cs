namespace Kandado_LoginSystem.Models;

public sealed class WelcomeSlide
{
    public WelcomeSlide(string image, string title, string body)
    {
        Image = image;
        Title = title;
        Body = body;
    }

    public string Image { get; }
    public string Title { get; }
    public string Body { get; }
}
