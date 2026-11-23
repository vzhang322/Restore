using API.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace API.Data;

public class StoreContext(DbContextOptions options)  : IdentityDbContext<User>(options)
{
  public DbSet<Product> Products { get; set; }
  public DbSet<Basket>  Baskets { get; set; }

  protected override void OnModelCreating(ModelBuilder builder)
  {
    base.OnModelCreating(builder);

    builder.Entity<IdentityRole>()
        .HasData(
          new IdentityRole {Id = "a93d8656-3b29-4253-afa5-cc5d59c63794", ConcurrencyStamp = "Member", Name = "Member", NormalizedName = "MEMBER"},
          new IdentityRole {Id = "4ae1b6e7-0a26-442f-9ec7-09f49719d928", ConcurrencyStamp = "Admin", Name = "Admin", NormalizedName = "ADMIN"}
        );
  }
  
}
