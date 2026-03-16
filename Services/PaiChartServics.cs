using Newtonsoft.Json;
using SalesSmartApp.Models;



public class PaiChartServices : IPaiChart
{
  private readonly HttpClient _httpClient;
  private readonly string _baseUrl = "https://localhost:5146/"; // Change for production

  public PaiChartServices(HttpClient httpClient)
  {
    _httpClient = httpClient;
  }

  public async Task<List<PartyOutstanding>> GetChartDataAsync()
  {
    if (APIs.RegisterUser != null) //(NetworkHelper.IsConnected())
    {
      var isApiUp = await ApiChecker.IsApiAvailableAsync($"{_baseUrl}api/parties/outstanding");
      if (isApiUp)
      {
        try
        {
          var response = await _httpClient.GetAsync($"{_baseUrl}api/parties/outstanding");
          if (response.IsSuccessStatusCode)
          {
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<List<PartyOutstanding>>(content);
            return result ?? new List<PartyOutstanding>();
          }
        }
        catch
        {

        }
      }
    }

    return new List<PartyOutstanding>();
  }

  public static class ApiChecker
  {
    private static readonly HttpClient _client = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };

    public static async Task<bool> IsApiAvailableAsync(string url)
    {
      try
      {
        var response = await _client.GetAsync(url);
        return response.IsSuccessStatusCode;
      }
      catch
      {
        return false;
      }
    }
  }
}
