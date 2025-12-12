using HotelListing.Api.Constants;
using HotelListing.Api.Contracts;
using HotelListing.Api.Data;
using HotelListing.Api.Entities;
using HotelListing.Api.Handlers;
using HotelListing.Api.MappingProfiles;
using HotelListing.Api.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Scalar.AspNetCore;

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the IoC container.
        var connectionString = builder.Configuration.GetConnectionString("HotelListingDbConnectionString");
        builder.Services.AddDbContext<HotelListingDbContext>(options => options.UseSqlServer(connectionString));
        //builder.Services.AddIdentity<>(); kullanmadýk çünkü UI yok sadece bir api projesiyiz.
        builder.Services.AddIdentityApiEndpoints<ApplicationUser>(opt => 
        {
            opt.Password.RequireNonAlphanumeric = false;
            opt.Password.RequiredLength = 6;
            opt.User.AllowedUserNameCharacters =
                "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
        }).AddRoles<IdentityRole>()
          .AddEntityFrameworkStores<HotelListingDbContext>();


        //Farklý yapýlarda Authentication eklememize yarar. 
        builder.Services.AddAuthentication(options =>
        {
            //Endpointte manuel deðiþiklik olmadýkça kullanýlacak auth yapýsý

            //Api Key Auth için ayarlar
            //options.DefaultAuthenticateScheme = AuthenticationDefaults.ApiKeyScheme;
            //options.DefaultChallengeScheme = AuthenticationDefaults.ApiKeyScheme;

            //JWT için ayarlar direkt asp.net'in saðladýðý jwt class'larýndan geliyor
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
            //Kullanýlacak bu Authentication yapýlarýnýn þema seçimi ve ayarlarý
            .AddScheme<AuthenticationSchemeOptions, BasicAuthenticationHandler>
            (AuthenticationDefaults.BasicScheme, _ => { })
            .AddScheme<AuthenticationSchemeOptions, ApiKeyAuthenticationHandler>
            (AuthenticationDefaults.ApiKeyScheme, _ => { })
            //JWT için yine kendi methodu var.
            .AddJwtBearer(opt =>
            {
                opt.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,

                    ValidIssuer = builder.Configuration["JWTSettings:Issuer"],
                    ValidAudience = builder.Configuration["JWTSettings:Auidence"],
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(builder.Configuration["JWTSettings:Key"])),
                    ClockSkew = TimeSpan.Zero


                };
            });
            
        builder.Services.AddAuthorization();

        builder.Services.AddScoped<ICountriesService, CountriesService>();
        builder.Services.AddScoped<IHotelsService, HotelsService>();
        builder.Services.AddScoped<IUsersService, UsersService>();
        builder.Services.AddScoped<IApiKeyValidatorService, ApiKeyValidatorService>();
        builder.Services.AddAutoMapper(cfg =>
        {
            cfg.AddProfile<HotelMappingProfile>();
            cfg.AddProfile<CountryMappingProfile>();
            cfg.AddProfile<AuthMappingProfile>();
        });

        builder.Services.AddControllers()
            .AddJsonOptions(opt =>
            {   //Db entitylerimizdeki navigation property'lerin içerisinde verileri alýrken döngüde kalmasýn diye ekledik.
                //Bir api veri çekerken gidip tek tek property'lere bakýyor
                //ve include ile çektiðimiz veri varsa navigation prop ile
                //gidip o verileri de almayý deniyor ve loop'ta kalýyor iþte bunu önlemeye yarýyor.
                opt.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
            });
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        var app = builder.Build();

        //MapGroup ile url prefix'ini standartize ettik. Zorunlu deðil kendi controller'larýmýzý da kurabilirdik.
        //MapIdentityApi ile ASP.NET'in bizim için endpointleri kurmasýný saðladýk.
        app.MapGroup("api/aspauth").MapIdentityApi<ApplicationUser>();
        // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference(
                    "api/scalar",
                    opt=> opt.Theme=ScalarTheme.Mars);
                
                app.MapGet("/", () => Results.Redirect("/api/scalar"));
            }


        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}