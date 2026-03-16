namespace SalesSmartApp.Models
{
    public class OfflineRequest
    {
        public int Id { get; set; }

        public string ApiUrl { get; set; } = string.Empty;

        // ✅ ADD THIS
        public string HttpMethod { get; set; } = "POST";

        public string PayloadJson { get; set; } = string.Empty;

        public SyncStatus Status { get; set; } = SyncStatus.Pending;
        public int RetryCount { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    }
}
