using SalesSmartApp.Models;

public interface IPaiChart
{
  Task<List<PartyOutstanding>> GetChartDataAsync();
}