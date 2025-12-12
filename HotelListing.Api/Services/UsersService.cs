using AutoMapper;
using HotelListing.Api.Contracts;
using HotelListing.Api.DTOs.Auth;
using HotelListing.Api.Results;
using Microsoft.AspNetCore.Identity;
using System.Text.RegularExpressions;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using HotelListing.Api.Entities;


namespace HotelListing.Api.Services;
public class UsersService
    (UserManager<ApplicationUser> manager, IMapper mapper, IConfiguration configuration) : IUsersService
{

    public async Task<Result<RegisteredUserDto>> RegisterAsync(RegisterUserDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Role))
        {
            dto.Role = "User";
        }
        var user = mapper.Map<ApplicationUser>(dto);
        var result = await manager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => new Error(ErrorCodes.BadRequest, e.Description)).ToArray();
            return Result<RegisteredUserDto>.BadRequest(errors);
        }
        await manager.AddToRoleAsync(user, dto.Role);

        var registeredUser = mapper.Map<RegisteredUserDto>(user);
        return Result<RegisteredUserDto>.Success(registeredUser);
    }
    public async Task<Result<string>> LoginAsync(LoginUserDto dto)
    {
        var user = await manager.FindByEmailAsync(dto.Email);

        if (user is null)
        {
            return Result<string>.Failure(new Error(ErrorCodes.BadRequest, "Hatalý Kullanýcý Bilgileri"));
        }

        var validation = await manager.CheckPasswordAsync(user, dto.Password);
        if (validation is false)
        {
            return Result<string>.Failure(new Error(ErrorCodes.BadRequest, "Hatalý Kullanýcý Bilgileri"));
        }
        var token = await GenerateToken(user);
        return Result<string>.Success(token);
    }



    public async Task<string> GenerateToken(ApplicationUser user) 
    {
        //Set basic user claims
        
        // Claim listemizi oluþtururken claim'in içermesi gereken deðerleri key value pair þeklinde hazýrlýyoruz.
        //Claim class'ýnda standart isimlendirmeler vardýr sub,email,jti gibi.
        //Program.cs'de zorunlu tuttuklarýmýzýn deðerlerini atýyoruz.

        var claims = new List<Claim>()
        {
            new Claim(JwtRegisteredClaimNames.Sub,user.Id),
            new Claim(JwtRegisteredClaimNames.Email,user.Email),
            //Claim'i kontrol ettiðimizde kopyalanmadýðýný, çalýnmadýðýný doðrulamaya yarar.
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(JwtRegisteredClaimNames.Name,user.FullName)
        };

        //Set user role claims

        var roles = await manager.GetRolesAsync(user);
        //Claim class'ýnýn key kýsmýnda ClaimTypes kullandýk çünkü ASP.NET Core identity kullanýyoruz ve bunun key deðerleri
        //JWT key deðerlerinden farklý bir standarta ve isimlendirmeye sahip.
        var RoleClaims = roles.Select(r => new Claim(ClaimTypes.Role,r)).ToList();

        //Ýki listedeki tekrar eden deðerleri silerek birleþtirdik.
        claims = claims.Union(RoleClaims).ToList();

        //Set JWT Private Security Key


        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JwtSettings:Key"]));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);


        //Create an encoded token
        var token = new JwtSecurityToken
            (
                issuer: configuration["JwtSettings:Issuer"],
                audience: configuration["JwtSettings:Auidence"],
                claims: claims, expires: 
                DateTime.UtcNow.AddMinutes(Convert.ToInt32(configuration["JwtSettings:DurationMinutes"])),
                signingCredentials: credentials
            );

        //Return Token
        return new JwtSecurityTokenHandler().WriteToken(token);

    }
}
