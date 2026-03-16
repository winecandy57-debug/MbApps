using SalesSmartApp.Models;
using SalesSmartApp.Models.LiteDto;

namespace SalesSmartApp.Services
{
    public interface IAuthCoreService
    {
        Task<string> AuthenticateUser(LoginModel loginModel);
        Task<(bool IsSuccess, string ErrorMessage)> RegisterUser(RegisterModel registerModel);
        Task<string> SearchChallan(MainChallanDt MainDt, string UserId);
        Task<string> GetPartyDetails(string ChallanNo);
        Task<string> ChkValidUser(string Username);
        //Task<string> UpdateUsingRequestMessageAsync(SrUpdateDto dto);
        //Task<string> IsValidChln(string ChallanNo, DateTime? ChallanDt, string Role);
        //Task<string> UpdateStartChallan(string ChallanNo, string massage, DateTime? ChallanDt);
        //Task<string> updatePtystr(string challanNo, string message, string? CommonCd);
        //Task<string> ReturnOrder(string ChallanNo, DateTime? ChallanDt, string inv, string Message);
        //Task<string> BrkgShowDt(BrkgReq brkgReq);
        //Task<string> SaveBrkg(SaveBrkg saveBrkg);
        //Task<List<DlvReport>> DlvPtyRpt(string ChallanNo, DateOnly? ChallanDt);
        //Task<List<DlvReport>> DlvProd(DateOnly? ChallanDt, string ChallanNo, string CommonCd);
        Task<string> SaveImeageInFolder(string inv, Stream Imeage, string DocNm, string DocType, string CommonCd);
        //Task<byte[]> ShowInvNos(string inv);
        //Task<List<PartyDt>> PartyDetails(string UserId);
        //Task<string> SaveDocInFolder(string CommonCd, Stream Imeage, string DocNm, string DocType, DateOnly ExpDt);
        // Task<List<PartyDt>> ChallanDtandNo();
        Task<string> IsValidAccessUser(string UserId, string Role);
        //Task<List<MenuModel>> Allmenu(string UserId);
        //Task<string> SaveAccess(List<AccessMenuDto> accessMenus);
        Task<string> PartyLoginLogOut(string UserId, string PartyName, string CommonCd, string Location, DateTime Login, DateTime LogOut);
        //Task<List<RtnOrder>> ReturnOrder(string challanNo, string commonCd);
        //Task<bool> SaveReturnChallan(List<RequestRTnDt> orders);
        Task<List<ShowLoadProduct>> LoadProdAsync(string challanNo);
        Task<string> SalesGraph(string salesMan, DateOnly FromDt, DateOnly ToDt);
        Task<List<string>> GetPartyLicSaleOrder(string CommonCd);
        Task<List<SMBeatX>> DownloadSMBeatDay(string smCode, DateOnly beatDate);
    }
}
