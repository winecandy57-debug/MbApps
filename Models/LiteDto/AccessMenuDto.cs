namespace SalesSmartApp.Models.LiteDto
{
  public class AccessMenuDto
  {
 
    public string MenuId { get; set; }
    public string MenuName { get; set; } = "";
    public string SubMenuId { get; set; } = ""; // Include SubMenuId in DTO
    public string SubMenuName { get; set; } = "";
    public bool AccessMenu { get; set; }
    public string UserAccess { get; set; } = "";
    public string EntBy { get; set; } = "";
  }

}
