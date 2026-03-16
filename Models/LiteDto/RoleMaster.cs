using System.ComponentModel.DataAnnotations;

namespace SalesSmartApp.Models.LiteDto
{
    public class RoleMaster
    {
        [Key]
        public int RoleId { get; set; }
        public string? Rolemaster {  get; set; }

    }
}
