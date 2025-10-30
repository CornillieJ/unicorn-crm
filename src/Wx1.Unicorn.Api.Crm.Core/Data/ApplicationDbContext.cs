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
        modelBuilder.Entity<ApplicationUser>()
            .Property(g => g.Email)
            .HasMaxLength(200)
            .IsRequired();
        modelBuilder.Entity<ApplicationUser>()
            .Property(g => g.UserName)
            .IsRequired();
        #endregion ApplicationUser

        #region Amenity
        modelBuilder.Entity<Amenity>()
            .Property(a => a.Name)
            .HasMaxLength(100)
            .IsRequired();
        #endregion Amenity

        #region ClearanceLevel
        modelBuilder.Entity<ClearanceLevel>()
            .Property(c => c.Name)
            .HasMaxLength(50)
            .IsRequired();
        #endregion ClearanceLevel

        #region Country
        modelBuilder.Entity<Country>()
            .Property(c => c.Name)
            .HasMaxLength(100)
            .IsRequired();
        modelBuilder.Entity<Country>()
            .Property(c => c.Abbreviation)
            .HasMaxLength(3)
            .IsRequired();
        #endregion Country

        #region Department
        modelBuilder.Entity<Department>()
            .Property(d => d.Name)
            .HasMaxLength(100)
            .IsRequired();
        modelBuilder.Entity<Department>()
            .HasMany(d => d.PointsOfContact)
            .WithOne(poc => poc.Department)
            .HasForeignKey(poc => poc.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Department>().Property(d => d.Description).HasMaxLength(500);
        modelBuilder.Entity<Department>().Property(d => d.Street).HasMaxLength(200);
        modelBuilder.Entity<Department>().Property(d => d.Number).HasMaxLength(20);
        modelBuilder.Entity<Department>().Property(d => d.PostalCode).HasMaxLength(20);
        modelBuilder.Entity<Department>().Property(d => d.City).HasMaxLength(100);
        #endregion Department

        #region Document
        modelBuilder.Entity<Document>()
            .Property(d => d.DocumentUrl)
            .HasMaxLength(500)
            .IsRequired();
        modelBuilder.Entity<Document>()
            .HasOne(d => d.Person)
            .WithMany(p => p.Documents)
            .HasForeignKey(d => d.PersonId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Document>().Property(d => d.Description).HasMaxLength(500);
        #endregion Document

        #region DocumentType
        modelBuilder.Entity<DocumentType>()
            .Property(dt => dt.Name)
            .HasMaxLength(100)
            .IsRequired();
        modelBuilder.Entity<DocumentType>().Property(dt => dt.Description).HasMaxLength(500);
        #endregion DocumentType

        #region History
        modelBuilder.Entity<History>()
            .Property(h => h.Title)
            .HasMaxLength(200)
            .IsRequired();
        modelBuilder.Entity<History>()
            .HasOne(h => h.Person)
            .WithMany(p => p.Histories)
            .HasForeignKey(h => h.PersonId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<History>().Property(h => h.Description).HasMaxLength(1000);
        modelBuilder.Entity<History>()
            .Property(h => h.StartDate)
            .IsRequired();
        modelBuilder.Entity<History>()
            .Property(h => h.EndDate);
        #endregion History

        #region HistoryType
        modelBuilder.Entity<HistoryType>()
            .Property(ht => ht.Name)
            .HasMaxLength(100)
            .IsRequired();
        modelBuilder.Entity<HistoryType>().Property(ht => ht.Description).HasMaxLength(500);
        #endregion HistoryType

        #region Insight
        modelBuilder.Entity<Insight>()
            .Property(i => i.Content)
            .HasMaxLength(2000)
            .IsRequired();
        modelBuilder.Entity<Insight>()
            .HasOne(i => i.Person)
            .WithMany(p => p.Insights)
            .HasForeignKey(i => i.PersonId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion Insight

        #region InsightType
        modelBuilder.Entity<InsightType>()
            .Property(it => it.Name)
            .HasMaxLength(100)
            .IsRequired();
        modelBuilder.Entity<InsightType>().Property(it => it.Description).HasMaxLength(500);
        #endregion InsightType

        #region LicensePlate
        modelBuilder.Entity<LicensePlate>()
            .Property(lp => lp.Plate)
            .HasMaxLength(20)
            .IsRequired();
        #endregion LicensePlate

        #region Organisation
        modelBuilder.Entity<Organisation>()
            .Property(o => o.Name)
            .HasMaxLength(200)
            .IsRequired();
        modelBuilder.Entity<Organisation>().Property(o => o.Description).HasMaxLength(1000);
        #endregion Organisation

        #region OrganisationType
        modelBuilder.Entity<OrganisationType>()
            .Property(ot => ot.Name)
            .HasMaxLength(100)
            .IsRequired();
        modelBuilder.Entity<OrganisationType>().Property(ot => ot.Description).HasMaxLength(500);
        #endregion OrganisationType

        #region Person
        modelBuilder.Entity<Person>()
            .Property(p => p.FirstName)
            .HasMaxLength(100)
            .IsRequired();
        modelBuilder.Entity<Person>()
            .Property(p => p.LastName)
            .HasMaxLength(100)
            .IsRequired();
        modelBuilder.Entity<Person>()
            .Property(p => p.Email)
            .HasMaxLength(200);
        modelBuilder.Entity<Person>()
            .HasOne(p => p.ClearanceLevel)
            .WithMany(c => c.People)
            .HasForeignKey(p => p.ClearanceLevelId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Person>()
            .HasOne(p => p.Country)
            .WithMany(c => c.People)
            .HasForeignKey(p => p.CountryId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Person>()
           .HasOne(p => p.Department)
           .WithMany(d => d.People)
           .HasForeignKey(p => p.DepartmentId)
           .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Person>().Property(p => p.Phone).HasMaxLength(50);
        modelBuilder.Entity<Person>().Property(p => p.Mobile).HasMaxLength(50);
        modelBuilder.Entity<Person>().Property(p => p.Street).HasMaxLength(200);
        modelBuilder.Entity<Person>().Property(p => p.Number).HasMaxLength(20);
        modelBuilder.Entity<Person>().Property(p => p.PostalCode).HasMaxLength(20);
        modelBuilder.Entity<Person>().Property(p => p.City).HasMaxLength(100);
        modelBuilder.Entity<Person>().Property(p => p.Website).HasMaxLength(200);
        #endregion Person

        #region PointOfContact
        modelBuilder.Entity<PointOfContact>()
            .Property(poc => poc.Name)
            .HasMaxLength(200)
            .IsRequired();
        modelBuilder.Entity<PointOfContact>()
            .Property(poc => poc.EmailAddress)
            .HasMaxLength(200);
        modelBuilder.Entity<PointOfContact>()
            .HasOne(poc => poc.Person)
            .WithMany(p => p.PointsOfContact)
            .HasForeignKey(poc => poc.PersonId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<PointOfContact>()
            .HasOne(poc => poc.Department)
            .WithMany(d => d.PointsOfContact)
            .HasForeignKey(poc => poc.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<PointOfContact>().Property(poc => poc.Phone).HasMaxLength(50);
        modelBuilder.Entity<PointOfContact>().Property(poc => poc.Mobile).HasMaxLength(50);
        #endregion PointOfContact

        #region Position
        modelBuilder.Entity<Position>()
            .Property(p => p.Title)
            .HasMaxLength(100)
            .IsRequired();
        #endregion Position

        #region Relation
        // modelBuilder.Entity<Relation>()
        //     .HasIndex(r => new { r.Person1Id, r.Person2Id })
        //     .IsUnique();
        modelBuilder.Entity<Relation>()
            .HasOne(r => r.Person1)
            .WithMany(p => p.RelationsAsPerson1)
            .HasForeignKey(r => r.Person1Id)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();
        modelBuilder.Entity<Relation>()
            .HasOne(r => r.Person2)
            .WithMany(p => p.RelationsAsPerson2)
            .HasForeignKey(r => r.Person2Id)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();
        //modelBuilder.Entity<Relation>()
        //    .HasOne(r => r.Person1)
        //    .WithMany(p => p.RelationsAsPerson1)
        //    .HasForeignKey(r => r.Person1Id)
        //    .OnDelete(DeleteBehavior.Restrict)
        //    .IsRequired();
        //modelBuilder.Entity<Relation>()
        //    .HasOne(r => r.Person2)
        //    .WithMany(p => p.RelationsAsPerson2)
        //    .HasForeignKey(r => r.Person2Id)
        //    .OnDelete(DeleteBehavior.Restrict)
        //    .IsRequired();
        #endregion

        #region Service
        modelBuilder.Entity<Service>()
            .Property(s => s.Name)
            .HasMaxLength(200)
            .IsRequired();
        modelBuilder.Entity<Service>()
            .Property(s => s.Street)
            .HasMaxLength(200);
        modelBuilder.Entity<Service>()
            .Property(p => p.Number)
            .HasMaxLength(20);
        modelBuilder.Entity<Service>()
            .Property(s => s.PostalCode)
            .HasMaxLength(20);
        modelBuilder.Entity<Service>()
            .Property(s => s.City)
            .HasMaxLength(100);
        #endregion Service

        Seeder.Seed(modelBuilder);
        base.OnModelCreating(modelBuilder);
    }
}
