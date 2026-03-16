using System.ComponentModel.DataAnnotations;


namespace SalesSmartApp.Models.LiteDto
{
  public class OnlChlnPtyX
    {
        [Key]
        public string? CommonCd { get; set; }
        public string? ChallanNo { get; set; }
       // public string? CommonCd { get; set; }
        public string? PartyName { get; set; }
        public string? LicNo { get; set; }
        public int? ChlnSrNo { get; set; }
        public string? SMCode { get; set; }
        public string? SuperCd { get; set; }
        public int? TotCases { get; set; }
        public int? TotBotls { get; set; }
        public string? TotTps { get; set; }
        public string? TotInvs { get; set; }
        public string? InvNos { get; set; }
        public string? TpNos { get; set; }
        public DateTime? PtyBgn { get; set; }
        public DateTime? PtyEnd { get; set; }
        public string? Rtn { get; set; }
        public string? RtnReason { get; set; }
        public string? Send { get; set; }
        public string? Receive { get; set; }
        public string? Location { get; set; }

    }
}


  