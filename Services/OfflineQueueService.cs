using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using SalesSmartApp.Models;
using SalesSmartApp.SqlLiteDB;

namespace SalesSmartApp.Services
{
    public class OfflineQueueService : IOfflineQueueService
    {
        private readonly SqliteDbContext _context;

        public OfflineQueueService(SqliteDbContext context)
        {
            _context = context;
        }

        public async Task EnqueueAsync(string apiUrl, string method, object payload)
        {
            var request = new OfflineRequest
            {
                ApiUrl = apiUrl,
                HttpMethod = method,
                PayloadJson = JsonConvert.SerializeObject(payload),
                Status = SyncStatus.Pending,
                CreatedOn = DateTime.UtcNow
            };

            _context.OfflineRequests.Add(request);
            await _context.SaveChangesAsync();
        }

        public async Task<List<OfflineRequest>> GetPendingAsync()
        {
            return await _context.OfflineRequests
                .Where(x => x.Status == SyncStatus.Pending)
                .OrderBy(x => x.CreatedOn)
                .ToListAsync();
        }

        public async Task MarkAsSyncedAsync(int id)
        {
            var item = await _context.OfflineRequests.FindAsync(id);
            if (item == null) return;

            item.Status = SyncStatus.Synced;
            await _context.SaveChangesAsync();
        }

        public async Task MarkAsFailedAsync(int id)
        {
            var item = await _context.OfflineRequests.FindAsync(id);
            if (item == null) return;

            item.Status = SyncStatus.Failed;
            await _context.SaveChangesAsync();
        }

        public async Task UpdateRetryAsync(OfflineRequest request)
        {
            _context.OfflineRequests.Update(request);
            await _context.SaveChangesAsync();
        }
    }
}
