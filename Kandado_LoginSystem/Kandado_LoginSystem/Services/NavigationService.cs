using Kandado_LoginSystem.Services.Interfaces;

namespace Kandado_LoginSystem.Services;

public sealed class NavigationService : INavigationService
{
    public Task GoToAsync(string route, bool animate = true) => Shell.Current.GoToAsync(route, animate);

    public Task GoBackAsync() => Shell.Current.GoToAsync("..");
}
