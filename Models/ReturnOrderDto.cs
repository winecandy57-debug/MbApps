using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesSmartApp.Models
{
    public class ReturnOrderDto
    {
        public string? PartyName { get; set; }
        public string? TpNo { get; set; }
        public string? InvoiceNo { get; set; }
        public string? ProductCode { get; set; }
        public int Bottle { get; set; }
        public int Case { get; set; }
        public decimal InvoiceAmt { get; set; }
        public string? ProductName { get; set; }
    }

}
