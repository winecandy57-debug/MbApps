using Microsoft.EntityFrameworkCore;
using SalesSmartApp.Models;
using SalesSmartApp.Models.LiteDto;
using SalesSmartApp.SqlLiteDB;

namespace SalesSmartApp.Services.SyncService
{
    public class SyncService : ISyncService
    {
        private readonly SqliteDbContext _context;

        public SyncService(SqliteDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        #region this code run again and again automatically
        private CancellationTokenSource _cts;
        private bool _isRunning;

        public async Task StartAutoSyncAsync()
        {
            if (_isRunning)
                return; // already running

            _isRunning = true;
            _cts = new CancellationTokenSource();

            while (!_cts.Token.IsCancellationRequested)
            {
                try
                {
                    // 👇 run your existing logic
                    await RunSyncOnceAsync();
                }
                catch (Exception ex)
                {
                    // log error (never crash loop)
                }

                // ⏳ wait before next cycle (IMPORTANT)
                await Task.Delay(TimeSpan.FromSeconds(30), _cts.Token);
            }

            _isRunning = false;
        }

        private async Task RunSyncOnceAsync()
        {
            if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
                return;

            var today = DateTime.Today;

            var challans = await SendChallanDataAsync(today);

            if (!challans.Any())
                return;

            // 🔹 send challans + party data to API here
            // var apiSuccess = await _api.SendAsync(challans);

            bool apiSuccess = true; // example

            if (!apiSuccess)
                return;

            var challanNos = challans.Select(x => x.ChallanNo).ToList();

            await Update_SendAsync(challanNos, "OnlChlnMnX");
            await Update_SendAsync(challanNos, "OnlChlnPtyX");
        }
        public void StopAutoSync()
        {
            if (!_isRunning)
                return;

            _cts.Cancel();
        }
   
        #endregion



        #region Send Delivery Data To WebServer

        /// <summary>
        /// 1. Get challan master data to send
        /// 2. Get related party data
        /// 3. Return challan list (caller will send to API)
        /// </summary>
        public async Task<List<OnlChlnMnX>> SendChallanDataAsync(DateTime challanDt)
        {
            var challanList = await _context.OnlChlnMnX
                .Where(x =>
                    x.ChallanDt == challanDt &&
                    x.ChlnStart != null &&
                    x.ChlnEnd != null &&
                    x.Receive != "Y")
                .ToListAsync();

            if (!challanList.Any())
                return challanList;

            var challanNos = challanList
                .Select(x => x.ChallanNo)
                .ToList();

            // Load party data also (to send to server)
            await SendPartyDataAsync(challanNos);

            return challanList;
        }

        /// <summary>
        /// Get party data related to challans
        /// </summary>
        public async Task<List<OnlChlnPtyX>> SendPartyDataAsync(List<string> challanNos)
        {
            if (challanNos == null || !challanNos.Any())
                return new List<OnlChlnPtyX>();

            var partyList = await _context.OnlChlnPtyX
                .Where(x =>
                    challanNos.Contains(x.ChallanNo) &&
                    x.PtyBgn != null &&
                    x.PtyEnd != null &&
                    x.Receive != "Y")
                .ToListAsync();

            var AllClallan = string.Join(
             ",",
             partyList.Select(x => $"'{x}'")
         );
            return partyList;
        }

        #endregion

        #region Update Receive Flag (Dynamic Table)

        /// <summary>
        /// Update Receive = 'Y' dynamically after server success
        /// </summary>
        public async Task Update_SendAsync(List<string> AllClallan, string tableName)
        {
            if (AllClallan == null || AllClallan.Count == 0)
                return;

            // Safety: only allow known tables
            if (tableName != "OnlChlnMnX" && tableName != "OnlChlnPtyX")
                throw new InvalidOperationException("Invalid table name");

            var inClause = string.Join(
                ",",
                AllClallan.Select(x => $"'{x}'")
            );

            var sql = $@"UPDATE {tableName} SET Receive = 'Y' WHERE ChallanNo IN ({inClause}) AND IFNULL(Receive,'N') <> 'Y';";

            await _context.Database.ExecuteSqlRawAsync(sql);
        }

        #endregion

        #region Optional Delete After Confirmed Sync

//        /// <summary>
//        /// Delete records after confirmed save on server
//        /// </summary>
//        public async Task Delete_SentAsync(List<string> challanNos, string tableName)
//        {
//            if (challanNos == null || challanNos.Count == 0)
//                return;

//            if (tableName != "OnlChlnMnX" && tableName != "OnlChlnPtyX")
//                throw new InvalidOperationException("Invalid table name");

//            var inClause = string.Join(
//                ",",
//                challanNos.Select(x => $"'{x}'")
//            );

//            var sql = $@"
//DELETE FROM {tableName}
//WHERE ChallanNo IN ({inClause})
//  AND Receive = 'Y';
//";

//            await _context.Database.ExecuteSqlRawAsync(sql);
//        }

       #endregion
    }
}


#region ShortCode
//    public async Task Delete_SentAsync(List<string> challanNos, string tableName)
//    {
//        if (challanNos == null || !challanNos.Any())
//            return;

//        var inClause = string.Join(
//            ",",
//            challanNos.Select(x => $"'{x}'")
//        );

//        var sql = $@"
//    DELETE FROM {tableName}
//    WHERE ChallanNo IN ({inClause})
//      AND Receive = 'Y'
//";

//        await _context.Database.ExecuteSqlRawAsync(sql);
//    }



//public async Task SyncFinalizeAsync(
//    List<string> challanNos,
//    string tableName)
//{
//    if (challanNos == null || challanNos.Count == 0)
//        return;

//    // whitelist (VERY IMPORTANT)
//    if (tableName != "OnlChlnMnX" && tableName != "OnlChlnPtyX")
//        throw new InvalidOperationException("Invalid table name");

//    var inClause = string.Join(
//        ",",
//        challanNos.Select(x => $"'{x}'")
//    );

//    await using var transaction =
//        await _context.Database.BeginTransactionAsync();

//    try
//    {
//        // 1️⃣ UPDATE Receive = 'Y'
//        var updateSql = $@"
//UPDATE {tableName}
//SET Receive = 'Y'
//WHERE ChallanNo IN ({inClause})
//  AND IFNULL(Receive,'N') <> 'Y';
//";

//        await _context.Database.ExecuteSqlRawAsync(updateSql);

//        // 2️⃣ DELETE after successful update
//        var deleteSql = $@"
//DELETE FROM {tableName}
//WHERE ChallanNo IN ({inClause})
//  AND Receive = 'Y';
//";

//        await _context.Database.ExecuteSqlRawAsync(deleteSql);

//        // 3️⃣ COMMIT
//        await transaction.CommitAsync();
//    }
//    catch
//    {
//        // 4️⃣ ROLLBACK on ANY failure
//        await transaction.RollbackAsync();
//        throw;
//    }
//}
//How to call it (Real flow)
//var challanNos = challans.Select(x => x.ChallanNo).ToList();

//// after API SUCCESS
//await _syncService.SyncFinalizeAsync(challanNos, "OnlChlnMnX");
//await _syncService.SyncFinalizeAsync(challanNos, "OnlChlnPtyX");
#endregion