namespace Kandado_LoginSystem.Services.Interfaces;

public interface INavigationService
{
    Task GoToAsync(string route, bool animate = true);
    Task GoBackAsync();
}
