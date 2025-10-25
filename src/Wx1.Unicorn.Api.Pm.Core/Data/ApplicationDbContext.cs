using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Pm.Core.Data.Seeding;
using Wx1.Unicorn.Api.Pm.Core.Entities;
namespace Wx1.Unicorn.Api.Pm.Core.Data;

public class ApplicationDbContext: IdentityDbContext<ApplicationUser>
{
    private const string Schema = "Pm";
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    // DbSets
    public DbSet<ClassificationLevel> ClassificationLevels { get; set; }
    public DbSet<Document> Documents { get; set; }
    public DbSet<DocumentType> DocumentTypes { get; set; }
    public DbSet<Event> Events { get; set; }
    public DbSet<Meeting> Meetings { get; set; }
    public DbSet<MeetingRoom> MeetingRooms { get; set; }
    public DbSet<MeetingType> MeetingTypes { get; set; }
    public DbSet<Project> Projects { get; set; }
    public DbSet<ProjectStatus> ProjectStatuses { get; set; }
    public DbSet<RequestStatus> RequestStatuses { get; set; }
    public DbSet<ProgressStatus> ProgressStatuses { get; set; }
    public DbSet<ProjectType> ProjectTypes { get; set; }
    public DbSet<SecurityLevel> SecurityLevels { get; set; }
    public DbSet<Session> Sessions { get; set; }
    public DbSet<SessionType> SessionTypes { get; set; }
    public DbSet<Topic> Topics { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);

        #region ClassificationLevel
        modelBuilder.Entity<ClassificationLevel>()
            .Property(cl => cl.Name)
            .HasMaxLength(100);
        #endregion ClassificationLevel

        #region Document
        modelBuilder.Entity<Document>()
            .Property(d => d.DocumentUrl)
            .HasMaxLength(500);
        modelBuilder.Entity<Document>()
            .Property(d => d.Description)
            .HasMaxLength(500);
        #endregion Document
        
        #region DocumentType
        modelBuilder.Entity<DocumentType>()
            .Property(dt => dt.Name)
            .HasMaxLength(100);
        modelBuilder.Entity<DocumentType>()
            .Property(dt => dt.Description)
            .HasMaxLength(500);
        #endregion DocumentType
        
        #region Event
        modelBuilder.Entity<Event>()
            .Property(e => e.Name)
            .HasMaxLength(200);
        modelBuilder.Entity<Event>()
            .Property(e => e.Description)
            .HasMaxLength(1000);
        #endregion Event
        
        #region Meeting
        modelBuilder.Entity<Meeting>()
            .Property(m => m.ExtraRequirements)
            .HasMaxLength(2000);
        #endregion Meeting
        
        #region MeetingRoom
        modelBuilder.Entity<MeetingRoom>()
            .Property(mr => mr.Description)
            .HasMaxLength(200);
        #endregion MeetingRoom
        
        #region MeetingType
        modelBuilder.Entity<MeetingType>()
            .Property(mt => mt.Name)
            .HasMaxLength(100);
        modelBuilder.Entity<MeetingType>()
            .Property(mt => mt.Description)
            .HasMaxLength(500);
        #endregion MeetingType
        
        #region Project
        modelBuilder.Entity<Project>()
            .Property(p => p.Title)
            .HasMaxLength(200);
        modelBuilder.Entity<Project>()
            .Property(p => p.Description)
            .HasMaxLength(1000);
        modelBuilder.Entity<Project>()
            .Property(p => p.GeographicZone)
            .HasMaxLength(200);
        #endregion Project
        
        #region ProjectStatus
        modelBuilder.Entity<ProjectStatus>()
            .Property(ps => ps.Name)
            .HasMaxLength(100);
        modelBuilder.Entity<ProjectStatus>()
            .Property(ps => ps.Description)
            .HasMaxLength(500);
        #endregion ProjectStatus
        
        #region ProgressStatus
        modelBuilder.Entity<ProgressStatus>()
            .Property(ps => ps.Name)
            .HasMaxLength(100);
        modelBuilder.Entity<ProgressStatus>()
            .Property(ps => ps.Description)
            .HasMaxLength(500);
        #endregion ProgressStatus
        
        #region RequestStatus
        modelBuilder.Entity<RequestStatus>()
            .Property(ps => ps.Name)
            .HasMaxLength(100);
        modelBuilder.Entity<RequestStatus>()
            .Property(ps => ps.Description)
            .HasMaxLength(500);
        #endregion RequestStatus
        #region ProjectType
        modelBuilder.Entity<ProjectType>()
            .Property(pt => pt.Name)
            .HasMaxLength(100);
        #endregion ProjectType
        
        #region SecurityLevel
        modelBuilder.Entity<SecurityLevel>()
            .Property(sl => sl.Name)
            .HasMaxLength(100);
        modelBuilder.Entity<SecurityLevel>()
            .Property(sl => sl.Description)
            .HasMaxLength(500);
        #endregion SecurityLevel
        
        #region SessionType
        modelBuilder.Entity<SessionType>()
            .Property(st => st.Name)
            .HasMaxLength(100);
        modelBuilder.Entity<SessionType>()
            .Property(st => st.Description)
            .HasMaxLength(500);
        #endregion SessionType
        
        #region Topic
        modelBuilder.Entity<Topic>()
            .Property(t => t.Name)
            .HasMaxLength(200);
        #endregion Topic
        
        Seeder.Seed(modelBuilder);
        base.OnModelCreating(modelBuilder);
    }
}