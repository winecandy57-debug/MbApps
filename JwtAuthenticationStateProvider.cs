//using Microsoft.AspNetCore.Components.Authorization;
//using System.IdentityModel.Tokens.Jwt;
//using System.Security.Claims;

//namespace SalesSmartApp
//{
//  public class JwtAuthenticationStateProvider : AuthenticationStateProvider
//  {
//    private ClaimsPrincipal _anonymous = new(new ClaimsIdentity());

//    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
//    {
//      var token = await SecureStorage.GetAsync("authToken");
//      if (string.IsNullOrEmpty(token))
//      {
//        return new AuthenticationState(_anonymous);
//      }

//      var claims = ParseClaimsFromJwt(token);
//      var identity = new ClaimsIdentity(claims, "jwt");
//      var user = new ClaimsPrincipal(identity);

//      return new AuthenticationState(user);
//    }

//    public Task NotifyUserAuthentication(string token)
//    {
//      var claims = ParseClaimsFromJwt(token);
//      var identity = new ClaimsIdentity(claims, "jwt");
//      var user = new ClaimsPrincipal(identity);

//      NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(user)));
//    }

//    public Task NotifyUserLogout()
//    {
//      NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(_anonymous)));
//    }

//    private IEnumerable<Claim> ParseClaimsFromJwt(string token)
//    {
//      var handler = new JwtSecurityTokenHandler();
//      var jwt = handler.ReadJwtToken(token);
//      return jwt.Claims;
//    }
//  }
//}

using System.Security.Claims;
using Microsoft.Maui.Storage;

namespace SalesSmartApp.Services
{
    public class JwtAuthService
    {
        private ClaimsPrincipal _anonymous = new ClaimsPrincipal(new ClaimsIdentity());

        public async Task<ClaimsPrincipal> GetCurrentUserAsync()
        {
            var token = await SecureStorage.GetAsync("authToken");
            if (string.IsNullOrEmpty(token))
                return _anonymous;

            var claims = ParseClaimsFromJwt(token);
            var identity = new ClaimsIdentity(claims, "jwt");
            return new ClaimsPrincipal(identity);
        }

        public async Task LoginAsync(string token)
        {
            await SecureStorage.SetAsync("authToken", token);
        }

        public async Task LogoutAsync()
        {
            SecureStorage.Remove("authToken");
        }

        private IEnumerable<Claim> ParseClaimsFromJwt(string token)
        {
            var handler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);
            return jwt.Claims;
        }
    }
}

