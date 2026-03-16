using SalesSmartApp.Models.LiteDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesSmartApp.Services.SyncService
{
    public interface ISyncService
    {
        Task<List<OnlChlnMnX>> SendChallanDataAsync(DateTime challanDt);
        Task<List<OnlChlnPtyX>> SendPartyDataAsync(List<string> challanNos);
        Task Update_SendAsync(List<string> challanNos, string tableName);

        Task StartAutoSyncAsync();
        void StopAutoSync();
    }

}
