using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using School.API.Data.Entities;

namespace School.API.Data
{
  public class SchoolAuthDbContext(DbContextOptions<SchoolAuthDbContext> options) : IdentityDbContext(options)
  {

    public DbSet<RefreshToken> RefreshTokens { get; set; }
    protected override void OnModelCreating(ModelBuilder builder)
    {
      base.OnModelCreating(builder);

      builder.Entity<IdentityRole>().HasData
        (
          new IdentityRole()
          {
            Id = "d970b1bf-6488-4bde-8900-3e4ea90d0100",
            ConcurrencyStamp = "d970b1bf-6488-4bde-8900-3e4ea90d0100",
            Name = "SuperAdmin",
            NormalizedName = "SUPERADMIN"
          },
          new IdentityRole()
          {
            Id = "d970b1bf-6488-4bde-8900-3e4ea90d0499",
            ConcurrencyStamp = "d970b1bf-6488-4bde-8900-3e4ea90d0499",
            Name = "Admin",
            NormalizedName = "ADMIN"
          },
          new IdentityRole()
          {
            Id = "d970b1bf-6488-4bde-8900-3e4ea90d0300",
            ConcurrencyStamp = "d970b1bf-6488-4bde-8900-3e4ea90d0300",
            Name = "User",
            NormalizedName = "USER"
          }
        );
    }
  }
}
