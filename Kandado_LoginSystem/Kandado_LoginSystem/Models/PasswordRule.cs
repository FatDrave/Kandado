using CommunityToolkit.Mvvm.ComponentModel;

namespace Kandado_LoginSystem.Models;

public partial class PasswordRule : ObservableObject
{
    public PasswordRule(string text)
    {
        Text = text;
    }

    public string Text { get; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Symbol))]
    private bool _isMet;

    public string Symbol => IsMet ? "✓" : "○";
}
