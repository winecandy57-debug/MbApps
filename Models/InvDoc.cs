using System.ComponentModel.DataAnnotations;

namespace SalesSmartApp.Models
{
  public class InvDoc
  {
    [Key]
    public string? InvNo { get; set; } 
    public string? InvFile { get;set; }
    public byte[] FileData { get; set; }// Binary photo

  }
}
