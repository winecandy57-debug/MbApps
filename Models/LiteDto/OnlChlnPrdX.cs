using System.ComponentModel.DataAnnotations;

namespace SalesSmartApp.Models.LiteDto
{
  public class OnlChlnPrdX
  {
 
        public string? InvNos { get; set; }
        public string? CommonCd { get; set; }
        public string? ChallanNo { get; set; }
    public DateTime? Challandt { get; set; }

   // public string? CommonCd { get; set; }
    public string? ProdCode { get; set; }
    public int? ProdCs { get; set; }
    public int? ProdBt { get; set; }
    public string? GiftCd { get; set; }
    public int? GiftQty { get; set; }
    public string? Rtn { get; set; }
    public string? RtnReason { get; set; }
    public string? BrkgQty { get; set; }
    public string? BrkgReason { get; set; }
    public string? Send { get; set; }
    public string? Receive { get; set; }
    public string? BandRole { get; set; }      
    public string? ProductName { get; set; }
    public string? Batch { get; set; }
    public string? Mrp { get; set; }

    public decimal? InvAmt { get; set; }
    }
}
