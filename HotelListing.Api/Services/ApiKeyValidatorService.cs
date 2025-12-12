using HotelListing.Api.Contracts;

namespace HotelListing.Api.Services
{
    public class ApiKeyValidatorService(IConfiguration cfg) : IApiKeyValidatorService
    {
        public Task<bool> IsValidAsync(string apiKey, CancellationToken ct = default)
        {
            return Task.FromResult(apiKey.Equals(cfg["ApiKey"]));
        } //Öðren
    }
}
