using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using System.ComponentModel.DataAnnotations;

namespace SalesSmartApp.Models
{
  public class PartySalesmen
  {
    [Key]
    public string? CommonCd { get; set; }
    public string? SMCode { get; set; }
    public string? SuperCd { get; set; }
    public string? ActiveYN { get; set; }
    public string? Principle { get; set; }
    
  }
}
