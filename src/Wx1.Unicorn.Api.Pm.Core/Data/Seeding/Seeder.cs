using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Pm.Core.Entities;

namespace Wx1.Unicorn.Api.Pm.Core.Data.Seeding;

public static class Seeder
{
    private static readonly DateTime SeededAt = new(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc);

    public static void Seed(ModelBuilder modelBuilder)
    {
        #region Get data

        //Example of seeding, build seeding in separate method
        IEnumerable<ApplicationUser> users = GetUsers();
        IEnumerable<IdentityRole> roles = GetRoles();

        IEnumerable<ClassificationLevel> classificationLevels = GetClassificationLevels();
        IEnumerable<SecurityLevel> securityLevels = GetSecurityLevels();
        IEnumerable<RequestStatus> requestStatuses = GetRequestStatuses();
        IEnumerable<ProgressStatus> progressStatuses = GetProgressStatuses();

        IEnumerable<ProjectType> projectTypes = GetProjectTypes();

        IEnumerable<MeetingType> meetingTypes = GetMeetingTypes();
        IEnumerable<MeetingRoom> meetingRooms = GetMeetingRooms();
        IEnumerable<SessionType> sessionTypes = GetSessionTypes();
        IEnumerable<Topic> topics = GetTopics();

        IEnumerable<DocumentType> documentTypes = GetDocumentTypes();
        IEnumerable<Document> documents = GetDocuments();

        IEnumerable<Project> projects = GetProjects();
        IEnumerable<Event> events = GetEvents();
        IEnumerable<Meeting> meetings = GetMeetings();
        IEnumerable<Session> sessions = GetSessions();

        IEnumerable<object> projectTopics = GetProjectTopics();
        IEnumerable<object> meetingTopics = GetMeetingTopics();
        IEnumerable<object> projectDocuments = GetProjectDocuments();
        IEnumerable<object> meetingDocuments = GetMeetingDocuments();

        #endregion Get data

        #region hasData methods
        modelBuilder.Entity<ApplicationUser>().HasData(users);
        modelBuilder.Entity<IdentityRole>().HasData(roles);

        modelBuilder
            .Entity<IdentityUserRole<string>>()
            .HasData(
                new IdentityUserRole<string>
                {
                    RoleId = roles.First().Id,
                    UserId = users.First().Id,
                },
                new IdentityUserRole<string>
                {
                    RoleId = roles.Skip(1).First().Id,
                    UserId = users.Skip(1).First().Id,
                }
            );

        modelBuilder.Entity<ClassificationLevel>().HasData(classificationLevels);
        modelBuilder.Entity<SecurityLevel>().HasData(securityLevels);
        modelBuilder.Entity<RequestStatus>().HasData(requestStatuses);
        modelBuilder.Entity<ProgressStatus>().HasData(progressStatuses);

        modelBuilder.Entity<ProjectType>().HasData(projectTypes);

        modelBuilder.Entity<MeetingType>().HasData(meetingTypes);
        modelBuilder.Entity<MeetingRoom>().HasData(meetingRooms);
        modelBuilder.Entity<SessionType>().HasData(sessionTypes);
        modelBuilder.Entity<Topic>().HasData(topics);

        modelBuilder.Entity<DocumentType>().HasData(documentTypes);
        modelBuilder.Entity<Document>().HasData(documents);

        modelBuilder.Entity<Project>().HasData(projects);
        modelBuilder.Entity<Event>().HasData(events);
        modelBuilder.Entity<Meeting>().HasData(meetings);
        modelBuilder.Entity<Session>().HasData(sessions);

        modelBuilder.Entity(nameof(Project) + nameof(Topic)).HasData(projectTopics);
        modelBuilder.Entity(nameof(Meeting) + nameof(Topic)).HasData(meetingTopics);
        modelBuilder.Entity(nameof(Document) + nameof(Project)).HasData(projectDocuments);
        modelBuilder.Entity(nameof(Document) + nameof(Meeting)).HasData(meetingDocuments);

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
            new ApplicationUser
            {
                Id = "00000000-0000-0000-0000-000000000002",
                Email = "user@howest.be",
                UserName = "user",
                EmailConfirmed = true,
                SecurityStamp = "MQJ6FFIGKZG6HDXPLT2ZKZ7RY9AK1LMN",
                ConcurrencyStamp = "6c42ag5f-4df6-4e9e-afd5-98884a8b7c4d",
            },
        ];

        PasswordHasher<ApplicationUser> hasher = new PasswordHasher<ApplicationUser>();
        string hash1 = hasher.HashPassword(users[0], "Test123?");
        string hash2 = hasher.HashPassword(users[1], "Test123?");
        users[0].PasswordHash = hash1;
        users[1].PasswordHash = hash2;

        return users;
    }

    private static IEnumerable<IdentityRole> GetRoles()
    {
        IdentityRole[] roles =
        [
            new IdentityRole
            {
                Id = "00000000-0000-0000-0000-000000000001",
                Name = "Admin",
                NormalizedName = "ADMIN",
                ConcurrencyStamp = "eca4c473-c961-471a-a34f-ecc02657d888",
            },
            new IdentityRole
            {
                Id = "00000000-0000-0000-0000-000000000002",
                Name = "User",
                NormalizedName = "USER",
                ConcurrencyStamp = "d0ddbe4d-c7f3-4462-87cd-c08897991ebb",
            },
        ];

        return roles;
    }

    private static IEnumerable<ClassificationLevel> GetClassificationLevels()
    {
        return new[]
        {
            new ClassificationLevel
            {
                Id = Guid.Parse("11111111-aaaa-aaaa-aaaa-aaaaaaaaa001"),
                Name = "Publiek",
                Description = "Publiek toegankelijke informatie",
                CreatedAt = SeededAt,
            },
            new ClassificationLevel
            {
                Id = Guid.Parse("11111111-aaaa-aaaa-aaaa-aaaaaaaaa002"),
                Name = "Vertrouwelijk",
                Description = "Beperkte distributie binnen organisatie/partners",
                CreatedAt = SeededAt,
            },
            new ClassificationLevel
            {
                Id = Guid.Parse("11111111-aaaa-aaaa-aaaa-aaaaaaaaa003"),
                Name = "Geheim",
                Description = "Sterk beperkte distributie, streng gecontroleerd",
                CreatedAt = SeededAt,
            },
        };
    }

    private static IEnumerable<SecurityLevel> GetSecurityLevels()
    {
        return new[]
        {
            new SecurityLevel
            {
                Id = Guid.Parse("22222222-bbbb-bbbb-bbbb-bbbbbbbbb001"),
                Name = "Low",
                Description = "Standaard beveiliging",
                CreatedAt = SeededAt,
            },
            new SecurityLevel
            {
                Id = Guid.Parse("22222222-bbbb-bbbb-bbbb-bbbbbbbbb002"),
                Name = "High",
                Description = "Verhoogde beveiliging + checks",
                CreatedAt = SeededAt,
            },
        };
    }

    private static IEnumerable<RequestStatus> GetRequestStatuses()
    {
        return new[]
        {
            new RequestStatus
            {
                Id = Guid.Parse("33333333-cccc-cccc-cccc-ccccccccc001"),
                Name = "Requested",
                Description = "In aanvraag",
                CreatedAt = SeededAt,
            },
            new RequestStatus
            {
                Id = Guid.Parse("33333333-cccc-cccc-cccc-ccccccccc002"),
                Name = "Approved",
                Description = "Goedgekeurd",
                CreatedAt = SeededAt,
            },
            new RequestStatus
            {
                Id = Guid.Parse("33333333-cccc-cccc-cccc-ccccccccc003"),
                Name = "Denied",
                Description = "Afgewezen",
                CreatedAt = SeededAt,
            },
        };
    }

    private static IEnumerable<ProgressStatus> GetProgressStatuses()
    {
        return new[]
        {
            new ProgressStatus
            {
                Id = Guid.Parse("44444444-dddd-dddd-dddd-ddddddddd001"),
                Name = "ToPlan",
                Description = "Nog te plannen",
                CreatedAt = SeededAt,
            },
            new ProgressStatus
            {
                Id = Guid.Parse("44444444-dddd-dddd-dddd-ddddddddd002"),
                Name = "Planned",
                Description = "Gepland",
                CreatedAt = SeededAt,
            },
            new ProgressStatus
            {
                Id = Guid.Parse("44444444-dddd-dddd-dddd-ddddddddd003"),
                Name = "Ongoing",
                Description = "Bezig",
                CreatedAt = SeededAt,
            },
            new ProgressStatus
            {
                Id = Guid.Parse("44444444-dddd-dddd-dddd-ddddddddd004"),
                Name = "Done",
                Description = "Afgewerkt",
                CreatedAt = SeededAt,
            },
            new ProgressStatus
            {
                Id = Guid.Parse("44444444-dddd-dddd-dddd-ddddddddd005"),
                Name = "Cancelled",
                Description = "Geannuleerd",
                CreatedAt = SeededAt,
            },
        };
    }

    private static IEnumerable<ProjectType> GetProjectTypes()
    {
        return new[]
        {
            new ProjectType
            {
                Id = Guid.Parse("55555555-eeee-eeee-eeee-eeeeeeeee001"),
                Name = "Operatie",
                Description = "Operationele projecten met uitvoering in het veld",
                CreatedAt = SeededAt,
            },
            new ProjectType
            {
                Id = Guid.Parse("55555555-eeee-eeee-eeee-eeeeeeeee002"),
                Name = "Innovatie",
                Description = "Onderzoek/innovatieprojecten met partners",
                CreatedAt = SeededAt,
            },
        };
    }

    private static IEnumerable<MeetingType> GetMeetingTypes()
    {
        return new[]
        {
            new MeetingType
            {
                Id = Guid.Parse("77777777-1111-1111-1111-111111111001"),
                Name = "Kick-off",
                Description = "Startmeeting",
                CreatedAt = SeededAt,
            },
            new MeetingType
            {
                Id = Guid.Parse("77777777-1111-1111-1111-111111111002"),
                Name = "After Action Review",
                Description = "Evaluatie en lessons learned",
                CreatedAt = SeededAt,
            },
        };
    }

    private static IEnumerable<MeetingRoom> GetMeetingRooms()
    {
        return new[]
        {
            new MeetingRoom
            {
                Id = Guid.Parse("88888888-2222-2222-2222-222222222001"),
                Name = "HQ - Room A",
                Description = "HQ - Room A (Secure)",
                AmountOfSeats = 12,
                CreatedAt = SeededAt,
            },
            new MeetingRoom
            {
                Id = Guid.Parse("88888888-2222-2222-2222-222222222002"),
                Name = "HQ - Room B",
                Description = "HQ - Room B",
                AmountOfSeats = 8,
                CreatedAt = SeededAt,
            },
        };
    }

    private static IEnumerable<SessionType> GetSessionTypes()
    {
        return new[]
        {
            new SessionType
            {
                Id = Guid.Parse("99999999-3333-3333-3333-333333333001"),
                Name = "Briefing",
                Description = "Informatie/briefing sessie",
                CreatedAt = SeededAt,
            },
            new SessionType
            {
                Id = Guid.Parse("99999999-3333-3333-3333-333333333002"),
                Name = "Workshop",
                Description = "Interactieve werksessie",
                CreatedAt = SeededAt,
            },
        };
    }

    private static IEnumerable<Topic> GetTopics()
    {
        return new[]
        {
            new Topic
            {
                Id = Guid.Parse("aaaaaaaa-4444-4444-4444-444444444001"),
                Name = "Planning",
                Description = "Planning, timing en deliverables",
                CreatedAt = SeededAt,
            },
            new Topic
            {
                Id = Guid.Parse("aaaaaaaa-4444-4444-4444-444444444002"),
                Name = "Veiligheid",
                Description = "Security, policies en maatregelen",
                CreatedAt = SeededAt,
            },
            new Topic
            {
                Id = Guid.Parse("aaaaaaaa-4444-4444-4444-444444444003"),
                Name = "Operaties",
                Description = "Operationele context en uitvoering",
                CreatedAt = SeededAt,
            },
        };
    }

    private static IEnumerable<DocumentType> GetDocumentTypes()
    {
        return new[]
        {
            new DocumentType
            {
                Id = Guid.Parse("bbbbbbbb-5555-5555-5555-555555555001"),
                Name = "AAR – After Action Report",
                Description = "After Action Report",
                CreatedAt = SeededAt,
            },
            new DocumentType
            {
                Id = Guid.Parse("bbbbbbbb-5555-5555-5555-555555555002"),
                Name = "MOU – Memorandum of Understanding",
                Description = "Memorandum of Understanding",
                CreatedAt = SeededAt,
            },
        };
    }

    private static IEnumerable<Document> GetDocuments()
    {
        return new[]
        {
            new Document
            {
                Id = Guid.Parse("cccccccc-6666-6666-6666-666666666001"),
                Name = "AAR Template",
                DocumentUrl = "https://example.com/templates/aar.docx",
                ContentType =
                    "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                Description = "Template voor AAR",
                TypeId = Guid.Parse("bbbbbbbb-5555-5555-5555-555555555001"), // AAR – After Action Report
                CreatedAt = SeededAt,
            },
            new Document
            {
                Id = Guid.Parse("cccccccc-6666-6666-6666-666666666002"),
                Name = "MOU Draft",
                DocumentUrl = "https://example.com/docs/mou-draft.pdf",
                ContentType = "application/pdf",
                Description = "Voorbeeld MOU (draft)",
                TypeId = Guid.Parse("bbbbbbbb-5555-5555-5555-555555555002"), // MOU – Memorandum of Understanding
                CreatedAt = SeededAt,
            },
            new Document
            {
                Id = Guid.Parse("cccccccc-6666-6666-6666-666666666003"),
                Name = "Cyber defence roadmap",
                DocumentUrl = "https://example.com/docs/cyber-roadmap.pdf",
                ContentType = "application/pdf",
                Description = "Roadmap voor gezamenlijke cyberdefensie",
                TypeId = Guid.Parse("bbbbbbbb-5555-5555-5555-555555555002"), // MOU – Memorandum of Understanding
                CreatedAt = SeededAt,
            },
            new Document
            {
                Id = Guid.Parse("cccccccc-6666-6666-6666-666666666004"),
                Name = "Exercise scenario draft",
                DocumentUrl = "https://example.com/docs/exercise-scenario.docx",
                ContentType =
                    "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                Description = "Eerste draft van het oefenscenario",
                TypeId = Guid.Parse("bbbbbbbb-5555-5555-5555-555555555001"), // AAR – After Action Report
                CreatedAt = SeededAt,
            },
        };
    }

    private static IEnumerable<Project> GetProjects()
    {
        return new[]
        {
            new Project
            {
                Id = Guid.Parse("dddddddd-7777-7777-7777-777777777001"),
                Name = "Rode Zee - Maritieme bescherming",
                Description = "Coördinatie en voorbereiding rond bescherming van schepen",
                GeographicZone = "Rode Zee",
                ProjectTypeId = Guid.Parse("55555555-eeee-eeee-eeee-eeeeeeeee001"), // Operatie
                ClassificationLevelId = Guid.Parse("11111111-aaaa-aaaa-aaaa-aaaaaaaaa002"), // Vertrouwelijk
                RequestStatusId = Guid.Parse("33333333-cccc-cccc-cccc-ccccccccc002"), // Approved
                ProgressStatusId = Guid.Parse("44444444-dddd-dddd-dddd-ddddddddd003"), // Ongoing
                CreatedAt = SeededAt,
            },
            new Project
            {
                Id = Guid.Parse("dddddddd-7777-7777-7777-777777777002"),
                Name = "Cyber defence samenwerking EU",
                Description = "Samenwerking rond cyberdefensie en kennisdeling",
                GeographicZone = "Europa",
                ProjectTypeId = Guid.Parse("55555555-eeee-eeee-eeee-eeeeeeeee002"), // Innovatie
                ClassificationLevelId = Guid.Parse("11111111-aaaa-aaaa-aaaa-aaaaaaaaa001"), // Publiek
                RequestStatusId = Guid.Parse("33333333-cccc-cccc-cccc-ccccccccc002"), // Approved
                ProgressStatusId = Guid.Parse("44444444-dddd-dddd-dddd-ddddddddd002"), // Planned
                CreatedAt = SeededAt,
            },
            new Project
            {
                Id = Guid.Parse("dddddddd-7777-7777-7777-777777777003"),
                Name = "Joint intelligence exercise",
                Description = "Internationale oefening met partnerdiensten",
                GeographicZone = "Midden-Oosten",
                ProjectTypeId = Guid.Parse("55555555-eeee-eeee-eeee-eeeeeeeee001"), // Operatie
                ClassificationLevelId = Guid.Parse("11111111-aaaa-aaaa-aaaa-aaaaaaaaa003"), // Geheim
                RequestStatusId = Guid.Parse("33333333-cccc-cccc-cccc-ccccccccc001"), // Requested
                ProgressStatusId = Guid.Parse("44444444-dddd-dddd-dddd-ddddddddd001"), // ToPlan
                CreatedAt = SeededAt,
            },
        };
    }

    private static IEnumerable<Event> GetEvents()
    {
        return new[]
        {
            new Event
            {
                Id = Guid.Parse("eeeeeeee-8888-8888-8888-888888888001"),
                Name = "Partner meeting voorbereiden",
                Description = "Voorbereiding van bilateraal overleg + agenda",
                StartDate = new DateTime(2025, 03, 20, 0, 0, 0, DateTimeKind.Utc),
                EndDate = new DateTime(2025, 03, 27, 0, 0, 0, DateTimeKind.Utc),
                ProjectId = Guid.Parse("dddddddd-7777-7777-7777-777777777001"),
                CreatedAt = SeededAt,
            },
            new Event
            {
                Id = Guid.Parse("eeeeeeee-8888-8888-8888-888888888002"),
                Name = "Cyber workshop voorbereiding",
                Description = "Voorbereiding inhoud en sprekers",
                StartDate = new DateTime(2025, 04, 10, 0, 0, 0, DateTimeKind.Utc),
                EndDate = new DateTime(2025, 04, 20, 0, 0, 0, DateTimeKind.Utc),
                ProjectId = Guid.Parse("dddddddd-7777-7777-7777-777777777002"),
                CreatedAt = SeededAt,
            },
            new Event
            {
                Id = Guid.Parse("eeeeeeee-8888-8888-8888-888888888003"),
                Name = "Exercise planning",
                Description = "Planning en scopebepaling oefening",
                StartDate = new DateTime(2025, 05, 01, 0, 0, 0, DateTimeKind.Utc),
                EndDate = new DateTime(2025, 05, 15, 0, 0, 0, DateTimeKind.Utc),
                ProjectId = Guid.Parse("dddddddd-7777-7777-7777-777777777003"),
                CreatedAt = SeededAt,
            },
        };
    }

    private static IEnumerable<Meeting> GetMeetings()
    {
        return new[]
        {
            new Meeting
            {
                Id = Guid.Parse("ffffffff-9999-9999-9999-999999999001"),
                Name = "Kick-off partneroverleg",
                Description = "Kick-off meeting voor afstemming doelstellingen en planning",
                StartDate = new DateTime(2025, 03, 27, 9, 0, 0, DateTimeKind.Utc),
                EndDate = new DateTime(2025, 03, 27, 12, 0, 0, DateTimeKind.Utc),
                ExtraRequirements = "Geen smartphones in de zaal",

                MeetingTypeId = Guid.Parse("77777777-1111-1111-1111-111111111001"), // Kick-off
                EventId = Guid.Parse("eeeeeeee-8888-8888-8888-888888888001"),
                MeetingRoomId = Guid.Parse("88888888-2222-2222-2222-222222222001"),

                SecurityLevelId = Guid.Parse("22222222-bbbb-bbbb-bbbb-bbbbbbbbb002"), // High
                ClassificationLevelId = Guid.Parse("11111111-aaaa-aaaa-aaaa-aaaaaaaaa002"), // Vertrouwelijk

                RequestStatusId = Guid.Parse("33333333-cccc-cccc-cccc-ccccccccc002"), // Approved
                ProgressStatusId = Guid.Parse("44444444-dddd-dddd-dddd-ddddddddd002"), // Planned

                CreatedAt = SeededAt,
            },
            new Meeting
            {
                Id = Guid.Parse("ffffffff-9999-9999-9999-999999999002"),
                Name = "Virtueel overleg cyber partners",
                Description = "Online overleg zonder fysieke locatie",
                StartDate = new DateTime(2025, 04, 15, 13, 0, 0, DateTimeKind.Utc),
                EndDate = new DateTime(2025, 04, 15, 15, 0, 0, DateTimeKind.Utc),

                MeetingTypeId = Guid.Parse("77777777-1111-1111-1111-111111111002"), // After Action Review
                EventId = Guid.Parse("eeeeeeee-8888-8888-8888-888888888002"),
                MeetingRoomId = null, // Without room

                SecurityLevelId = Guid.Parse("22222222-bbbb-bbbb-bbbb-bbbbbbbbb001"), // Low
                ClassificationLevelId = Guid.Parse("11111111-aaaa-aaaa-aaaa-aaaaaaaaa001"), // Publiek
                RequestStatusId = Guid.Parse("33333333-cccc-cccc-cccc-ccccccccc002"), // Approved
                ProgressStatusId = Guid.Parse("44444444-dddd-dddd-dddd-ddddddddd002"), // Planned

                CreatedAt = SeededAt,
            },
            new Meeting
            {
                Id = Guid.Parse("ffffffff-9999-9999-9999-999999999003"),
                Name = "Classified planning session",
                Description = "Gesloten planning met beperkte toegang",
                StartDate = new DateTime(2025, 05, 05, 9, 0, 0, DateTimeKind.Utc),
                EndDate = new DateTime(2025, 05, 05, 11, 30, 0, DateTimeKind.Utc),

                MeetingTypeId = Guid.Parse("77777777-1111-1111-1111-111111111001"),
                EventId = Guid.Parse("eeeeeeee-8888-8888-8888-888888888003"),
                MeetingRoomId = Guid.Parse("88888888-2222-2222-2222-222222222001"),

                SecurityLevelId = Guid.Parse("22222222-bbbb-bbbb-bbbb-bbbbbbbbb002"), // High
                ClassificationLevelId = Guid.Parse("11111111-aaaa-aaaa-aaaa-aaaaaaaaa003"), // Geheim
                RequestStatusId = Guid.Parse("33333333-cccc-cccc-cccc-ccccccccc001"), // Requested
                ProgressStatusId = Guid.Parse("44444444-dddd-dddd-dddd-ddddddddd001"), // ToPlan
                CreatedAt = SeededAt,
            },
            new Meeting
            {
                Id = Guid.Parse("ffffffff-9999-9999-9999-999999999004"),
                Name = "Pre-brief: planning & rollen",
                Description =
                    "Afstemming rollen, planning en verantwoordelijkheden (interne voorbereiding)",
                StartDate = new DateTime(2026, 01, 17, 9, 0, 0, DateTimeKind.Utc),
                EndDate = new DateTime(2026, 01, 17, 10, 30, 0, DateTimeKind.Utc),
                ExtraRequirements = "Agenda vooraf doornemen",

                MeetingTypeId = Guid.Parse("77777777-1111-1111-1111-111111111001"), // Kick-off
                EventId = Guid.Parse("eeeeeeee-8888-8888-8888-888888888001"), // Partner meeting voorbereiden
                MeetingRoomId = Guid.Parse("88888888-2222-2222-2222-222222222002"), // HQ - Room B

                SecurityLevelId = Guid.Parse("22222222-bbbb-bbbb-bbbb-bbbbbbbbb001"), // Low
                ClassificationLevelId = Guid.Parse("11111111-aaaa-aaaa-aaaa-aaaaaaaaa001"), // Publiek

                RequestStatusId = Guid.Parse("33333333-cccc-cccc-cccc-ccccccccc002"), // Approved
                ProgressStatusId = Guid.Parse("44444444-dddd-dddd-dddd-ddddddddd002"), // Planned

                CreatedAt = SeededAt,
            },
            new Meeting
            {
                Id = Guid.Parse("ffffffff-9999-9999-9999-999999999005"),
                Name = "Kick-off: januari statusupdate",
                Description = "Januari statusupdate + open punten en next steps",
                StartDate = new DateTime(2026, 01, 23, 13, 0, 0, DateTimeKind.Utc),
                EndDate = new DateTime(2026, 01, 23, 14, 0, 0, DateTimeKind.Utc),

                MeetingTypeId = Guid.Parse("77777777-1111-1111-1111-111111111001"), // Kick-off
                EventId = Guid.Parse("eeeeeeee-8888-8888-8888-888888888002"), // Cyber workshop voorbereiding
                MeetingRoomId = Guid.Parse("88888888-2222-2222-2222-222222222002"), // HQ - Room B

                SecurityLevelId = Guid.Parse("22222222-bbbb-bbbb-bbbb-bbbbbbbbb001"), // Low
                ClassificationLevelId = Guid.Parse("11111111-aaaa-aaaa-aaaa-aaaaaaaaa001"), // Publiek

                RequestStatusId = Guid.Parse("33333333-cccc-cccc-cccc-ccccccccc002"), // Approved
                ProgressStatusId = Guid.Parse("44444444-dddd-dddd-dddd-ddddddddd002"), // Planned

                CreatedAt = SeededAt,
            },
            new Meeting
            {
                Id = Guid.Parse("ffffffff-9999-9999-9999-999999999006"),
                Name = "Afstemming partners: agenda & deliverables",
                Description = "Agenda finaliseren + deliverables afstemmen met partners",
                StartDate = new DateTime(2026, 01, 28, 10, 0, 0, DateTimeKind.Utc),
                EndDate = new DateTime(2026, 01, 28, 11, 30, 0, DateTimeKind.Utc),
                ExtraRequirements = "Geen smartphones in de zaal",

                MeetingTypeId = Guid.Parse("77777777-1111-1111-1111-111111111002"), // After Action Review
                EventId = Guid.Parse("eeeeeeee-8888-8888-8888-888888888001"), // Partner meeting voorbereiden
                MeetingRoomId = Guid.Parse("88888888-2222-2222-2222-222222222001"), // HQ - Room A

                SecurityLevelId = Guid.Parse("22222222-bbbb-bbbb-bbbb-bbbbbbbbb002"), // High
                ClassificationLevelId = Guid.Parse("11111111-aaaa-aaaa-aaaa-aaaaaaaaa002"), // Vertrouwelijk

                RequestStatusId = Guid.Parse("33333333-cccc-cccc-cccc-ccccccccc002"), // Approved
                ProgressStatusId = Guid.Parse("44444444-dddd-dddd-dddd-ddddddddd002"), // Planned

                CreatedAt = SeededAt,
            },
            new Meeting
            {
                Id = Guid.Parse("ffffffff-9999-9999-9999-999999999007"),
                Name = "Februari check-in: cyber workshop planning",
                Description = "Check-in over sprekers, topics, timing en risico’s",
                StartDate = new DateTime(2026, 02, 06, 14, 0, 0, DateTimeKind.Utc),
                EndDate = new DateTime(2026, 02, 06, 15, 0, 0, DateTimeKind.Utc),

                MeetingTypeId = Guid.Parse("77777777-1111-1111-1111-111111111001"), // Kick-off
                EventId = Guid.Parse("eeeeeeee-8888-8888-8888-888888888002"), // Cyber workshop voorbereiding
                MeetingRoomId = null, // Online / no room

                SecurityLevelId = Guid.Parse("22222222-bbbb-bbbb-bbbb-bbbbbbbbb001"), // Low
                ClassificationLevelId = Guid.Parse("11111111-aaaa-aaaa-aaaa-aaaaaaaaa001"), // Publiek

                RequestStatusId = Guid.Parse("33333333-cccc-cccc-cccc-ccccccccc002"), // Approved
                ProgressStatusId = Guid.Parse("44444444-dddd-dddd-dddd-ddddddddd002"), // Planned

                CreatedAt = SeededAt,
            },
            new Meeting
            {
                Id = Guid.Parse("ffffffff-9999-9999-9999-999999999008"),
                Name = "Scope review: exercise planning",
                Description = "Scope review + milestones voor de oefening vastleggen",
                StartDate = new DateTime(2026, 02, 18, 9, 30, 0, DateTimeKind.Utc),
                EndDate = new DateTime(2026, 02, 18, 11, 0, 0, DateTimeKind.Utc),

                MeetingTypeId = Guid.Parse("77777777-1111-1111-1111-111111111002"), // After Action Review
                EventId = Guid.Parse("eeeeeeee-8888-8888-8888-888888888003"), // Exercise planning
                MeetingRoomId = Guid.Parse("88888888-2222-2222-2222-222222222001"), // HQ - Room A

                SecurityLevelId = Guid.Parse("22222222-bbbb-bbbb-bbbb-bbbbbbbbb002"), // High
                ClassificationLevelId = Guid.Parse("11111111-aaaa-aaaa-aaaa-aaaaaaaaa003"), // Geheim

                RequestStatusId = Guid.Parse("33333333-cccc-cccc-cccc-ccccccccc001"), // Requested
                ProgressStatusId = Guid.Parse("44444444-dddd-dddd-dddd-ddddddddd001"), // ToPlan

                CreatedAt = SeededAt,
            },
        };
    }

    private static IEnumerable<Session> GetSessions()
    {
        return new[]
        {
            new Session
            {
                Id = Guid.Parse("12121212-aaaa-bbbb-cccc-000000000001"),
                Name = "Operational briefing",
                Description = "Briefing over de operationele context en risico’s",
                StartDateTime = new DateTime(2025, 03, 27, 9, 0, 0, DateTimeKind.Utc),
                EndDateTime = new DateTime(2025, 03, 27, 10, 0, 0, DateTimeKind.Utc),

                SessionTypeId = Guid.Parse("99999999-3333-3333-3333-333333333001"), // Briefing
                MeetingId = Guid.Parse("ffffffff-9999-9999-9999-999999999001"),
                TopicId = Guid.Parse("aaaaaaaa-4444-4444-4444-444444444003"),

                RequestStatusId = Guid.Parse("33333333-cccc-cccc-cccc-ccccccccc002"), // Approved
                ProgressStatusId = Guid.Parse("44444444-dddd-dddd-dddd-ddddddddd002"), // Planned

                CreatedAt = SeededAt,
            },
            new Session
            {
                Id = Guid.Parse("12121212-aaaa-bbbb-cccc-000000000002"),
                Name = "Planning workshop",
                Description = "Workshop om planning en acties vast te leggen",
                StartDateTime = new DateTime(2025, 03, 27, 10, 15, 0, DateTimeKind.Utc),
                EndDateTime = new DateTime(2025, 03, 27, 11, 30, 0, DateTimeKind.Utc),

                SessionTypeId = Guid.Parse("99999999-3333-3333-3333-333333333002"), // Workshop
                MeetingId = Guid.Parse("ffffffff-9999-9999-9999-999999999001"),
                TopicId = Guid.Parse("aaaaaaaa-4444-4444-4444-444444444001"),

                RequestStatusId = Guid.Parse("33333333-cccc-cccc-cccc-ccccccccc002"), // Approved
                ProgressStatusId = Guid.Parse("44444444-dddd-dddd-dddd-ddddddddd002"), // Planned

                CreatedAt = SeededAt,
            },
            new Session
            {
                Id = Guid.Parse("12121212-aaaa-bbbb-cccc-000000000003"),
                Name = "Cyber threat overview",
                Description = "Overzicht actuele cyberdreigingen",
                StartDateTime = new DateTime(2025, 04, 15, 13, 0, 0, DateTimeKind.Utc),
                EndDateTime = new DateTime(2025, 04, 15, 14, 0, 0, DateTimeKind.Utc),

                SessionTypeId = Guid.Parse("99999999-3333-3333-3333-333333333001"), // Briefing
                MeetingId = Guid.Parse("ffffffff-9999-9999-9999-999999999002"),
                TopicId = Guid.Parse("aaaaaaaa-4444-4444-4444-444444444002"),

                RequestStatusId = Guid.Parse("33333333-cccc-cccc-cccc-ccccccccc002"), // Approved
                ProgressStatusId = Guid.Parse("44444444-dddd-dddd-dddd-ddddddddd002"), // Planned

                CreatedAt = SeededAt,
            },
            new Session
            {
                Id = Guid.Parse("12121212-aaaa-bbbb-cccc-000000000004"),
                Name = "Scenario building",
                Description = "Uitwerken van oefenscenario’s",
                StartDateTime = new DateTime(2025, 05, 05, 9, 0, 0, DateTimeKind.Utc),
                EndDateTime = new DateTime(2025, 05, 05, 10, 15, 0, DateTimeKind.Utc),

                SessionTypeId = Guid.Parse("99999999-3333-3333-3333-333333333002"), // Workshop
                MeetingId = Guid.Parse("ffffffff-9999-9999-9999-999999999003"),
                TopicId = Guid.Parse("aaaaaaaa-4444-4444-4444-444444444003"),

                RequestStatusId = Guid.Parse("33333333-cccc-cccc-cccc-ccccccccc001"), // Requested
                ProgressStatusId = Guid.Parse("44444444-dddd-dddd-dddd-ddddddddd001"), // ToPlan

                CreatedAt = SeededAt,
            },
            new Session
            {
                Id = Guid.Parse("12121212-aaaa-bbbb-cccc-000000000005"),
                Name = "Wrap-up & decisions",
                Description = "Samenvatting en beslissingen",
                StartDateTime = new DateTime(2025, 05, 05, 10, 30, 0, DateTimeKind.Utc),
                EndDateTime = new DateTime(2025, 05, 05, 11, 30, 0, DateTimeKind.Utc),

                SessionTypeId = Guid.Parse("99999999-3333-3333-3333-333333333001"), // Briefing
                MeetingId = Guid.Parse("ffffffff-9999-9999-9999-999999999003"),
                TopicId = Guid.Parse("aaaaaaaa-4444-4444-4444-444444444001"),

                RequestStatusId = Guid.Parse("33333333-cccc-cccc-cccc-ccccccccc001"), // Requested
                ProgressStatusId = Guid.Parse("44444444-dddd-dddd-dddd-ddddddddd001"), // ToPlan

                CreatedAt = SeededAt,
            },
        };
    }

    private static IEnumerable<object> GetProjectTopics()
    {
        return new[]
        {
            new
            {
                ProjectsId = new Guid("dddddddd-7777-7777-7777-777777777001"),
                TopicsId = new Guid("aaaaaaaa-4444-4444-4444-444444444001"),
            },
            new
            {
                ProjectsId = new Guid("dddddddd-7777-7777-7777-777777777001"),
                TopicsId = new Guid("aaaaaaaa-4444-4444-4444-444444444002"),
            },
        };
    }

    private static IEnumerable<object> GetMeetingTopics()
    {
        return new[]
        {
            new
            {
                MeetingsId = new Guid("ffffffff-9999-9999-9999-999999999001"),
                TopicsId = new Guid("aaaaaaaa-4444-4444-4444-444444444001"),
            },
            new
            {
                MeetingsId = new Guid("ffffffff-9999-9999-9999-999999999001"),
                TopicsId = new Guid("aaaaaaaa-4444-4444-4444-444444444003"),
            },
        };
    }

    private static IEnumerable<object> GetProjectDocuments()
    {
        return new[]
        {
            new
            {
                ProjectsId = new Guid("dddddddd-7777-7777-7777-777777777001"),
                DocumentsId = new Guid("cccccccc-6666-6666-6666-666666666001"),
            },
            new
            {
                ProjectsId = new Guid("dddddddd-7777-7777-7777-777777777002"),
                DocumentsId = new Guid("cccccccc-6666-6666-6666-666666666003"),
            },
            new
            {
                ProjectsId = new Guid("dddddddd-7777-7777-7777-777777777003"),
                DocumentsId = new Guid("cccccccc-6666-6666-6666-666666666004"),
            },
        };
    }

    private static IEnumerable<object> GetMeetingDocuments()
    {
        return new[]
        {
            new
            {
                MeetingsId = new Guid("ffffffff-9999-9999-9999-999999999001"),
                DocumentsId = new Guid("cccccccc-6666-6666-6666-666666666002"),
            },
        };
    }
}
