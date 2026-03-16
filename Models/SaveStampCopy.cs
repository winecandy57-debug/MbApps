namespace SalesSmartApp.Models
{
  public  class SaveStampCopy
  {
    public string? InvNos { get; set; }
    public string? InvNoFile { get; set; }
    public Stream? FileData { get; set; } // Binary photo
    public string? filename { get; set; }
  }
}
