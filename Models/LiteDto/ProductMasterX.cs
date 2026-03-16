using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalesSmartApp.Models.LiteDto
{
    public class ProductMasterX
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }   // Identity column

        public string? ProductCode { get; set; }
        public string? ProductName { get; set; }
        public string? ProductType { get; set; }
        public string? Category { get; set; }
        public string? BotlsInCase { get; set; }
        public string? Principle { get; set; }
    }
}