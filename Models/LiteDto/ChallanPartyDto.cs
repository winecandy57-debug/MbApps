namespace SalesSmartApp.Models.LiteDto
{
    public class ChallanPartyDto
    {
      public int ChlnSrNo { get; set; } 
      public string ChallanNo { get; set; }// changed from int to string
      public string AccountName { get; set; }
      public string CommonCd { get; set; }
      public string? TotTps { get; set; }
      public string ? TotInvs { get; set; }
      public string? InvNos { get; set; }
      public string? TpNos { get; set; }
      public DateTime? ChallanDt { get; set; }
      public DateTime? PtyBgn { get; set; }
      public DateTime? PtyEnd { get; set; }
      public string Instructions { get; set; }
  }
 // TotCases TotBotls TotTps TotInvs
}
//PtyBgn = x.opx.PtyBgn,
//PtyEnd = x.opx.PtyEnd,