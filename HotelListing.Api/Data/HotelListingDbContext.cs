using HotelListing.Api.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace HotelListing.Api.Data;

//IdentityDbContext kullanýyoruz çünkü ASP.NET Core Identity ile doðrulama yapacaðýz.
public class HotelListingDbContext: IdentityDbContext<ApplicationUser,IdentityRole,string>
{
    public HotelListingDbContext(DbContextOptions<HotelListingDbContext> options)
        : base(options)
    {
    }
    public DbSet<Country> Countries { get; set; }
    public DbSet<Hotel> Hotels { get; set; }
    public DbSet<Guest> Guests { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<HotelAdmin> HotelAdmins { get; set; }
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        builder.Entity<Booking>()
                .Property(b => b.TotalAmount).HasPrecision(18, 2);
        builder.Entity<Hotel>().Property(h=>h.AmountPerNight).HasPrecision(18, 2);
    }
}
