using HotelListing.Api.Contracts;
using HotelListing.Api.DTOs.Auth;
using HotelListing.Api.Results;
using HotelListing.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelListing.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class AuthController(IUsersService service) : BaseApiController
    {
        [HttpPost("register")]
        public async Task<ActionResult<RegisteredUserDto>> Register(RegisterUserDto dto) 
        {
            var result = await service.RegisterAsync(dto);
            return ToActionResult(result);
        }

        [HttpPost("login")]
        public async Task<ActionResult<string>> LoginAsync(LoginUserDto dto) 
        {
            var result = await service.LoginAsync(dto);
            return ToActionResult(result);
        }
    }
}
