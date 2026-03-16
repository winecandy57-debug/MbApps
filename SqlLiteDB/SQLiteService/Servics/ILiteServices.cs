using SalesSmartApp.Models;
using SalesSmartApp.Models.LiteDto;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace SalesSmartApp.SqlLiteDB.SQLiteService.Servics
{
    public interface ILiteServices
    {

        #region
        Task<OnlChlnMnX?> TodayChallan(DateTime? challanDt, string userId);
        Task<List<OnlChlnPtyX>> PartyLocation(DateTime? ChallanDt, string ChallanNo);
        Task<List<OnlChlnPrdX>> LoadProduct(string ChallanNo);
        Task<bool> SetSerialWiseParty(string ChallanNo, string CommonCd, string SerialNo);
        Task<ProductSummary> GetChallanProductSummary(string challanNo);
        #endregion

        #region PartyChallan
        Task<bool> PendingChallan(DateTime? challanDt, string userId);
        Task<List<OnlChlnPtyX>> ShowPartyWiseData(string ChallanNo);
        Task<List<OnlChlnPtyX>> ShowAfterPtybgn(string ChallanNo, string Commoncd);
        Task<bool> UpdatePartyBgnEnd(string ChallanNo, string Message, string CommonCd);
        Task UpdateChallanStartEnd(string challanNo, string message);
        Task<bool> SaveReturnOrder(string challanNo, string commonCd, string tpNo, string message);
        Task<List<ReturnOrderDto>> SelectReturnOrder(string challanNo, string commonCd, string tpNo);
        Task SaveMainChallan(List<OnlChlnMnX> challans);
        Task UpdateMainChallanReceiveFlag(string challanNo, string receiveFlag, string tableName);
        Task SavePartyChallan(List<OnlChlnPtyX> list);
        Task SaveProductChallan(List<OnlChlnPrdX> list);
        Task<List<OnlChlnPrdX>> GetInvoiceProductDetails(string challanNo, string commonCd);
        Task<List<int?>> GetSerialNumbersAsync(string challanNo);
        Task SaveBrakagebtl(BreakageReturn Brk);
        Task SaveDocx(CamDto cam, PrtyChln item);//save The Imeage on sqllite 
        Task<List<PartyDocsX>> GetSavedDocsByCommonCdAsync(string commonCd); // Cheack Imeage is save or not??
        #endregion

        #region
        Task SaveBeatDays(List<SMBeatX> list);
        Task SaveOutstanding(List<OutStanding> list);
        Task SavePartyLicDt(List<PartyLicencesX> list);
        Task SavePrinci(List<string> list, string smCode);
        Task SaveProductMaster(List<ProductMasterX> list);
        Task SavePrinciType(List<CostCenterMasterX> list);
        Task<List<TodayBeatParty>> LoadTodayBeats(string UserId, DateOnly BeatDate);
        Task SavePartyDeTails(List<PartyDetailsX> partyDetails);

        Task SaveOutStandingSummary(List<OutStandingSummary> list);
        ///For Sales Order

        Task<List<string>> GetLicenses(string CommonCd);
        Task<List<string>> Princi(string userId);
        Task<List<string>> GetTypes(string prini);
        Task<List<ProductMaster>> GetProducts(string type, string Princi);
        Task<List<string>> GetCategory(string productCode, string Princi, string Type);

        Task<PartyDetailsX> GetPartyDetailsByCode(string partyCd);
        Task<string> GetSuperCd(string smCode);
        Task<List<OutStandingSummary>> GetOutstandingSummary();
        #endregion

    }
}