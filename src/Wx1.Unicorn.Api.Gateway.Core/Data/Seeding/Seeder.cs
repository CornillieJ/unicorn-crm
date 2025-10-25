using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Gateway.Core.Entities;
namespace Wx1.Unicorn.Api.Gateway.Core.Data.Seeding;

public static class Seeder
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        #region Get data
        
        //Example of seeding, build seeding in separate method 
        IEnumerable<ApplicationUser> users = GetUsers();
        
        #endregion Get data
        
        #region hasData methods
        
        modelBuilder.Entity<ApplicationUser>().HasData(users);
        
        #endregion hasData methods
    }
    
    private static IEnumerable<ApplicationUser> GetUsers()
    {
        ApplicationUser[] users =
        [
            new ApplicationUser
            {
                Id = "00000000-0000-0000-0000-000000000001",
                Email = "admin@howest.be",
                UserName = "admin",
                EmailConfirmed = true,
                SecurityStamp = "MQJ6FFIGKZG6HDXPLT2ZKZ7RY9AK1LMN",
                ConcurrencyStamp = "6c42ag5f-4df6-4e9e-afd5-98884a8b7c4d",
            },
        ];
        PasswordHasher<ApplicationUser> hasher = new PasswordHasher<ApplicationUser>();
        string hash1 = hasher.HashPassword(users[0], "Test123?");
        users[0].PasswordHash = hash1;
        return users;
    }
}