using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesSmartApp.Models.LiteDto
{
    public class OutStandingSummary
    {
        [Key]
        public int Id { get; set; }
        public DateTime LastPur { get; set; }
        public string? Principle { get; set; }
        public string? ProductType { get; set; }
        public string? CommonCd { get; set; }
        public decimal ProductSell { get; set; }
        public decimal BalanceAmt { get; set; }
        public decimal SoldCaseasTyp { get; set; }
    }
}
