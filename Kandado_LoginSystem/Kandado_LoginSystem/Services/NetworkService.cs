using Kandado_LoginSystem.Services.Interfaces;

namespace Kandado_LoginSystem.Services;

public sealed class NetworkService : INetworkService
{
    public bool IsInternetAvailable => Connectivity.Current.NetworkAccess == NetworkAccess.Internet;
}
