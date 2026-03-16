using SalesSmartApp.Services;
using System.Net.Http.Headers;

public class AuthHeaderHandler : DelegatingHandler
{
  private readonly IAuthService AuthService;
  //AuthService : IAuthService

  public AuthHeaderHandler(IAuthService authService)
  {
    AuthService = authService;
  }

  protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
  {
    if (AuthService is AuthService auth && !string.IsNullOrEmpty(auth.GetToken()))
    {
      request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", auth.GetToken());
    }

    return await base.SendAsync(request, cancellationToken);
  }
}
