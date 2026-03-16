namespace SalesSmartApp.Models
{
  public class ChallanMods
  {
    public string? ChallanNo { get; set; }
    public string? Distr { get; set; }
    public DateOnly? ChallanDt { get; set; }
    public string? DlvMan { get; set; }
    public int? TotPtys { get; set; }
    public int? TotTps { get; set; }
    public int? TotInvs { get; set; }
    public DateTime? ChlnStart { get; set; }
    public DateTime? ChlnEnd { get; set; }
    public int? ChlDtUtc { get; set; }
  }
}
