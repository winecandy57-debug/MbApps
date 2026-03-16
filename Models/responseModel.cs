namespace SalesSmartApp.Models
{
    public class responseModel
    {
    internal object Content;

    public string? UserName { get; set; }
      public string? UserId { get; set; }
      public string? Role { get;set; }
      public string? password { get; set; }
    public bool IsSuccess { get; internal set; }
  }
}
