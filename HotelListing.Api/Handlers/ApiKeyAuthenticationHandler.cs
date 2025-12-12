using Azure.Core;
using HotelListing.Api.Constants;
using HotelListing.Api.Contracts;
using HotelListing.Api.DTOs.Auth;
using HotelListing.Api.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;

namespace HotelListing.Api.Handlers
{
    public class ApiKeyAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder endcoder,
        IApiKeyValidatorService apiValidatorService
        ) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, endcoder)
    {
        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            string apiKey = string.Empty;
            //Basic Auth için req. header'da Authorization verisi yoksa return ediyoruz.
            if (Request.Headers.TryGetValue
                (AuthenticationDefaults.ApiKeyHeaderName, out var authHeaderValues))
            {
                apiKey = authHeaderValues.ToString();
            }
            if (string.IsNullOrEmpty(apiKey)) 
            {
                return AuthenticateResult.NoResult();
            }

            var valid = await apiValidatorService.IsValidAsync(apiKey,Context.RequestAborted);
            if (!valid) { return AuthenticateResult.Fail("Invalid Api Key"); }

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, "apiKey"),
                new(ClaimTypes.Name, "ApiKeyClient")
            };

            var identity = new ClaimsIdentity(claims);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, Scheme.Name);

            return AuthenticateResult.Success(ticket);
        }
    }
}
