using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;

namespace SalesSmartApp.Models
{
    public class PartyPrinciX
    {
        [Key]
        public string? AccountCode { get; set; }
        public string? Principle { get; set; }
        public string? DetailCd { get; set; }
        public string? DetailVal { get; set; }
        public string? CommonCd { get; set; }
    }
}
// AccountCode Principle	DetailCd	DetailVal
