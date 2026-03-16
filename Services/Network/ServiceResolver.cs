using SalesSmartApp.Models;
using SalesSmartApp.Models.LiteDto;
using SalesSmartApp.Services.Network;

namespace SalesSmartApp.Services
{
    /// <summary>
    /// Central resolver for Auth-related operations.
    /// Delegates calls to the core auth implementation.
    /// </summary>
    public class ServiceResolver : IAuthService
    {
        private readonly INetworkService _network;
        private readonly IAuthCoreService _coreAuth;

        public ServiceResolver(
            INetworkService networkService,
            IAuthCoreService coreAuth)
        {
            _network = networkService;
            _coreAuth = coreAuth;
        }

        private IAuthCoreService Resolve() => _coreAuth;

        public Task<string> AuthenticateUser(LoginModel loginModel)
            => Resolve().AuthenticateUser(loginModel);

        public Task<(bool IsSuccess, string ErrorMessage)> RegisterUser(RegisterModel registerModel)
            => Resolve().RegisterUser(registerModel);

        public Task<string> SearchChallan(MainChallanDt MainDt, string UserId)
            => Resolve().SearchChallan(MainDt, UserId);

        public Task<string> GetPartyDetails(string ChallanNo)
            => Resolve().GetPartyDetails(ChallanNo);

        public Task<string> ChkValidUser(string Username)
            => Resolve().ChkValidUser(Username);

        //public Task<string> UpdateUsingRequestMessageAsync(SrUpdateDto dto)
        //    => Resolve().UpdateUsingRequestMessageAsync(dto);

        //public Task<string> IsValidChln(string ChallanNo, DateTime? ChallanDt, string Role)
        //    => Resolve().IsValidChln(ChallanNo, ChallanDt, Role);

        //public Task<string> UpdateStartChallan(string ChallanNo, string massage, DateTime? ChallanDt)
        //    => Resolve().UpdateStartChallan(ChallanNo, massage, ChallanDt);

        //public Task<string> updatePtystr(string challanNo, string message, string? CommonCd)
        //    => Resolve().updatePtystr(challanNo, message, CommonCd);

        //public Task<string> ReturnOrder(string ChallanNo, DateTime? ChallanDt, string inv, string Message)
        //    => Resolve().ReturnOrder(ChallanNo, ChallanDt, inv, Message);

        //public Task<string> BrkgShowDt(BrkgReq brkgReq)
        //    => Resolve().BrkgShowDt(brkgReq);

        //public Task<string> SaveBrkg(SaveBrkg saveBrkg)
        //    => Resolve().SaveBrkg(saveBrkg);

        //public Task<List<DlvReport>> DlvPtyRpt(string ChallanNo, DateOnly? ChallanDt)
        //    => Resolve().DlvPtyRpt(ChallanNo, ChallanDt);

        //public Task<List<DlvReport>> DlvProd(DateOnly? ChallanDt, string ChallanNo, string CommonCd)
        //    => Resolve().DlvProd(ChallanDt, ChallanNo, CommonCd);

        public Task<string> SaveImeageInFolder(string inv, Stream Imeage, string DocNm, string DocType, string CommonCd)
            => Resolve().SaveImeageInFolder(inv, Imeage, DocNm, DocType, CommonCd);

        //public Task<byte[]> ShowInvNos(string inv)
        //    => Resolve().ShowInvNos(inv);

        //public Task<List<PartyDt>> PartyDetails(string UserId)
        //    => Resolve().PartyDetails(UserId);

        //public Task<string> SaveDocInFolder(string CommonCd, Stream Imeage, string DocNm, string DocType, DateOnly ExpDt)
        //    => Resolve().SaveDocInFolder(CommonCd, Imeage, DocNm, DocType, ExpDt);

        //public Task<List<PartyDt>> ChallanDtandNo()
        //    => Resolve().ChallanDtandNo();

        //public Task<string> IsValidAccessUser(string UserId, string Role)
        //    => Resolve().IsValidAccessUser(UserId, Role);

        //public Task<List<MenuModel>> Allmenu(string UserId)
        //    => Resolve().Allmenu(UserId);

        //public Task<string> SaveAccess(List<AccessMenuDto> accessMenus)
        //    => Resolve().SaveAccess(accessMenus);

        public Task<string> PartyLoginLogOut(
            string UserId,
            string PartyName,
            string CommonCd,
            string Location,
            DateTime Login,
            DateTime LogOut)
            => Resolve().PartyLoginLogOut(
                UserId, PartyName, CommonCd, Location, Login, LogOut);

        //public Task<List<RtnOrder>> ReturnOrder(string challanNo, string commonCd)
        //    => Resolve().ReturnOrder(challanNo, commonCd);

        //public Task<bool> SaveReturnChallan(List<RequestRTnDt> orders)
        //    => Resolve().SaveReturnChallan(orders);

        public Task<List<ShowLoadProduct>> LoadProdAsync(string challanNo)
            => Resolve().LoadProdAsync(challanNo);

        public Task<string> SalesGraph(string salesMan, DateOnly FromDt, DateOnly ToDt)
            => Resolve().SalesGraph(salesMan, FromDt, ToDt);

        public Task<List<string>> GetPartyLicSaleOrder(string CommonCd)
            => Resolve().GetPartyLicSaleOrder(CommonCd);


        //salesman area//
        public Task<List<SMBeatX>> DownloadSMBeatDay(string smCode, DateOnly beatDate)
            => Resolve().DownloadSMBeatDay(smCode, beatDate);
    }
}
