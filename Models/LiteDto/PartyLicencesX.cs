using System.ComponentModel.DataAnnotations;

namespace SalesSmartApp.Models.LiteDto
{ 
    public class PartyLicencesX
    {

        [Key]
        public string? CommonCd { get; set; }
                     
        public string? AccountName { get; set; }
                     
        public string? LicenceNo { get; set; }
                     
        public string? SlsManCd { get; set; }
                     
        public string? SuperCd { get; set; }
                     
        public string? AccountCode { get; set; }
    }
}
