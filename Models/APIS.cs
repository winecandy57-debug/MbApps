
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace SalesSmartApp.Models
{
    internal static class APIs
    {
 

#if ANDROID
        public const string BaseUrl = "http://10.0.2.2:5146/";
#else
        public const string BaseUrl = "https://localhost:5146/";
#endif

        public const string RegisterUser = "api/User/register";
        public const string ChkValidUser = "api/User/checkemail";
        public const string AuthenticateUser = "api/User/login";
        public const string SearchChallan = "api/User/SelectFristDetails";
        public const string GetPartyDetails = "api/User/GetPartyDetails";
        public const string UpdateChlnsrIsValid = "api/User/update-chlnsr";
        public const string IsValidChln = "api/User/parties?";
        public const string IsUpdtChlnEnd = "api/User/UpdatePtyStartPtyEnd";
        public const string IsUpdateChallan = "api/User/UpdateChlnStrtdtt";
        public const string RtnOrder = "api/User/update-invnos";
        public const string ShowRtnOrd = "api/User/ShowRtnOrder";
        public const string Brkg = "api/User/BrkgShowDetails";
        public const string SaveBrkg = "api/User/save-breaking-order";
        public const string CnfRtnInv = "api/User/ConfirmReturnInvoice";
        public const string DlvRptpty = "api/User/DlvPartyReport";
        public const string DlvRptprd = "api/User/DlvProdReport";
        public const string SaveStampC = "api/User/SaveStampCopy";
        public const string ShowStampCopy = "api/User/ShoStampCopyUpdate";
        public const string PartyDt = "api/User/GetPartyNames";
        public const string SaveDoc = "api/User/SaveDocLicCopy";
        public const string ChallanDtandNo = "api/User/ChallanNOandDate";
        public const string IsvalidUser = "api/User/UserAcessIsValid";
        public const string Allmenu = "api/User/AllMenuAccess";
        public const string SaveAllAccess = "api/User/save-access";
        public const string PartyLoginlogOut = "api/User/partyLoginLogout";
        public const string GraphDt = "api/User/Order_Graph";
        public const string GetLicNoSalesOrder = "api/User/GetLicNo_SalesOrder";
        public const string ReturnChallan = "api/User/ReturnPratyChallan";
        public const string SaveReturnChallan = "api/User/ConfirmReturnInvoice";
        public const string ShowLoadPoduct = "api/User/ShowProductList";
        //Download
        public const string DownLoadMain = "api/User/send-main";
        public const string DownLoadPartyChallan = "api/User/send-party";
        public const string DownLoadProductChallan = "api/User/send-product";
        public const string DownLoadPartyDetailsx = "api/User/GetPartyDetailsX";
        ///Download// SalesMan Data
        public const string DSMTodaybeat = "api/User/SendSalesManDayWiseVisit";
        public const string DOutstandingforsm = "api/User/DownloadOutstanding";
        public const string DLicDt = "api/User/DownloadLicenceData";
        public const string DPrinci = "api/User/GetPrinciples";
        public const string DProductDt = "api/User/SendPrdouctForOrder";
        public const string DPrinciTypes = "api/User/SendDataForPrinci";
        public const string DOutStandIng = "api/User/GetSalesSummary";
    }
}
