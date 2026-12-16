using Kandado_LoginSystem.Services.Interfaces;

namespace Kandado_LoginSystem.Services;

public sealed class NavigationService : INavigationService
{
    public Task GoToAsync(string route) => Shell.Current.GoToAsync(route);

    public Task GoBackAsync() => Shell.Current.GoToAsync("..");
}
