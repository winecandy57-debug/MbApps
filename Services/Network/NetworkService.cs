using Microsoft.Maui.Networking;

namespace SalesSmartApp.Services.Network
{
    public class NetworkService : INetworkService
    {
        public bool IsOnline()
        {
            return Connectivity.Current.NetworkAccess == NetworkAccess.Internet;
        }
    }
}
