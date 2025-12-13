using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HotelListing.Api.Data
{
    public class RoleConfigurations : IEntityTypeConfiguration<IdentityRole>
    {
        public void Configure(EntityTypeBuilder<IdentityRole> builder)
        {
            builder.HasData
                (
                new IdentityRole
                {
                    Id = "34356e33-bb09-4e42-8e43-6a889f9a2ae5",
                    Name = "Admin",
                    NormalizedName = "ADMIN"

                },
                new IdentityRole 
                {
                    Id= "b6010d45-a3b9-4865-8f42-9604a0a48a9e",
                    Name="User",
                    NormalizedName="USER"
                },
                new IdentityRole
                {
                    Id = "789ed43c-2b2b-4874-8f75-604c36363882",
                    Name = "Guest",
                    NormalizedName = "GUEST"
                },                
                new IdentityRole
                {
                    Id = "1e7f5e32-57a7-4677-a655-a2ef1f5c9e3e",
                    Name = "HotelAdmin",
                    NormalizedName = "HOTELADMIN"
                }
            );
        }
    }
}
