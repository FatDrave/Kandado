using Kandado_LoginSystem.Services.Interfaces;

namespace Kandado_LoginSystem.Services;

public sealed class DialogService : IDialogService
{
    public Task AlertAsync(string title, string message, string ok = "OK")
    {
        var page = Shell.Current?.CurrentPage ?? Application.Current?.Windows.FirstOrDefault()?.Page;
        return page is null ? Task.CompletedTask : page.DisplayAlert(title, message, ok);
    }
}
