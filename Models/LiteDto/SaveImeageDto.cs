using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Reflection.Metadata;

namespace SalesSmartApp.Models.LiteDto
{
  public class SaveImeageDto
  {


    public string SMCode { get; set; } =string.Empty;
    public string CommonCd { get; set; } = "";
    public string DocNm { get; set; } = "";
    public string DocFile { get; set; } = "";
    public string DocNo { get; set; } = "";
    public string EntBy { get; set; } = "";
    public DateTime? EntOn { get; set; }
    public string DocFileType { get; set; } = "";
    public string ExpDt { get; set; } = "";
    public byte[] FileData { get; set; }
    public  string? Messege { get; set; }   
    public  string? ChallanNo { get; set; }   
    public  DateTime? ChallanDt {  get; set; }      
    public  string? InvNos { get; set; }   
    public  string? ProdCode { get; set; }   
    public  string? ReturnReson { get; set; }   

  }
}
