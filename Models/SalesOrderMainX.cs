using System.ComponentModel.DataAnnotations;

namespace SalesSmartApp.Models
{
    public class SalesOrderMainX
    {
        [Key]
        public DateTime? OrderDt { get; set; } 
        public string? OrderNo { get; set; } 
        public string? Status { get; set; } 
        public string? CancelReason { get; set; } 
        public string? SMCode { get; set; } 
        public string? Cancel { get; set; }  
        public string? CommonCd { get; set; } 
        public string? AccountName { get; set; }
        public string? Location { get; set; }
     
    }
}
