using Microsoft.Maui.Networking;

namespace SalesSmartApp.Services.Network
{
    public static class NetworkHelper
    {
        public static bool IsConnected()
        {
            return Connectivity.Current.NetworkAccess == NetworkAccess.Internet;
        }
    }
}
