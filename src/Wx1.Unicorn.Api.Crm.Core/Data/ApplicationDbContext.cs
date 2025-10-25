using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Crm.Core.Data.Seeding;
using Wx1.Unicorn.Api.Crm.Core.Entities;
namespace Wx1.Unicorn.Api.Crm.Core.Data;

public class ApplicationDbContext: IdentityDbContext<ApplicationUser>
{
    private const string Schema = "CRM";
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    // DbSets
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        //This is just an example, this config is not necessary
        #region ApplicationUser 
        modelBuilder.Entity<ApplicationUser>()
            .Property(g => g.Email)
            .HasMaxLength(200);
        #endregion ApplicationUser
        
        Seeder.Seed(modelBuilder);
        base.OnModelCreating(modelBuilder);
    }
}