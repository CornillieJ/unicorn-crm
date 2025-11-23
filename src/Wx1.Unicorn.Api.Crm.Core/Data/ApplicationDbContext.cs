using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Crm.Core.Data.Seeding;
using Wx1.Unicorn.Api.Crm.Core.Entities;

namespace Wx1.Unicorn.Api.Crm.Core.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    private const string Schema = "CRM";

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    // DbSets
    public DbSet<Amenity> Amenities { get; set; }
    public DbSet<ClearanceLevel> ClearanceLevels { get; set; }
    public DbSet<Country> Countries { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Document> Documents { get; set; }
    public DbSet<DocumentType> DocumentTypes { get; set; }
    public DbSet<History> Histories { get; set; }
    public DbSet<HistoryType> HistoryTypes { get; set; }
    public DbSet<Insight> Insights { get; set; }
    public DbSet<InsightType> InsightTypes { get; set; }
    public DbSet<LicensePlate> LicensePlates { get; set; }
    public DbSet<Organisation> Organisations { get; set; }
    public DbSet<OrganisationType> OrganisationTypes { get; set; }
    public DbSet<Person> People { get; set; }
    public DbSet<PointOfContact> PointsOfContact { get; set; }
    public DbSet<Position> Positions { get; set; }
    public DbSet<Relation> Relations { get; set; }
    public DbSet<Service> Services { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        //This is just an example, this config is not necessary
        #region ApplicationUser
        modelBuilder
            .Entity<ApplicationUser>()
            .Property(g => g.Email)
            .HasMaxLength(200)
            .IsRequired();
        modelBuilder.Entity<ApplicationUser>().Property(g => g.UserName).IsRequired();
        #endregion ApplicationUser

        #region Amenity
        modelBuilder.Entity<Amenity>().Property(a => a.Name).HasMaxLength(100).IsRequired();
        #endregion Amenity

        #region ClearanceLevel
        modelBuilder.Entity<ClearanceLevel>().Property(c => c.Name).HasMaxLength(50).IsRequired();
        #endregion ClearanceLevel

        #region Country
        modelBuilder.Entity<Country>().Property(c => c.Name).HasMaxLength(100).IsRequired();
        modelBuilder.Entity<Country>().Property(c => c.Abbreviation).HasMaxLength(3).IsRequired();
        #endregion Country

        #region Department
        modelBuilder
            .Entity<Department>()
            .HasMany(d => d.PointsOfContact)
            .WithOne(poc => poc.Department)
            .HasForeignKey(poc => poc.DepartmentId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<Department>().Property(d => d.Name).HasMaxLength(100).IsRequired();
        modelBuilder.Entity<Department>().Property(d => d.Description).HasMaxLength(500);
        modelBuilder.Entity<Department>().Property(d => d.Street).HasMaxLength(200);
        modelBuilder.Entity<Department>().Property(d => d.Number).HasMaxLength(20);
        modelBuilder.Entity<Department>().Property(d => d.PostalCode).HasMaxLength(20);
        modelBuilder.Entity<Department>().Property(d => d.City).HasMaxLength(100);
        #endregion Department

        #region Document
        modelBuilder.Entity<Document>().Property(d => d.DocumentUrl).HasMaxLength(500).IsRequired();
        modelBuilder.Entity<Document>().Property(d => d.Description).HasMaxLength(500);
        modelBuilder.Entity<Document>().Property(d => d.Name).HasMaxLength(100);
        modelBuilder.Entity<Document>().Property(d => d.ContentType).HasMaxLength(100);
        #endregion Document

        #region DocumentType
        modelBuilder
            .Entity<DocumentType>()
            .HasMany(dt => dt.Documents)
            .WithOne(d => d.Type)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<DocumentType>().Property(dt => dt.Name).HasMaxLength(100).IsRequired();
        modelBuilder.Entity<DocumentType>().Property(dt => dt.Description).HasMaxLength(500);
        #endregion DocumentType

        #region History
        modelBuilder.Entity<History>().Property(h => h.Title).HasMaxLength(200).IsRequired();
        modelBuilder.Entity<History>().Property(h => h.Description).HasMaxLength(1000);
        modelBuilder.Entity<History>().Property(h => h.StartDate).IsRequired();
        #endregion History

        #region HistoryType
        modelBuilder
            .Entity<HistoryType>()
            .HasMany(ht => ht.Histories)
            .WithOne(h => h.HistoryType)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<HistoryType>().Property(ht => ht.Name).HasMaxLength(100).IsRequired();
        modelBuilder.Entity<HistoryType>().Property(ht => ht.Description).HasMaxLength(500);
        #endregion HistoryType

        #region Insight
        modelBuilder.Entity<Insight>().Property(i => i.Content).HasMaxLength(2000).IsRequired();
        #endregion Insight

        #region InsightType
        modelBuilder
            .Entity<InsightType>()
            .HasMany(it => it.Insights)
            .WithOne(i => i.Type)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<InsightType>().Property(it => it.Name).HasMaxLength(100).IsRequired();
        modelBuilder.Entity<InsightType>().Property(it => it.Description).HasMaxLength(500);
        #endregion InsightType

        #region LicensePlate
        modelBuilder.Entity<LicensePlate>().Property(lp => lp.Plate).HasMaxLength(20).IsRequired();
        #endregion LicensePlate

        #region Organisation
        modelBuilder
            .Entity<Organisation>()
            .HasMany(o => o.Departments)
            .WithOne(d => d.Organisation)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<Organisation>().Property(o => o.Name).HasMaxLength(200).IsRequired();
        modelBuilder.Entity<Organisation>().Property(o => o.Description).HasMaxLength(1000);
        #endregion Organisation

        #region OrganisationType
        modelBuilder
            .Entity<OrganisationType>()
            .HasMany(ot => ot.Organisations)
            .WithOne(o => o.Type)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder
            .Entity<OrganisationType>()
            .Property(ot => ot.Name)
            .HasMaxLength(100)
            .IsRequired();
        modelBuilder.Entity<OrganisationType>().Property(ot => ot.Description).HasMaxLength(500);
        #endregion OrganisationType

        #region Person
        modelBuilder
            .Entity<Person>()
            .HasMany(p => p.RelationsAsPerson1)
            .WithOne(r => r.Person1)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder
            .Entity<Person>()
            .HasMany(p => p.RelationsAsPerson2)
            .WithOne(r => r.Person2)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder
            .Entity<Person>()
            .HasMany(p => p.Insights)
            .WithOne(x => x.Person)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder
            .Entity<Person>()
            .HasMany(p => p.Histories)
            .WithOne(x => x.Person)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder
            .Entity<Person>()
            .HasMany(p => p.Documents)
            .WithOne(x => x.Person)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder
            .Entity<Person>()
            .HasMany(p => p.PointsOfContact)
            .WithOne(x => x.Person)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<Person>().Property(p => p.FirstName).HasMaxLength(100).IsRequired();
        modelBuilder.Entity<Person>().Property(p => p.LastName).HasMaxLength(100).IsRequired();
        modelBuilder.Entity<Person>().Property(p => p.Email).HasMaxLength(200);
        modelBuilder.Entity<Person>().Property(p => p.Phone).HasMaxLength(50);
        modelBuilder.Entity<Person>().Property(p => p.Mobile).HasMaxLength(50);
        modelBuilder.Entity<Person>().Property(p => p.Street).HasMaxLength(200);
        modelBuilder.Entity<Person>().Property(p => p.Number).HasMaxLength(20);
        modelBuilder.Entity<Person>().Property(p => p.PostalCode).HasMaxLength(20);
        modelBuilder.Entity<Person>().Property(p => p.City).HasMaxLength(100);
        modelBuilder.Entity<Person>().Property(p => p.Website).HasMaxLength(200);
        #endregion Person

        #region PointOfContact
        modelBuilder
            .Entity<PointOfContact>()
            .HasOne(poc => poc.Person)
            .WithMany(p => p.PointsOfContact)
            .OnDelete(DeleteBehavior.NoAction);
        modelBuilder
            .Entity<PointOfContact>()
            .HasOne(poc => poc.Department)
            .WithMany(p => p.PointsOfContact)
            .OnDelete(DeleteBehavior.NoAction);
        modelBuilder.Entity<PointOfContact>().Property(poc => poc.Name).HasMaxLength(200);
        modelBuilder.Entity<PointOfContact>().Property(poc => poc.EmailAddress).HasMaxLength(200);
        modelBuilder.Entity<PointOfContact>().Property(poc => poc.Phone).HasMaxLength(50);
        modelBuilder.Entity<PointOfContact>().Property(poc => poc.Mobile).HasMaxLength(50);
        #endregion PointOfContact

        #region Position
        modelBuilder.Entity<Position>().Property(p => p.Title).HasMaxLength(100).IsRequired();
        #endregion Position

        #region Relation
        modelBuilder
            .Entity<Relation>()
            .HasOne(r => r.Person1)
            .WithMany(p => p.RelationsAsPerson1)
            .HasForeignKey(r => r.Person1Id)
            .OnDelete(DeleteBehavior.NoAction);
        modelBuilder
            .Entity<Relation>()
            .HasOne(r => r.Person2)
            .WithMany(p => p.RelationsAsPerson2)
            .HasForeignKey(r => r.Person2Id)
            .OnDelete(DeleteBehavior.NoAction);
        #endregion

        #region Service
        modelBuilder.Entity<Service>().Property(s => s.Name).HasMaxLength(200).IsRequired();
        modelBuilder.Entity<Service>().Property(s => s.Street).HasMaxLength(200);
        modelBuilder.Entity<Service>().Property(p => p.Number).HasMaxLength(20);
        modelBuilder.Entity<Service>().Property(s => s.PostalCode).HasMaxLength(20);
        modelBuilder.Entity<Service>().Property(s => s.City).HasMaxLength(100);
        #endregion Service

        Seeder.Seed(modelBuilder);
        base.OnModelCreating(modelBuilder);
    }
}
