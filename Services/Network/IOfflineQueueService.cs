using SalesSmartApp.Models;

namespace SalesSmartApp.Services
{
    public interface IOfflineQueueService
    {
        Task EnqueueAsync(string apiUrl, string method, object payload);

        Task<List<OfflineRequest>> GetPendingAsync();

        Task MarkAsSyncedAsync(int id);
        Task MarkAsFailedAsync(int id);

        Task UpdateRetryAsync(OfflineRequest request);
    }
}
