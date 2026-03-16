using System.ComponentModel.DataAnnotations;

using System.ComponentModel.DataAnnotations;

namespace SalesSmartApp.Models.LiteDto
{
  public class PartyDetailsX
  {
    [Key]
    public string? CommonCd { get; set; }
    // Account / party name
    public string? Accountname { get; set; }
    // Salesman code (lowercase variant)
    public string? Smcode { get; set; }
    // Supervisor / alternate code
    public string? SuperCd { get; set; }
    public string? Address { get; set; }
    public string? AreaCode { get; set; }
    public string? Contact { get; set; }
    // Contact phone
    public string? Con1Phn { get; set; }
    public string? Instructions { get; set; }
    // ComSm column
    public string? CompSM { get; set; }
    public string? SalesMan { get; set; }
    public string? Supervisor { get; set; }
    }
}
//CommonCd, Accountname, Smcode, SuperCd, Address1,AreaCode, Contact1,Con1Phn , Instructions, CompSM