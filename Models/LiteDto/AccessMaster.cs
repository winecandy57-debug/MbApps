using System.ComponentModel.DataAnnotations;

namespace SalesSmartApp.Models.LiteDto
{
  public class AccessMaster
  {
    [Key]
    public int Id { get; set; }
    public string? MenuId { get; set; } 
    public string? MenuName { get; set; } 
    public string? SubMenuId { get; set; }
    public string? SubMenuName { get; set; }
    public string? UserAccess { get; set; } 
    public string? EntBy { get; set; }
    public bool AccessMenu { get; set; }
    public string? EntOn { get; set; }
    public string? ModBy { get; set; }
    public string? ModOn { get; set; }

  }
}
//Id	MenuId	MenuName	SubMenuId	SubMenuName	UserAccess	EntBy	AccessMenu	EntOn	ModBy	ModOn