using System.ComponentModel.DataAnnotations;

namespace SalesSmartApp.Models
{
    public class MessageMasterX
    {
        
        [Key]
        public string? MessageCode { get; set; }
        public string? MessageDesc { get; set; }    
    }
}
