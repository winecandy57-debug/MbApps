using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

[Index(nameof(CommonCd))]  // 👈 CLASS LEVEL
public class PartyDocsX
{
    [Key]
    public int Id { get; set; }

    public string? CommonCd { get; set; }
    public string? SMCode { get; set; }
    public string? DocNm { get; set; }
    public string? DocFile { get; set; }
    public string? DocNo { get; set; }
    public DateTime EntOn { get; set; }
    public string? EntBy { get; set; }
    public bool IsSynced { get; set; }
}
