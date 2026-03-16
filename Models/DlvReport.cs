namespace SalesSmartApp.Models
{
  public class DlvReport
  {
    public int? ChlnSrNo { get; set; }
    public string? Distr { get; set; }
    public string? CommonCd { get; set; }
    public DateTime? ChallanDt { get; set; }
    public string? ChallanNo { get; set; }
    public string? AccountName { get; set; }
    public string? ProductName { get; set; }
    public DateTime? StartDt { get; set; }
    public DateTime? PtyBgn { get; set; }
    public DateTime? PtyEnd { get; set; }
    public DateTime? EndDt { get; set; }
    public string? RtnReason { get; set; }
    public string? Rtn { get; set; }
    public string? prRtnReason { get; set; }
    public string? prRtn { get; set; }
    public string? BrkgReason { get; set; }
    public string? BrkgQty { get; set; }
    public string? InvNos { get; set; }

  }
}
//Distr ChallanNo ChallanDt SrNo PartyName CommonCd ChlnStart ChlnEnd PtyRtn PtyRtnReason
