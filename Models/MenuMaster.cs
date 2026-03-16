using System.ComponentModel.DataAnnotations;

namespace SalesSmartApp.Models
{
  public class MenuMaster
  {
    [Key]
    public string? MenuId { get; set; }
    public string? MenuName { get; set; }
    public string? SubMenuId { get; set; }
    public string? SubMenuName { get; set; }
    public string? EntBy { get; set; }
    public string? EntOn { get; set; }
    public string? ModBy { get; set; }
    public string? ModOn { get; set; }
  }
}
//Id	MenuId	MenuName	SubMenuId	SubMenuName	EntBy	EntOn	ModBy	ModOn