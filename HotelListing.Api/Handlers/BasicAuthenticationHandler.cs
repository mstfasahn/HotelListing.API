using HotelListing.Api.Contracts;
using HotelListing.Api.DTOs.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;

namespace HotelListing.Api.Handlers
{
    public class BasicAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder endcoder,
        IUsersService usersService
        ) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, endcoder)
    {
        protected async override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            //Basic Auth için req. header'da Authorization verisi yoksa return ediyoruz.
            if (!Request.Headers.TryGetValue("Authorization", out var authHeaderValues)) 
            {
                return AuthenticateResult.NoResult();
            }
            
            //Basic Auth için header'da gelen veri Base64({username:password}) formatýnda gelir.
            var authHeader = authHeaderValues.ToString();
            if (string.IsNullOrWhiteSpace(authHeader) || 
                !authHeader.StartsWith("Basic ",StringComparison.OrdinalIgnoreCase))
            {
                return AuthenticateResult.NoResult();
            }
            var token = authHeader["Basic ".Length..].Trim();
            string decoded;
            try
            {
                var credentialBytes = Convert.FromBase64String(token);
                //username:password þeklinde bilgi gelir. Örn: mstfshn271:1234
                decoded = Encoding.UTF8.GetString(credentialBytes);
            }
            catch 
            {
                return AuthenticateResult.Fail("Invalid Token");
            }
            var seperatorIndex =decoded.IndexOf(':');
            if (seperatorIndex <= 0) 
            { 
                return AuthenticateResult.Fail("Invalid Token Format"); 
            }

            var userName = decoded[..seperatorIndex];
            var password = decoded[(seperatorIndex+1)..];
            var loginDto = new LoginUserDto { Email = userName, Password = password };
            
            var result = await usersService.LoginAsync(loginDto);
            if (!result.IsSuccess) 
            {
                return AuthenticateResult.Fail("Wrong Username or Password.");
            }

            var claims = new List<Claim> 
            {
                new(ClaimTypes.Name, userName), 
            };
            var identity= new ClaimsIdentity(claims);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal,Scheme.Name);

            return AuthenticateResult.Success(ticket);
        }
    }
}
