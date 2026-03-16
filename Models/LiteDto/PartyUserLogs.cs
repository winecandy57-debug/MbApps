using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class PartyUserLogs
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Tells EF to let SQL Server auto-generate this value
    public int LogId { get; set; }

    public string? UserId { get; set; }
    public string? PartyName { get; set; }
    public string? CommonCd { get; set; }
    public string? Location { get; set; }
    public DateTime? SignIn { get; set; }
    public DateTime? SignOut { get; set; }
}