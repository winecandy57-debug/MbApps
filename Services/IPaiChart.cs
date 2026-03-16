
using SalesSmartApp.Models;

namespace SalesSmartApp.Services
{
  public interface IPaiChart//InterFace
  {
    Task<List<PartyOutstanding>> GetChartDataAsync();
  } 
}