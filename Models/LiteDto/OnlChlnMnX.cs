using System.ComponentModel.DataAnnotations;

namespace SalesSmartApp.Models.LiteDto
{
    public class OnlChlnMnX
    {
        [Key]
        public DateTime? ChallanDt { get; set; }
        public string? Distr { get; set; }
        public string? ChallanNo{ get; set; }
        public string? ChlnSr{ get; set; }
        public string? DlvMan { get; set; }
        public int? TotPtys { get; set; }
        public int? TotTps { get; set; }
        public int? TotInvs { get; set; }
        public DateTime? ChlnStart { get; set; }
        public DateTime? ChlnEnd { get; set; }
        public int? ChlDtUtc { get; set; }
        public string? Rtn { get; set; }
        public string? RtnReason { get; set; }
        public string? Send { get; set; }
        public string? Receive { get; set; }
        public int sTotTps { get; set; }
        public int eTotTps { get; set; }
        public int totbotls { get; set; }
        public int totCases { get; set; }
    }
}
//Distr ChallanDt	ChallanNo	ChlnSr	DlvMan	TotPtys	TotTps	TotInvs	ChlnStart	ChlnEnd	ChlDtUtc	Rtn	RtnReason	Send	Receive