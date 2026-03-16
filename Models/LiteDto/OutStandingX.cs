using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesSmartApp.Models.LiteDto
{
    public class OutStandingX
    {
        [Key]
        public string? CommonCd { get; set; }
        public decimal? BillAmt { get; set; }
    }
}
