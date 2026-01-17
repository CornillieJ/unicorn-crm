using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Gateway.Core.Data.Seeding;
using Wx1.Unicorn.Api.Gateway.Core.Entities;

namespace Wx1.Unicorn.Api.Gateway.Core.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    private const string Schema = "Gateway";

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    // DbSets
    public DbSet<ClassificationClearance> ClassificationClearances { get; set; }
    public DbSet<Encounter> Encounters { get; set; }
    public DbSet<Location> Locations { get; set; }
    public DbSet<Logistic> Logistics { get; set; }
    public DbSet<LogisticType> LogisticTypes { get; set; }
    public DbSet<LogisticProgressStatus> LogisticsProgressStatuses { get; set; }
    public DbSet<LogisticSecurityLevel> LogisticSecurityLevels { get; set; }
    public DbSet<MeetingAttendee> MeetingAttendees { get; set; }
    public DbSet<MeetingHost> MeetingHosts { get; set; }
    public DbSet<PersonProject> PersonProjects { get; set; }
    public DbSet<LocationMeeting> LocationMeetings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        #region Location
        modelBuilder.Entity<Location>().Property(l => l.Name).HasMaxLength(200);
        modelBuilder.Entity<Location>().Property(l => l.Street).HasMaxLength(200);
        modelBuilder.Entity<Location>().Property(l => l.Number).HasMaxLength(20);
        modelBuilder.Entity<Location>().Property(l => l.City).HasMaxLength(100);
        modelBuilder.Entity<Location>().Property(l => l.PostalCode).HasMaxLength(20);
        #endregion Location

        #region Logistic
        modelBuilder.Entity<Logistic>().Property(l => l.ExtraInfo).HasMaxLength(1000);
        modelBuilder.Entity<Logistic>().Property(l => l.Description).HasMaxLength(500);
        modelBuilder.Entity<Logistic>().Property(l => l.Price).HasPrecision(18, 2);
        modelBuilder
            .Entity<Logistic>()
            .HasOne(l => l.StartLocation)
            .WithMany(loc => loc.LogisticsWithThisStartLocation)
            .HasForeignKey(l => l.StartLocationId)
            .OnDelete(DeleteBehavior.Restrict); // No deleting of Location if Logistics exist
        modelBuilder
            .Entity<Logistic>()
            .HasOne(l => l.EndLocation)
            .WithMany(loc => loc.LogisticsWithThisEndLocation)
            .HasForeignKey(l => l.EndLocationId)
            .OnDelete(DeleteBehavior.Restrict); // No deleting of Location if Logistics exist
        #endregion Logistic


        #region LocationMeeting (nieuw)
        modelBuilder.Entity<LocationMeeting>()
                  .HasOne(e => e.Location)
                  .WithMany(l => l.LocationMeetings)
                  .HasForeignKey(e => e.LocationId)
                  .OnDelete(DeleteBehavior.Cascade);
        #endregion


        #region LogisticType
        modelBuilder.Entity<LogisticType>().Property(lt => lt.Name).HasMaxLength(100);
        #endregion LogisticType

        #region LogisticProgressStatus
        modelBuilder.Entity<LogisticProgressStatus>().Property(lt => lt.Name).HasMaxLength(100);
        modelBuilder
            .Entity<LogisticProgressStatus>()
            .Property(lt => lt.Description)
            .HasMaxLength(200);
        #endregion LogisticProgressStatus


        #region LogisticSecurityLevel
        modelBuilder.Entity<LogisticSecurityLevel>().Property(lt => lt.Name).HasMaxLength(100);
        modelBuilder
            .Entity<LogisticSecurityLevel>()
            .Property(lt => lt.Description)
            .HasMaxLength(200);
        #endregion LogisticSecurityLevel

        Seeder.Seed(modelBuilder);
        base.OnModelCreating(modelBuilder);
    }
}
