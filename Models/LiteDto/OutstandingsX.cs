using System.ComponentModel.DataAnnotations;

namespace SalesSmartApp.Models.LiteDto
{
    public class OutstandingsX
    {
        [Key]
        public string? AccountCode { get; set; }
        public string? SmCode { get; set; }
        public string? SuperCd { get; set; }
        public decimal? BalanceAmt { get; set; }
        public string? CommonCd { get; set; }
        public string? Principle { get; set; }
        public decimal? BillAmt { get; set; }
        public DateTime Vdt { get; set; }

    }
}
