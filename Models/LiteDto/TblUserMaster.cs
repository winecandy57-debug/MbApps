using System.ComponentModel.DataAnnotations;

namespace SalesSmartApp.Models.LiteDto
{
  public class TblUserMaster
  {
    [Key]
    public int EmpId { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Contact { get; set; }
    public string? Role { get; set; }
    public string UserId { get; set; }
    public string? Username { get; set; }
    public string? Password { get; set; }



  }
}
