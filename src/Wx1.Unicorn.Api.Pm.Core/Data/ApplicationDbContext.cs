using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Pm.Core.Data.Seeding;
using Wx1.Unicorn.Api.Pm.Core.Entities;

namespace Wx1.Unicorn.Api.Pm.Core.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    private const string Schema = "Pm";

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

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

        #region ApplicationUser
        modelBuilder
            .Entity<ApplicationUser>()
            .Property(g => g.Email)
            .HasMaxLength(200)
            .IsRequired();
        modelBuilder.Entity<ApplicationUser>().Property(g => g.UserName).IsRequired();
        #endregion ApplicationUser

        #region ClassificationLevel
        modelBuilder
            .Entity<ClassificationLevel>()
            .Property(cl => cl.Name)
            .HasMaxLength(100)
            .IsRequired();
        modelBuilder.Entity<ClassificationLevel>().Property(cl => cl.Description).HasMaxLength(500);

        // Relationships
        modelBuilder
            .Entity<ClassificationLevel>()
            .HasMany(cl => cl.Projects)
            .WithOne(p => p.ClassificationLevel)
            .HasForeignKey(p => p.ClassificationLevelId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder
            .Entity<ClassificationLevel>()
            .HasMany(cl => cl.Meetings)
            .WithOne(m => m.ClassificationLevel)
            .HasForeignKey(m => m.ClassificationLevelId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion ClassificationLevel

        #region Document
        modelBuilder.Entity<Document>().Property(d => d.DocumentUrl).HasMaxLength(500).IsRequired();
        modelBuilder.Entity<Document>().Property(d => d.Description).HasMaxLength(500);
        modelBuilder.Entity<Document>().Property(d => d.Name).HasMaxLength(100);
        modelBuilder.Entity<Document>().Property(d => d.ContentType).HasMaxLength(100);

        // Relationships
        modelBuilder
            .Entity<Document>()
            .HasOne(d => d.Type)
            .WithMany(t => t.Documents)
            .HasForeignKey(d => d.TypeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Document>().HasMany(d => d.Projects).WithMany(p => p.Documents);

        modelBuilder.Entity<Document>().HasMany(d => d.Meetings).WithMany(m => m.Documents);
        #endregion Document

        #region DocumentType
        modelBuilder.Entity<DocumentType>().Property(dt => dt.Name).HasMaxLength(100).IsRequired();
        modelBuilder.Entity<DocumentType>().Property(dt => dt.Description).HasMaxLength(500);

        // Relationships
        modelBuilder
            .Entity<DocumentType>()
            .HasMany(dt => dt.Documents)
            .WithOne(d => d.Type)
            .HasForeignKey(d => d.TypeId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion DocumentType

        #region Event
        modelBuilder.Entity<Event>().Property(e => e.Name).HasMaxLength(200).IsRequired();
        modelBuilder.Entity<Event>().Property(e => e.Description).HasMaxLength(1000);

        // Relationships
        modelBuilder
            .Entity<Event>()
            .HasOne(e => e.Project)
            .WithMany(p => p.Events)
            .HasForeignKey(e => e.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder
            .Entity<Event>()
            .HasMany(e => e.Meetings)
            .WithOne(m => m.Event)
            .HasForeignKey(m => m.EventId)
            .OnDelete(DeleteBehavior.Cascade);
        #endregion Event

        #region Meeting
        modelBuilder.Entity<Meeting>().Property(m => m.Name).HasMaxLength(200).IsRequired();
        modelBuilder.Entity<Meeting>().Property(m => m.Description).HasMaxLength(500);
        modelBuilder.Entity<Meeting>().Property(m => m.ExtraRequirements).HasMaxLength(2000);

        // Relationships
        modelBuilder
            .Entity<Meeting>()
            .HasOne(m => m.MeetingType)
            .WithMany(t => t.Meetings)
            .HasForeignKey(m => m.MeetingTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder
            .Entity<Meeting>()
            .HasOne(m => m.MeetingRoom)
            .WithMany(mr => mr.Meetings)
            .HasForeignKey(m => m.RoomId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder
            .Entity<Meeting>()
            .HasOne(m => m.SecurityLevel)
            .WithMany(sl => sl.Meetings)
            .HasForeignKey(m => m.SecurityLevelId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder
            .Entity<Meeting>()
            .HasMany(m => m.Sessions)
            .WithOne(s => s.Meeting)
            .HasForeignKey(s => s.MeetingId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder
            .Entity<Meeting>()
            .HasOne(m => m.ProgressStatus)
            .WithMany(m => m.Meetings)
            .HasForeignKey(m => m.ProgressStatusId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Meeting>().HasMany(m => m.Topics).WithMany(t => t.Meetings);

        modelBuilder
            .Entity<Meeting>()
            .HasMany(m => m.Documents)
            .WithMany(d => d.Meetings)
            .UsingEntity<Dictionary<string, object>>(
                "MeetingDocument",
                j =>
                    j.HasOne<Document>()
                        .WithMany()
                        .HasForeignKey("DocumentsId")
                        .OnDelete(DeleteBehavior.Cascade),
                j =>
                    j.HasOne<Meeting>()
                        .WithMany()
                        .HasForeignKey("MeetingsId")
                        .OnDelete(DeleteBehavior.Cascade),
                j =>
                {
                    j.HasKey("MeetingsId", "DocumentsId");
                    j.ToTable("MeetingDocument", Schema);
                }
            );
        ;
        #endregion Meeting

        #region MeetingRoom
        modelBuilder.Entity<MeetingRoom>().Property(mr => mr.Name).HasMaxLength(100).IsRequired();
        modelBuilder.Entity<MeetingRoom>().Property(mr => mr.Description).HasMaxLength(500);
        #endregion MeetingRoom

        #region MeetingType
        modelBuilder.Entity<MeetingType>().Property(mt => mt.Name).HasMaxLength(100).IsRequired();
        modelBuilder.Entity<MeetingType>().Property(mt => mt.Description).HasMaxLength(500);
        #endregion MeetingType

        #region Project
        modelBuilder.Entity<Project>().Property(p => p.Name).HasMaxLength(200).IsRequired();
        modelBuilder.Entity<Project>().Property(p => p.Description).HasMaxLength(1000);
        modelBuilder.Entity<Project>().Property(p => p.GeographicZone).HasMaxLength(200);

        // Relationships
        modelBuilder
            .Entity<Project>()
            .HasOne(p => p.ProjectType)
            .WithMany(t => t.Projects)
            .HasForeignKey(p => p.ProjectTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder
            .Entity<Project>()
            .HasOne(p => p.ProjectStatus)
            .WithMany(s => s.Projects)
            .HasForeignKey(p => p.ProjectStatusId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder
            .Entity<Project>()
            .HasOne(p => p.RequestStatus)
            .WithMany(s => s.Projects)
            .HasForeignKey(p => p.RequestStatusId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder
            .Entity<Project>()
            .HasOne(p => p.ProgressStatus)
            .WithMany(s => s.Projects)
            .HasForeignKey(p => p.ProgressStatusId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder
            .Entity<Project>()
            .HasMany(p => p.Events)
            .WithOne(e => e.Project)
            .HasForeignKey(e => e.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Project>().HasMany(p => p.Topics).WithMany(t => t.Projects);

        modelBuilder
            .Entity<Project>()
            .HasMany(p => p.Documents)
            .WithMany(d => d.Projects)
            .UsingEntity<Dictionary<string, object>>(
                "ProjectDocument",
                j =>
                    j.HasOne<Document>()
                        .WithMany()
                        .HasForeignKey("DocumentsId")
                        .OnDelete(DeleteBehavior.Cascade),
                j =>
                    j.HasOne<Project>()
                        .WithMany()
                        .HasForeignKey("ProjectsId")
                        .OnDelete(DeleteBehavior.Cascade),
                j =>
                {
                    j.HasKey("ProjectsId", "DocumentsId");
                    j.ToTable("ProjectDocument", Schema);
                }
            );
        ;
        #endregion Project

        #region ProjectStatus
        modelBuilder.Entity<ProjectStatus>().Property(ps => ps.Name).HasMaxLength(100).IsRequired();
        modelBuilder.Entity<ProjectStatus>().Property(ps => ps.Description).HasMaxLength(500);
        #endregion ProjectStatus

        #region ProgressStatus
        modelBuilder
            .Entity<ProgressStatus>()
            .Property(ps => ps.Name)
            .HasMaxLength(100)
            .IsRequired();
        modelBuilder.Entity<ProgressStatus>().Property(ps => ps.Description).HasMaxLength(500);

        // Relationships
        modelBuilder
            .Entity<ProgressStatus>()
            .HasMany(ps => ps.Projects)
            .WithOne(p => p.ProgressStatus)
            .HasForeignKey(p => p.ProgressStatusId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder
            .Entity<ProgressStatus>()
            .HasMany(ps => ps.Meetings)
            .WithOne(m => m.ProgressStatus)
            .HasForeignKey(m => m.ProgressStatusId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder
            .Entity<ProgressStatus>()
            .HasMany(ps => ps.Sessions)
            .WithOne(s => s.ProgressStatus)
            .HasForeignKey(s => s.ProgressStatusId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion ProgressStatus

        #region RequestStatus
        modelBuilder.Entity<RequestStatus>().Property(rs => rs.Name).HasMaxLength(100).IsRequired();
        modelBuilder.Entity<RequestStatus>().Property(rs => rs.Description).HasMaxLength(500);

        // Relationships
        modelBuilder
            .Entity<RequestStatus>()
            .HasMany(rs => rs.Projects)
            .WithOne(p => p.RequestStatus)
            .HasForeignKey(p => p.RequestStatusId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder
            .Entity<RequestStatus>()
            .HasMany(rs => rs.Meetings)
            .WithOne(m => m.RequestStatus)
            .HasForeignKey(m => m.RequestStatusId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder
            .Entity<RequestStatus>()
            .HasMany(rs => rs.Sessions)
            .WithOne(s => s.RequestStatus)
            .HasForeignKey(s => s.RequestStatusId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion RequestStatus

        #region ProjectType
        modelBuilder.Entity<ProjectType>().Property(pt => pt.Name).HasMaxLength(100).IsRequired();
        modelBuilder.Entity<ProjectType>().Property(pt => pt.Description).HasMaxLength(500);
        #endregion ProjectType

        #region SecurityLevel
        modelBuilder.Entity<SecurityLevel>().Property(sl => sl.Name).HasMaxLength(100).IsRequired();
        modelBuilder.Entity<SecurityLevel>().Property(sl => sl.Description).HasMaxLength(500);
        #endregion SecurityLevel

        #region Session
        modelBuilder.Entity<Session>().Property(s => s.Name).HasMaxLength(200).IsRequired();
        modelBuilder.Entity<Session>().Property(s => s.Description).HasMaxLength(500);

        // Relationships
        modelBuilder
            .Entity<Session>()
            .HasOne(s => s.SessionType)
            .WithMany(t => t.Sessions)
            .HasForeignKey(s => s.SessionTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder
            .Entity<Session>()
            .HasOne(s => s.Topic)
            .WithMany(t => t.Sessions)
            .HasForeignKey(s => s.TopicId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder
            .Entity<Session>()
            .HasOne(s => s.RequestStatus)
            .WithMany(s => s.Sessions)
            .HasForeignKey(s => s.RequestStatusId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder
            .Entity<Session>()
            .HasOne(s => s.ProgressStatus)
            .WithMany(s => s.Sessions)
            .HasForeignKey(s => s.ProgressStatusId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion Session

        #region SessionType
        modelBuilder.Entity<SessionType>().Property(st => st.Name).HasMaxLength(100).IsRequired();
        modelBuilder.Entity<SessionType>().Property(st => st.Description).HasMaxLength(500);
        #endregion SessionType

        #region Topic
        modelBuilder.Entity<Topic>().Property(t => t.Name).HasMaxLength(200).IsRequired();
        modelBuilder.Entity<Topic>().Property(t => t.Description).HasMaxLength(500);

        // Relationships
        modelBuilder.Entity<Topic>().HasMany(t => t.Projects).WithMany(p => p.Topics);

        modelBuilder.Entity<Topic>().HasMany(t => t.Meetings).WithMany(m => m.Topics);

        modelBuilder
            .Entity<Topic>()
            .HasMany(t => t.Sessions)
            .WithOne(s => s.Topic)
            .HasForeignKey(s => s.TopicId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion Topic

        Seeder.Seed(modelBuilder);
        base.OnModelCreating(modelBuilder);
    }
}
