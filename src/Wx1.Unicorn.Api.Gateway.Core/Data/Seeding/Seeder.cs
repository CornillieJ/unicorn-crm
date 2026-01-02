using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Gateway.Core.Entities;

namespace Wx1.Unicorn.Api.Gateway.Core.Data.Seeding;

public static class Seeder
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        #region Get data

        IEnumerable<ApplicationUser> users = GetUsers();
        IEnumerable<Location> locations = GetLocations();
        IEnumerable<LogisticType> logisticTypes = GetLogisticTypes();
        IEnumerable<LogisticProgressStatus> logisticProgressStatuses =
            GetLogisticProgressStatuses();
        IEnumerable<LogisticSecurityLevel> logisticSecurityLevels = GetLogisticSecurityLevels();
        IEnumerable<MeetingAttendee> meetingAttendees = GetMeetingAttendees();
        IEnumerable<MeetingHost> meetingHosts = GetMeetingHosts();
        IEnumerable<PersonProject> personProjects = GetPersonProjects();
        IEnumerable<ClassificationClearance> classificationClearances =
            GetClassificationClearances();
        IEnumerable<Encounter> encounters = GetEncounters();
        IEnumerable<Logistic> logistics = GetLogistics();
        IEnumerable<object> attendeeLogistics = GetAttendeeLogistics();

        #endregion Get data

        #region hasData methods

        modelBuilder.Entity<ApplicationUser>().HasData(users);
        modelBuilder.Entity<Location>().HasData(locations);
        modelBuilder.Entity<LogisticType>().HasData(logisticTypes);
        modelBuilder.Entity<LogisticProgressStatus>().HasData(logisticProgressStatuses);
        modelBuilder.Entity<LogisticSecurityLevel>().HasData(logisticSecurityLevels);
        modelBuilder.Entity<MeetingAttendee>().HasData(meetingAttendees);
        modelBuilder.Entity<MeetingHost>().HasData(meetingHosts);
        modelBuilder.Entity<PersonProject>().HasData(personProjects);
        modelBuilder.Entity<ClassificationClearance>().HasData(classificationClearances);
        modelBuilder.Entity<Encounter>().HasData(encounters);
        modelBuilder.Entity<Logistic>().HasData(logistics);
        modelBuilder.Entity(nameof(Logistic) + nameof(MeetingAttendee)).HasData(attendeeLogistics);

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

    private static IEnumerable<Location> GetLocations()
    {
        return new[]
        {
            new Location
            {
                Id = Guid.Parse("10101010-1010-1010-1010-101010101001"),
                Name = "Radisson Collection Grand Place Brussels",
                Street = "Wolvengrracht",
                Number = "47",
                City = "Brussels",
                PostalCode = "1000",
                Latitude = 50.8503,
                Longitude = 4.3517,
                MeetingIds = new List<Guid>(),
                CreatedAt = DateTime.UtcNow,
            },
            new Location
            {
                Id = Guid.Parse("10101010-1010-1010-1010-101010101002"),
                Name = "Hotel Le Plaza Brussels",
                Street = "Adolphe Maxlaan",
                Number = "118",
                City = "Brussels",
                PostalCode = "1000",
                Latitude = 50.8503,
                Longitude = 4.3517,
                MeetingIds = new List<Guid>(),
                CreatedAt = DateTime.UtcNow,
            },
            new Location
            {
                Id = Guid.Parse("10101010-1010-1010-1010-101010101003"),
                Name = "Boury Roeselare",
                Street = "Rumbeeksesteenweg",
                Number = "300",
                City = "Roeselare",
                PostalCode = "8800",
                Latitude = 50.8655,
                Longitude = 3.1306,
                MeetingIds = new List<Guid>(),
                CreatedAt = DateTime.UtcNow,
            },
            new Location
            {
                Id = Guid.Parse("10101010-1010-1010-1010-101010101004"),
                Name = "Brussels Airport",
                Street = "Avenue de l'Aéroport",
                Number = "1",
                City = "Zaventem",
                PostalCode = "1930",
                Latitude = 50.9014,
                Longitude = 4.4843,
                MeetingIds = new List<Guid>(),
                CreatedAt = DateTime.UtcNow,
            },
            new Location
            {
                Id = Guid.Parse("10101010-1010-1010-1010-101010101005"),
                Name = "Atomium",
                Street = "Atomiumplein",
                Number = "1",
                City = "Brussels",
                PostalCode = "1020",
                Latitude = 50.8949,
                Longitude = 4.3404,
                MeetingIds = new List<Guid>(),
                CreatedAt = DateTime.UtcNow,
            },
        };
    }

    private static IEnumerable<LogisticType> GetLogisticTypes()
    {
        return new[]
        {
            new LogisticType
            {
                Id = Guid.Parse("20202020-2020-2020-2020-202020202001"),
                Name = "Transport",
                CreatedAt = DateTime.UtcNow,
            },
            new LogisticType
            {
                Id = Guid.Parse("20202020-2020-2020-2020-202020202002"),
                Name = "Accommodatie",
                CreatedAt = DateTime.UtcNow,
            },
            new LogisticType
            {
                Id = Guid.Parse("20202020-2020-2020-2020-202020202003"),
                Name = "Catering",
                CreatedAt = DateTime.UtcNow,
            },
            new LogisticType
            {
                Id = Guid.Parse("20202020-2020-2020-2020-202020202004"),
                Name = "Beveiliging",
                CreatedAt = DateTime.UtcNow,
            },
        };
    }

    private static IEnumerable<LogisticProgressStatus> GetLogisticProgressStatuses()
    {
        return new[]
        {
            new LogisticProgressStatus
            {
                Id = Guid.Parse("30303030-3030-3030-3030-303030303001"),
                Name = "Te plannen",
                Description = "Logistiek moet nog gepland worden",
                CreatedAt = DateTime.UtcNow,
            },
            new LogisticProgressStatus
            {
                Id = Guid.Parse("30303030-3030-3030-3030-303030303002"),
                Name = "Gepland",
                Description = "Logistiek is gepland",
                CreatedAt = DateTime.UtcNow,
            },
            new LogisticProgressStatus
            {
                Id = Guid.Parse("30303030-3030-3030-3030-303030303003"),
                Name = "In voorbereiding",
                Description = "Logistiek wordt voorbereid",
                CreatedAt = DateTime.UtcNow,
            },
            new LogisticProgressStatus
            {
                Id = Guid.Parse("30303030-3030-3030-3030-303030303004"),
                Name = "Klaar",
                Description = "Logistiek is klaar voor uitvoering",
                CreatedAt = DateTime.UtcNow,
            },
            new LogisticProgressStatus
            {
                Id = Guid.Parse("30303030-3030-3030-3030-303030303005"),
                Name = "Lopend",
                Description = "Logistiek is momenteel actief",
                CreatedAt = DateTime.UtcNow,
            },
            new LogisticProgressStatus
            {
                Id = Guid.Parse("30303030-3030-3030-3030-303030303006"),
                Name = "Voltooid",
                Description = "Logistiek is afgerond",
                CreatedAt = DateTime.UtcNow,
            },
            new LogisticProgressStatus
            {
                Id = Guid.Parse("30303030-3030-3030-3030-303030303007"),
                Name = "Geannuleerd",
                Description = "Logistiek is geannuleerd",
                CreatedAt = DateTime.UtcNow,
            },
        };
    }

    private static IEnumerable<LogisticSecurityLevel> GetLogisticSecurityLevels()
    {
        return new[]
        {
            new LogisticSecurityLevel
            {
                Id = Guid.Parse("40404040-4040-4040-4040-404040404001"),
                Name = "Geen beveiliging",
                Description = "Standaard logistiek zonder speciale beveiligingsmaatregelen",
                CreatedAt = DateTime.UtcNow,
            },
            new LogisticSecurityLevel
            {
                Id = Guid.Parse("40404040-4040-4040-4040-404040404002"),
                Name = "Basis beveiliging",
                Description = "Algemene veiligheidscontroles en standaard protocollen",
                CreatedAt = DateTime.UtcNow,
            },
            new LogisticSecurityLevel
            {
                Id = Guid.Parse("40404040-4040-4040-4040-404040404003"),
                Name = "Politie escorte",
                Description = "Politiebegeleiding tijdens transport",
                CreatedAt = DateTime.UtcNow,
            },
            new LogisticSecurityLevel
            {
                Id = Guid.Parse("40404040-4040-4040-4040-404040404004"),
                Name = "Militaire beveiliging",
                Description = "Militaire escort en beveiligingspersoneel",
                CreatedAt = DateTime.UtcNow,
            },
            new LogisticSecurityLevel
            {
                Id = Guid.Parse("40404040-4040-4040-4040-404040404005"),
                Name = "Speciale eenheden",
                Description = "Inzet van speciale beveiligingseenheden voor hoogrisico transport",
                CreatedAt = DateTime.UtcNow,
            },
            new LogisticSecurityLevel
            {
                Id = Guid.Parse("40404040-4040-4040-4040-404040404006"),
                Name = "Covert transport",
                Description = "Onopvallend transport met vermomde voertuigen en personeel",
                CreatedAt = DateTime.UtcNow,
            },
        };
    }

    private static IEnumerable<MeetingAttendee> GetMeetingAttendees()
    {
        return
        [
            new MeetingAttendee
            {
                Id = Guid.Parse("50505050-5050-5050-5050-505050505001"),
                SeatNumber = 1,
                MeetingId = Guid.Parse("60606060-6060-6060-6060-606060606001"),
                PositionId = Guid.Parse("88888888-8888-8888-8888-888888888001"), // CRM Position "Analist"
                PersonId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc01"), // CRM Person "Niels"
                CreatedAt = DateTime.UtcNow,
            },
            new MeetingAttendee
            {
                Id = Guid.Parse("50505050-5050-5050-5050-505050505002"),
                SeatNumber = 2,
                MeetingId = Guid.Parse("60606060-6060-6060-6060-606060606001"),
                PositionId = Guid.Parse("88888888-8888-8888-8888-888888888002"), // CRM Position "Voorzitter"
                PersonId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc02"), // CRM Person "Jeffrey"
                CreatedAt = DateTime.UtcNow,
            },
            new MeetingAttendee
            {
                Id = Guid.Parse("50505050-5050-5050-5050-505050505003"),
                SeatNumber = 3,
                MeetingId = Guid.Parse("60606060-6060-6060-6060-606060606002"),
                PositionId = Guid.Parse("88888888-8888-8888-8888-888888888003"), // CRM Position "Notulist"
                PersonId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc03"), // CRM Person "Arne"
                CreatedAt = DateTime.UtcNow,
            },
        ];
    }

    private static IEnumerable<MeetingHost> GetMeetingHosts()
    {
        return new[]
        {
            new MeetingHost
            {
                Id = Guid.Parse("70707070-7070-7070-7070-707070707001"),
                MeetingId = Guid.Parse("60606060-6060-6060-6060-606060606001"),
                OrganisationId = Guid.Parse("99999999-9999-9999-9999-999999999001"), // CRM Organisation "MI6"
                CreatedAt = DateTime.UtcNow,
            },
            new MeetingHost
            {
                Id = Guid.Parse("70707070-7070-7070-7070-707070707002"),
                MeetingId = Guid.Parse("60606060-6060-6060-6060-606060606002"),
                OrganisationId = Guid.Parse("99999999-9999-9999-9999-999999999004"), // CRM Organisation "MIVD"
                CreatedAt = DateTime.UtcNow,
            },
        };
    }

    private static IEnumerable<PersonProject> GetPersonProjects()
    {
        return new[]
        {
            new PersonProject
            {
                Id = Guid.Parse("80808080-8080-8080-8080-808080808001"),
                PersonId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc01"), // CRM Person "Niels"
                ProjectId = Guid.Parse("90909090-9090-9090-9090-909090909001"),
                CreatedAt = DateTime.UtcNow,
            },
            new PersonProject
            {
                Id = Guid.Parse("80808080-8080-8080-8080-808080808002"),
                PersonId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc02"), // CRM Person "Jeffrey"
                ProjectId = Guid.Parse("90909090-9090-9090-9090-909090909001"),
                CreatedAt = DateTime.UtcNow,
            },
            new PersonProject
            {
                Id = Guid.Parse("80808080-8080-8080-8080-808080808003"),
                PersonId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc03"), // CRM Person "Arne"
                ProjectId = Guid.Parse("90909090-9090-9090-9090-909090909002"),
                CreatedAt = DateTime.UtcNow,
            },
        };
    }

    private static IEnumerable<ClassificationClearance> GetClassificationClearances()
    {
        return new[]
        {
            new ClassificationClearance
            {
                Id = Guid.Parse("91919191-9191-9191-9191-919191919101"),
                ClearanceId = Guid.Parse("33333333-3333-3333-3333-333333333001"), // CRM ClearanceLevel "Publiek"
                ClassificationId = Guid.Parse("92929292-9292-9292-9292-929292929201"), // PM ClassificationLevel "Publiek"
                CreatedAt = DateTime.UtcNow,
            },
            new ClassificationClearance
            {
                Id = Guid.Parse("91919191-9191-9191-9191-919191919102"),
                ClearanceId = Guid.Parse("33333333-3333-3333-3333-333333333002"), // CRM ClearanceLevel "Gevoelig - niet geclassificeerd"
                ClassificationId = Guid.Parse("92929292-9292-9292-9292-929292929202"), // PM ClassificationLevel "Gevoelig - niet geclassificeerd"
                CreatedAt = DateTime.UtcNow,
            },
            new ClassificationClearance
            {
                Id = Guid.Parse("91919191-9191-9191-9191-919191919103"),
                ClearanceId = Guid.Parse("33333333-3333-3333-3333-333333333003"), // CRM ClearanceLevel "Vertrouwelijk"
                ClassificationId = Guid.Parse("92929292-9292-9292-9292-929292929203"), // PM ClassificationLevel "Vertrouwelijk"
                CreatedAt = DateTime.UtcNow,
            },
            new ClassificationClearance
            {
                Id = Guid.Parse("91919191-9191-9191-9191-919191919104"),
                ClearanceId = Guid.Parse("33333333-3333-3333-3333-333333333004"), // CRM ClearanceLevel "Geheim"
                ClassificationId = Guid.Parse("92929292-9292-9292-9292-929292929204"), // PM ClassificationLevel "Geheim"
                CreatedAt = DateTime.UtcNow,
            },
            new ClassificationClearance
            {
                Id = Guid.Parse("91919191-9191-9191-9191-919191919105"),
                ClearanceId = Guid.Parse("33333333-3333-3333-3333-333333333005"), // CRM ClearanceLevel "Zeer geheim"
                ClassificationId = Guid.Parse("92929292-9292-9292-9292-929292929205"), // PM ClassificationLevel "Zeer geheim"
                CreatedAt = DateTime.UtcNow,
            },
            new ClassificationClearance
            {
                Id = Guid.Parse("91919191-9191-9191-9191-919191919106"),
                ClearanceId = Guid.Parse("33333333-3333-3333-3333-333333333006"), // CRM ClearanceLevel "Zeer geheim - Codewoord"
                ClassificationId = Guid.Parse("92929292-9292-9292-9292-929292929206"), // PM ClassificationLevel "Zeer geheim - Codewoord"
                CreatedAt = DateTime.UtcNow,
            },
        };
    }

    private static IEnumerable<Encounter> GetEncounters()
    {
        return new[]
        {
            new Encounter
            {
                Id = Guid.Parse("12121212-1212-1212-1212-121212121201"),
                MeetingId = Guid.Parse("60606060-6060-6060-6060-606060606001"),
                RelationId = Guid.Parse("13131313-1313-1313-1313-131313131301"),
                CreatedAt = DateTime.UtcNow,
            },
            new Encounter
            {
                Id = Guid.Parse("12121212-1212-1212-1212-121212121202"),
                MeetingId = Guid.Parse("60606060-6060-6060-6060-606060606002"),
                RelationId = Guid.Parse("13131313-1313-1313-1313-131313131302"),
                CreatedAt = DateTime.UtcNow,
            },
        };
    }

    private static IEnumerable<Logistic> GetLogistics()
    {
        return new[]
        {
            new Logistic
            {
                Id = Guid.Parse("14141414-1414-1414-1414-141414141401"),
                StartDate = DateTime.Now.AddDays(1),
                EndDate = DateTime.Now.AddDays(2),
                Price = 250.00m,
                Description = "VIP transport met beveiliging",
                ExtraInfo =
                    "Vereist politie escorte en beveiligde voertuig. Contacteer 24u voor vertrek.",
                TypeId = Guid.Parse("20202020-2020-2020-2020-202020202001"), // Transport
                ServiceId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa003"), // CRM Service "Taxisverts"
                SecurityLevelId = Guid.Parse("40404040-4040-4040-4040-404040404003"), // Politie escorte
                StartLocationId = Guid.Parse("10101010-1010-1010-1010-101010101001"), // Radisson
                EndLocationId = Guid.Parse("10101010-1010-1010-1010-101010101003"), // Boury
                ProgressStatusId = Guid.Parse("30303030-3030-3030-3030-303030303002"), // Gepland
                CreatedAt = DateTime.UtcNow,
            },
            new Logistic
            {
                Id = Guid.Parse("14141414-1414-1414-1414-141414141402"),
                StartDate = DateTime.Now.AddDays(3),
                EndDate = DateTime.Now.AddDays(5),
                Price = 1200.00m,
                Description = "Executive suite met ontbijt en beveiliging",
                ExtraInfo =
                    "Speciale eenheden beveiliging 24/7. Suite op top verdiep met panoramisch uitzicht.",
                TypeId = Guid.Parse("20202020-2020-2020-2020-202020202002"), // Accommodatie
                ServiceId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa001"), // CRM Service "Radisson"
                SecurityLevelId = Guid.Parse("40404040-4040-4040-4040-404040404005"), // Speciale eenheden
                StartLocationId = Guid.Parse("10101010-1010-1010-1010-101010101002"), // Hotel Le Plaza
                EndLocationId = Guid.Parse("10101010-1010-1010-1010-101010101002"), // Hotel Le Plaza
                ProgressStatusId = Guid.Parse("30303030-3030-3030-3030-303030303001"), // Te plannen
                CreatedAt = DateTime.UtcNow,
            },
            new Logistic
            {
                Id = Guid.Parse("14141414-1414-1414-1414-141414141403"),
                StartDate = DateTime.Now.AddDays(2),
                EndDate = DateTime.Now.AddDays(2),
                Price = 350.00m,
                Description = "Lunch meeting voor 4 personen in exclusief restaurant",
                ExtraInfo =
                    "Menu al geselecteerd. Dieetwensen: 1 vegetarisch, 1 glutenvrij. Reservering onder naam 'Project Unicorn'.",
                TypeId = Guid.Parse("20202020-2020-2020-2020-202020202003"), // Catering
                ServiceId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa004"), // CRM Service "Boury"
                SecurityLevelId = Guid.Parse("40404040-4040-4040-4040-404040404002"), // Basis beveiliging
                StartLocationId = Guid.Parse("10101010-1010-1010-1010-101010101003"), // Boury
                EndLocationId = Guid.Parse("10101010-1010-1010-1010-101010101003"), // Boury
                ProgressStatusId = Guid.Parse("30303030-3030-3030-3030-303030303004"), // Klaar
                CreatedAt = DateTime.UtcNow,
            },
            new Logistic
            {
                Id = Guid.Parse("14141414-1414-1414-1414-141414141404"),
                StartDate = DateTime.Now.AddDays(4),
                EndDate = DateTime.Now.AddDays(4),
                Price = 180.00m,
                Description = "Pickup van Brussels Airport met beveiligde transport",
                ExtraInfo =
                    "Vlucht BA847 om 14:30. Chauffeur wacht bij aankomsthal met naambord. Bagage limiet: 2 koffers per persoon.",
                TypeId = Guid.Parse("20202020-2020-2020-2020-202020202001"), // Transport
                ServiceId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa003"), // CRM Service "Taxisverts"
                SecurityLevelId = Guid.Parse("40404040-4040-4040-4040-404040404003"), // Politie escorte
                StartLocationId = Guid.Parse("10101010-1010-1010-1010-101010101004"), // Brussels Airport
                EndLocationId = Guid.Parse("10101010-1010-1010-1010-101010101001"), // Radisson
                ProgressStatusId = Guid.Parse("30303030-3030-3030-3030-303030303002"), // Gepland
                CreatedAt = DateTime.UtcNow,
            },
            new Logistic
            {
                Id = Guid.Parse("14141414-1414-1414-1414-141414141405"),
                StartDate = DateTime.Now.AddDays(5),
                EndDate = DateTime.Now.AddDays(5),
                Price = 450.00m,
                Description = "tour door Brussel met professionele gids",
                ExtraInfo =
                    "Gids spreekt Engels en Nederlands. Tour duurt 3 uur. Focus op historische centrum en EU instellingen.",
                TypeId = Guid.Parse("20202020-2020-2020-2020-202020202004"), // Beveiliging
                ServiceId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa002"), // CRM Service "Hotel Le Plaza Brussels"
                SecurityLevelId = Guid.Parse("40404040-4040-4040-4040-404040404002"), // Basis beveiliging
                StartLocationId = Guid.Parse("10101010-1010-1010-1010-101010101001"), // Radisson
                EndLocationId = Guid.Parse("10101010-1010-1010-1010-101010101001"), // Radisson
                ProgressStatusId = Guid.Parse("30303030-3030-3030-3030-303030303004"), // Klaar
                CreatedAt = DateTime.UtcNow,
            },
            new Logistic
            {
                Id = Guid.Parse("14141414-1414-1414-1414-141414141406"),
                StartDate = DateTime.Now.AddDays(6),
                EndDate = DateTime.Now.AddDays(6),
                Price = 85.00m,
                Description = "Bezoek aan Atomium met skip-the-line tickets",
                ExtraInfo =
                    "Tickets reeds aangekocht. Ontmoetingspunt: ingang Atomium om 10:00. Duur bezoek: 2 uur.",
                TypeId = Guid.Parse("20202020-2020-2020-2020-202020202003"), // Catering
                ServiceId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa004"), // CRM Service "Boury"
                SecurityLevelId = Guid.Parse("40404040-4040-4040-4040-404040404001"), // Geen beveiliging
                StartLocationId = Guid.Parse("10101010-1010-1010-1010-101010101001"), // Radisson
                EndLocationId = Guid.Parse("10101010-1010-1010-1010-101010101005"), // Atomium
                ProgressStatusId = Guid.Parse("30303030-3030-3030-3030-303030303004"), // Klaar
                CreatedAt = DateTime.UtcNow,
            },
        };
    }

    private static IEnumerable<object> GetAttendeeLogistics()
    {
        return new[]
        {
            new
            {
                AttendeesId = Guid.Parse("50505050-5050-5050-5050-505050505001"),
                LogisticsId = Guid.Parse("14141414-1414-1414-1414-141414141401"),
            },
            new
            {
                AttendeesId = Guid.Parse("50505050-5050-5050-5050-505050505002"),
                LogisticsId = Guid.Parse("14141414-1414-1414-1414-141414141402"),
            },
            new
            {
                AttendeesId = Guid.Parse("50505050-5050-5050-5050-505050505003"),
                LogisticsId = Guid.Parse("14141414-1414-1414-1414-141414141403"),
            },
            new
            {
                AttendeesId = Guid.Parse("50505050-5050-5050-5050-505050505001"),
                LogisticsId = Guid.Parse("14141414-1414-1414-1414-141414141404"),
            },
            new
            {
                AttendeesId = Guid.Parse("50505050-5050-5050-5050-505050505002"),
                LogisticsId = Guid.Parse("14141414-1414-1414-1414-141414141405"),
            },
            new
            {
                AttendeesId = Guid.Parse("50505050-5050-5050-5050-505050505003"),
                LogisticsId = Guid.Parse("14141414-1414-1414-1414-141414141406"),
            },
        };
    }
}
