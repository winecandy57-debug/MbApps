namespace SalesSmartApp.Models
{
    public class RenewTokenRequestDto
    {
        public string UserId { get; set; }    
        public string  RefreshToken { get; set; }
    }
}
