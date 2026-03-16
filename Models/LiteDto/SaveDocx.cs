

namespace SalesSmartApp.Models.LiteDto
{
    public class SaveDocx
    {
        public string? Commoncd { get; set; }  
        public string? UserId { get; set; }
        public DateOnly Date {  get; set; } 
        public string? DocNo {  get; set; }  
        public string? DocFileName {  get; set; }    
        public string? DocName { get; set; }
        public string? EndBy { get; set; }
        public DateTime EntOn { get; set; }
    }
}
