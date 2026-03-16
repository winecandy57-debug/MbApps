using System.ComponentModel.DataAnnotations;

namespace SalesSmartApp.Models
{
    public class InvoiceMainX
    {
        [Key]
        public string InvNo { get; set; }
        public decimal NettAmt { get; set; }
    }
}
