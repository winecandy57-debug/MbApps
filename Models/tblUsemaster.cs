using System.ComponentModel.DataAnnotations;

namespace SalesSmartApp.Models
{
    public class tblUsemaster
    {
        public int id {  get; set; }
        public string? FirstName {  get; set; }
        public string? UserId {  get; set; }    
        public string? LastName { get; set; }
        public string? EmailId { get; set; }   
        public string? Password { get; set; }
        public string? Role { get; set; }
  }
}
