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
        IEnumerable<ProjectStatus> projectStatuses = GetProjectStatuses();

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
                CreatedAt = SeededAt
            },
            new ClassificationLevel
            {
                Id = Guid.Parse("11111111-aaaa-aaaa-aaaa-aaaaaaaaa002"),
                Name = "Vertrouwelijk",
                CreatedAt = SeededAt
            },
            new ClassificationLevel
            {
                Id = Guid.Parse("11111111-aaaa-aaaa-aaaa-aaaaaaaaa003"),
                Name = "Geheim",
                CreatedAt = SeededAt
            }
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
                CreatedAt = SeededAt
            },
            new SecurityLevel
            {
                Id = Guid.Parse("22222222-bbbb-bbbb-bbbb-bbbbbbbbb002"),
                Name = "High",
                Description = "Verhoogde beveiliging + checks",
                CreatedAt = SeededAt
            }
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
                CreatedAt = SeededAt
            },
            new RequestStatus
            {
                Id = Guid.Parse("33333333-cccc-cccc-cccc-ccccccccc002"),
                Name = "Approved",
                Description = "Goedgekeurd",
                CreatedAt = SeededAt
            },
            new RequestStatus
            {
                Id = Guid.Parse("33333333-cccc-cccc-cccc-ccccccccc003"),
                Name = "Denied",
                Description = "Afgewezen",
                CreatedAt = SeededAt
            }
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
                CreatedAt = SeededAt
            },
            new ProgressStatus
            {
                Id = Guid.Parse("44444444-dddd-dddd-dddd-ddddddddd002"),
                Name = "Planned",
                Description = "Gepland",
                CreatedAt = SeededAt
            },
            new ProgressStatus
            {
                Id = Guid.Parse("44444444-dddd-dddd-dddd-ddddddddd003"),
                Name = "Ongoing",
                Description = "Bezig",
                CreatedAt = SeededAt
            },
            new ProgressStatus
            {
                Id = Guid.Parse("44444444-dddd-dddd-dddd-ddddddddd004"),
                Name = "Done",
                Description = "Afgewerkt",
                CreatedAt = SeededAt
            },
            new ProgressStatus
            {
                Id = Guid.Parse("44444444-dddd-dddd-dddd-ddddddddd005"),
                Name = "Cancelled",
                Description = "Geannuleerd",
                CreatedAt = SeededAt
            }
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
                CreatedAt = SeededAt
            },
            new ProjectType
            {
                Id = Guid.Parse("55555555-eeee-eeee-eeee-eeeeeeeee002"),
                Name = "Innovatie",
                CreatedAt = SeededAt
            }
        };
    }

    private static IEnumerable<ProjectStatus> GetProjectStatuses()
    {
        return new[]
        {
            new ProjectStatus
            {
                Id = Guid.Parse("66666666-ffff-ffff-ffff-fffffffff001"),
                Name = "Voorstel",
                Description = "Voorstel voor project",
                CreatedAt = SeededAt
            },
            new ProjectStatus
            {
                Id = Guid.Parse("66666666-ffff-ffff-ffff-fffffffff002"),
                Name = "Gepland",
                Description = "Project is ingepland",
                CreatedAt = SeededAt
            },
            new ProjectStatus
            {
                Id = Guid.Parse("66666666-ffff-ffff-ffff-fffffffff003"),
                Name = "Aan de gang",
                Description = "Project loopt",
                CreatedAt = SeededAt
            },
            new ProjectStatus
            {
                Id = Guid.Parse("66666666-ffff-ffff-ffff-fffffffff004"),
                Name = "Afgehandeld",
                Description = "Project afgerond",
                CreatedAt = SeededAt
            }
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
                CreatedAt = SeededAt
            },
            new MeetingType
            {
                Id = Guid.Parse("77777777-1111-1111-1111-111111111002"),
                Name = "After Action Review",
                Description = "Evaluatie en lessons learned",
                CreatedAt = SeededAt
            }
        };
    }

    private static IEnumerable<MeetingRoom> GetMeetingRooms()
    {
        return new[]
        {
            new MeetingRoom
            {
                Id = Guid.Parse("88888888-2222-2222-2222-222222222001"),
                Description = "HQ - Room A (Secure)",
                AmountOfSeats = 12,
                CreatedAt = SeededAt
            },
            new MeetingRoom
            {
                Id = Guid.Parse("88888888-2222-2222-2222-222222222002"),
                Description = "HQ - Room B",
                AmountOfSeats = 8,
                CreatedAt = SeededAt
            }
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
                CreatedAt = SeededAt
            },
            new SessionType
            {
                Id = Guid.Parse("99999999-3333-3333-3333-333333333002"),
                Name = "Workshop",
                Description = "Interactieve werksessie",
                CreatedAt = SeededAt
            }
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
                CreatedAt = SeededAt
            },
            new Topic
            {
                Id = Guid.Parse("aaaaaaaa-4444-4444-4444-444444444002"),
                Name = "Veiligheid",
                CreatedAt = SeededAt
            },
            new Topic
            {
                Id = Guid.Parse("aaaaaaaa-4444-4444-4444-444444444003"),
                Name = "Operaties",
                CreatedAt = SeededAt
            }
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
                CreatedAt = SeededAt
            },
            new DocumentType
            {
                Id = Guid.Parse("bbbbbbbb-5555-5555-5555-555555555002"),
                Name = "MOU – Memorandum of Understanding",
                Description = "Memorandum of Understanding",
                CreatedAt = SeededAt
            }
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
                ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                Description = "Template voor AAR",
                TypeId = Guid.Parse("bbbbbbbb-5555-5555-5555-555555555001"),
                CreatedAt = SeededAt
            },
            new Document
            {
                Id = Guid.Parse("cccccccc-6666-6666-6666-666666666002"),
                Name = "MOU Draft",
                DocumentUrl = "https://example.com/docs/mou-draft.pdf",
                ContentType = "application/pdf",
                Description = "Voorbeeld MOU (draft)",
                TypeId = Guid.Parse("bbbbbbbb-5555-5555-5555-555555555002"),
                CreatedAt = SeededAt
            }
        };
    }

    private static IEnumerable<Project> GetProjects()
    {
        return new[]
        {
            new Project
            {
                Id = Guid.Parse("dddddddd-7777-7777-7777-777777777001"),
                Title = "Rode Zee - Maritieme bescherming",
                Description = "Coördinatie en voorbereiding rond bescherming van schepen",
                GeographicZone = "Rode Zee",
                ProjectTypeId = Guid.Parse("55555555-eeee-eeee-eeee-eeeeeeeee001"),
                ProjectStatusId = Guid.Parse("66666666-ffff-ffff-ffff-fffffffff003"),
                ClassificationLevelId = Guid.Parse("11111111-aaaa-aaaa-aaaa-aaaaaaaaa002"),
                RequestStatusId = Guid.Parse("33333333-cccc-cccc-cccc-ccccccccc002"),
                ProgressStatusId = Guid.Parse("44444444-dddd-dddd-dddd-ddddddddd003"),
                CreatedAt = SeededAt
            }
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
                ProjectId = Guid.Parse("dddddddd-7777-7777-7777-777777777001"),
                CreatedAt = SeededAt
            }
        };
    }

    private static IEnumerable<Meeting> GetMeetings()
    {
        return new[]
        {
            new Meeting
            {
                Id = Guid.Parse("ffffffff-9999-9999-9999-999999999001"),
                StartDate = new DateTime(2025, 03, 27, 9, 0, 0, DateTimeKind.Utc),
                EndDate = new DateTime(2025, 03, 27, 12, 0, 0, DateTimeKind.Utc),
                ExtraRequirements = "Geen smartphones in de zaal",

                MeetingTypeId = Guid.Parse("77777777-1111-1111-1111-111111111001"),
                EventId = Guid.Parse("eeeeeeee-8888-8888-8888-888888888001"),
                RoomId = Guid.Parse("88888888-2222-2222-2222-222222222001"),

                SecurityLevelId = Guid.Parse("22222222-bbbb-bbbb-bbbb-bbbbbbbbb002"),
                ClassificationLevelId = Guid.Parse("11111111-aaaa-aaaa-aaaa-aaaaaaaaa002"),

                RequestStatusId = Guid.Parse("33333333-cccc-cccc-cccc-ccccccccc002"),
                ProgressStatusId = Guid.Parse("44444444-dddd-dddd-dddd-ddddddddd002"),

                // HostId: in jouw entity is dit Guid (geen FK naar IdentityUser),
                // dus seed gewoon een vaste GUID.
                HostId = Guid.Parse("aaaaaaaa-0000-0000-0000-000000000005"),

                CreatedAt = SeededAt
            }
        };
    }

    private static IEnumerable<Session> GetSessions()
    {
        return new[]
        {
            new Session
            {
                Id = Guid.Parse("12121212-aaaa-bbbb-cccc-000000000001"),
                StartDateTime = new DateTime(2025, 03, 27, 9, 0, 0, DateTimeKind.Utc),
                EndDateTime = new DateTime(2025, 03, 27, 10, 0, 0, DateTimeKind.Utc),

                SessionTypeId = Guid.Parse("99999999-3333-3333-3333-333333333001"),
                MeetingId = Guid.Parse("ffffffff-9999-9999-9999-999999999001"),
                TopicId = Guid.Parse("aaaaaaaa-4444-4444-4444-444444444003"),

                RequestStatusId = Guid.Parse("33333333-cccc-cccc-cccc-ccccccccc002"),
                ProgressStatusId = Guid.Parse("44444444-dddd-dddd-dddd-ddddddddd002"),

                CreatedAt = SeededAt
            },
            new Session
            {
                Id = Guid.Parse("12121212-aaaa-bbbb-cccc-000000000002"),
                StartDateTime = new DateTime(2025, 03, 27, 10, 15, 0, DateTimeKind.Utc),
                EndDateTime = new DateTime(2025, 03, 27, 11, 30, 0, DateTimeKind.Utc),

                SessionTypeId = Guid.Parse("99999999-3333-3333-3333-333333333002"),
                MeetingId = Guid.Parse("ffffffff-9999-9999-9999-999999999001"),
                TopicId = Guid.Parse("aaaaaaaa-4444-4444-4444-444444444001"),

                RequestStatusId = Guid.Parse("33333333-cccc-cccc-cccc-ccccccccc002"),
                ProgressStatusId = Guid.Parse("44444444-dddd-dddd-dddd-ddddddddd002"),

                CreatedAt = SeededAt
            }
        };
    }

    private static IEnumerable<object> GetProjectTopics()
    {
        return new[]
        {
            new
            {
                ProjectsId = new Guid("dddddddd-7777-7777-7777-777777777001"),
                TopicsId   = new Guid("aaaaaaaa-4444-4444-4444-444444444001")
            },
            new
            {
                ProjectsId = new Guid("dddddddd-7777-7777-7777-777777777001"),
                TopicsId   = new Guid("aaaaaaaa-4444-4444-4444-444444444002")
            }
        };
    }

    private static IEnumerable<object> GetMeetingTopics()
    {
        return new[]
        {
            new
            {
                MeetingsId = new Guid("ffffffff-9999-9999-9999-999999999001"),
                TopicsId   = new Guid("aaaaaaaa-4444-4444-4444-444444444001")
            },
            new
            {
                MeetingsId = new Guid("ffffffff-9999-9999-9999-999999999001"),
                TopicsId   = new Guid("aaaaaaaa-4444-4444-4444-444444444003")
            }
        };
    }

    private static IEnumerable<object> GetProjectDocuments()
    {
        return new[]
        {
            new
            {
                ProjectsId  = new Guid("dddddddd-7777-7777-7777-777777777001"),
                DocumentsId = new Guid("cccccccc-6666-6666-6666-666666666001")
            }
        };
    }

    private static IEnumerable<object> GetMeetingDocuments()
    {
        return new[]
        {
            new
            {
                MeetingsId  = new Guid("ffffffff-9999-9999-9999-999999999001"),
                DocumentsId = new Guid("cccccccc-6666-6666-6666-666666666002")
            }
        };
    }
}
