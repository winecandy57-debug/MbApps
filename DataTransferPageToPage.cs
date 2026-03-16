using SalesSmartApp.Models;

namespace SalesSmartApp
{
    public class DataTransferPageToPage
    {
        public string PartyName { get; set; } = string.Empty;
        public string ChallanNo { get; set; } = string.Empty;
        public string CommonCd { get; set; } = string.Empty;
        public string InvNos { get; set; } = string.Empty;
        
        public DateTime? ChallanDt { get; set; } 
        
        public string RtnType { get; set; } = string.Empty;
        public int ProdCs { get; set; }
        public int ProdBt { get; set; }
        public string? TpNo { get; set; }
        
        public string GiftCd { get; set; } = string.Empty;
        public string GiftQty { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;

        public List<string> PartyNames { get; set; } = new();
        public List<string> Location { get; set; } = new();
        public List<string> SrNo { get; set; } = new();
        public string Message { get; set; } = string.Empty;
        public List<RtnOrder> ReturnOrders { get; set; } = new();
        public string challanEnd { get; set; }
    }
}




