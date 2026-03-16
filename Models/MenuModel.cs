namespace SalesSmartApp.Models
{
  public class MenuModel
  {
    public string MenuId { get; set; } = string.Empty;
    public string MenuName { get; set; } = string.Empty;
    public List<SubMenuDto> SubMenus { get; set; } = new();
    public bool IsOpen { get; set; } = false;
    public bool AccessMenu { get; set; } = false;
  }

  public class SubMenuDto
  {
    public string SubMenuId { get; set; } = string.Empty;
    public string SubMenuName { get; set; } = string.Empty;
    public int Access { get; set; }
    public string UserAccess { get; set; } = string.Empty;
  }
}
