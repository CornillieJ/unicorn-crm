using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Crm.Core.Entities;

namespace Wx1.Unicorn.Api.Crm.Core.Data.Seeding;

public static class Seeder
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        #region Get data

        //Example of seeding, build seeding in separate method
        IEnumerable<ApplicationUser> users = GetUsers();
        IEnumerable<IdentityRole> roles = GetRoles();

        IEnumerable<Country> countries = GetCountries();
        IEnumerable<OrganisationType> organisationTypes = GetOrganisationTypes();
        IEnumerable<ClearanceLevel> clearanceLevels = GetClearanceLevels();
        IEnumerable<DocumentType> documentTypes = GetDocumentTypes();
        IEnumerable<HistoryType> historyTypes = GetHistoryTypes();
        IEnumerable<InsightType> insightTypes = GetInsightTypes();
        IEnumerable<Amenity> amenities = GetAmenities();
        IEnumerable<Position> positions = GetPositions();

        IEnumerable<Organisation> organisations = GetOrganisations();
        IEnumerable<Service> services = GetServices();
        IEnumerable<Department> departments = GetDepartments();
        IEnumerable<Person> people = GetPeople();
        IEnumerable<PointOfContact> pointsOfContact = GetPointsOfContact();
        IEnumerable<Document> documents = GetDocuments();
        IEnumerable<History> histories = GetHistories();
        IEnumerable<Insight> insights = GetInsights();
        IEnumerable<LicensePlate> licensePlates = GetLicensePlates();
        IEnumerable<Relation> relations = GetRelations();

        IEnumerable<Object> amenitiesServices = GetAmenitesServices();
        IEnumerable<Object> licensePlatesPeople = GetLicensePlatesPeople();
        IEnumerable<Object> departementsLicensePlates = GetDepartementsLicensePlates();
        IEnumerable<Object> personPosition = GetPersonPosition();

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
                }
            );
        modelBuilder
            .Entity<IdentityUserRole<string>>()
            .HasData(
                new IdentityUserRole<string>
                {
                    RoleId = roles.Skip(1).First().Id,
                    UserId = users.Skip(1).First().Id,
                }
            );

        modelBuilder.Entity<Country>().HasData(countries);
        modelBuilder.Entity<OrganisationType>().HasData(organisationTypes);
        modelBuilder.Entity<ClearanceLevel>().HasData(clearanceLevels);
        modelBuilder.Entity<DocumentType>().HasData(documentTypes);
        modelBuilder.Entity<HistoryType>().HasData(historyTypes);
        modelBuilder.Entity<InsightType>().HasData(insightTypes);
        modelBuilder.Entity<Amenity>().HasData(amenities);
        modelBuilder.Entity<Position>().HasData(positions);

        modelBuilder.Entity<Organisation>().HasData(organisations);
        modelBuilder.Entity<Service>().HasData(services);
        modelBuilder.Entity<Department>().HasData(departments);
        modelBuilder.Entity<Person>().HasData(people);
        modelBuilder.Entity<PointOfContact>().HasData(pointsOfContact);
        modelBuilder.Entity<Document>().HasData(documents);
        modelBuilder.Entity<History>().HasData(histories);
        modelBuilder.Entity<Insight>().HasData(insights);
        modelBuilder.Entity<LicensePlate>().HasData(licensePlates);
        modelBuilder.Entity<Relation>().HasData(relations);

        modelBuilder.Entity(nameof(Amenity) + nameof(Service)).HasData(amenitiesServices);
        modelBuilder.Entity(nameof(LicensePlate) + nameof(Person)).HasData(licensePlatesPeople);
        modelBuilder
            .Entity(nameof(Department) + nameof(LicensePlate))
            .HasData(departementsLicensePlates);
        modelBuilder.Entity(nameof(Person) + nameof(Position)).HasData(personPosition);

        #endregion hasData methods
    }

    private static IEnumerable<Country> GetCountries()
    {
        return new[]
        {
            new Country
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111001"),
                Name = "België",
                Abbreviation = "BE",
                CreatedAt = DateTime.UtcNow,
            },
            new Country
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111002"),
                Name = "Nederland",
                Abbreviation = "NL",
                CreatedAt = DateTime.UtcNow,
            },
            new Country
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111003"),
                Name = "Verenigd Koninkrijk",
                Abbreviation = "VK",
                CreatedAt = DateTime.UtcNow,
            },
            new Country
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111004"),
                Name = "Frankrijk",
                Abbreviation = "FR",
                CreatedAt = DateTime.UtcNow,
            },
            new Country
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111005"),
                Name = "Canada",
                Abbreviation = "CA",
                CreatedAt = DateTime.UtcNow,
            },
        };
    }

    private static IEnumerable<OrganisationType> GetOrganisationTypes()
    {
        return new[]
        {
            new OrganisationType
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222001"),
                Name = "Defensie",
                Description = "Nationaal defensie/leger",
                CreatedAt = DateTime.UtcNow,
            },
            new OrganisationType
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222002"),
                Name = "Inlichtingendienst",
                Description = "Inlichtingen- en veiligheidsdienst",
                CreatedAt = DateTime.UtcNow,
            },
            new OrganisationType
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222003"),
                Name = "Internationale partner",
                Description = "Buitenlandse partnerorganisatie",
                CreatedAt = DateTime.UtcNow,
            },
            new OrganisationType
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222004"),
                Name = "Dienstverlener",
                Description = "Externe leverancier of contractant",
                CreatedAt = DateTime.UtcNow,
            },
        };
    }

    private static IEnumerable<ClearanceLevel> GetClearanceLevels()
    {
        return new[]
        {
            new ClearanceLevel
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333001"),
                Name = "Publiek",
                CreatedAt = DateTime.UtcNow,
            },
            new ClearanceLevel
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333002"),
                Name = "Gevoelig - niet geclassificeerd",
                CreatedAt = DateTime.UtcNow,
            },
            new ClearanceLevel
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333003"),
                Name = "Vertrouwelijk",
                CreatedAt = DateTime.UtcNow,
            },
            new ClearanceLevel
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333004"),
                Name = "Geheim",
                CreatedAt = DateTime.UtcNow,
            },
            new ClearanceLevel
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333005"),
                Name = "Zeer geheim",
                CreatedAt = DateTime.UtcNow,
            },
            new ClearanceLevel
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333006"),
                Name = "Zeer geheim - Codewoord",
                CreatedAt = DateTime.UtcNow,
            },
        };
    }

    private static IEnumerable<DocumentType> GetDocumentTypes()
    {
        return new[]
        {
            new DocumentType
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444001"),
                Name = "Passport",
                Description = "Passport",
                CreatedAt = DateTime.UtcNow,
            },
            new DocumentType
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444002"),
                Name = "Identiteitskaart",
                Description = "Identiteitskaart",
                CreatedAt = DateTime.UtcNow,
            },
            new DocumentType
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444003"),
                Name = "Rijbewijs",
                Description = "Rijbewijs",
                CreatedAt = DateTime.UtcNow,
            },
            new DocumentType
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444004"),
                Name = "Certificaat van veiligheidsmachtiging",
                Description = "Bewijs van veiligheidsmachtiging",
                CreatedAt = DateTime.UtcNow,
            },
            new DocumentType
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444005"),
                Name = "Werknemers contract",
                Description = "Contract",
                CreatedAt = DateTime.UtcNow,
            },
        };
    }

    private static IEnumerable<HistoryType> GetHistoryTypes()
    {
        return new[]
        {
            new HistoryType
            {
                Id = Guid.Parse("55555555-5555-5555-5555-555555555001"),
                Name = "Cirriculum vitae",
                Description = "overzicht van vorige werkervaringen",
                CreatedAt = DateTime.UtcNow,
            },
            new HistoryType
            {
                Id = Guid.Parse("55555555-5555-5555-5555-555555555002"),
                Name = "Diploma",
                Description = "Diploma van de gevolgde opleiding",
                CreatedAt = DateTime.UtcNow,
            },
            new HistoryType
            {
                Id = Guid.Parse("55555555-5555-5555-5555-555555555003"),
                Name = "Training",
                Description = "Bewijs van de gevolgde training",
                CreatedAt = DateTime.UtcNow,
            },
        };
    }

    private static IEnumerable<InsightType> GetInsightTypes()
    {
        return new[]
        {
            new InsightType
            {
                Id = Guid.Parse("66666666-6666-6666-6666-666666666001"),
                Name = "Notitie",
                Description = "Algemene notitie",
                CreatedAt = DateTime.UtcNow,
            },
            new InsightType
            {
                Id = Guid.Parse("66666666-6666-6666-6666-666666666002"),
                Name = "Risico",
                Description = "Risico gerelateerde informatie",
                CreatedAt = DateTime.UtcNow,
            },
            new InsightType
            {
                Id = Guid.Parse("66666666-6666-6666-6666-666666666003"),
                Name = "Voorkeur",
                Description = "Voorkeuren",
                CreatedAt = DateTime.UtcNow,
            },
            new InsightType
            {
                Id = Guid.Parse("66666666-6666-6666-6666-666666666004"),
                Name = "Allergie",
                Description = "Allergieën",
                CreatedAt = DateTime.UtcNow,
            },
        };
    }

    private static IEnumerable<Amenity> GetAmenities()
    {
        return new[]
        {
            new Amenity
            {
                Id = Guid.Parse("77777777-7777-7777-7777-777777777001"),
                Name = "Wi-Fi",
                CreatedAt = DateTime.UtcNow,
            },
            new Amenity
            {
                Id = Guid.Parse("77777777-7777-7777-7777-777777777002"),
                Name = "Parking",
                CreatedAt = DateTime.UtcNow,
            },
            new Amenity
            {
                Id = Guid.Parse("77777777-7777-7777-7777-777777777003"),
                Name = "Ontbijt",
                CreatedAt = DateTime.UtcNow,
            },
            new Amenity
            {
                Id = Guid.Parse("77777777-7777-7777-7777-777777777004"),
                Name = "Restaurant",
                CreatedAt = DateTime.UtcNow,
            },
            new Amenity
            {
                Id = Guid.Parse("77777777-7777-7777-7777-777777777005"),
                Name = "Gym",
                CreatedAt = DateTime.UtcNow,
            },
            new Amenity
            {
                Id = Guid.Parse("77777777-7777-7777-7777-777777777006"),
                Name = "Bar",
                CreatedAt = DateTime.UtcNow,
            },
            new Amenity
            {
                Id = Guid.Parse("77777777-7777-7777-7777-777777777008"),
                Name = "Airco",
                CreatedAt = DateTime.UtcNow,
            },
        };
    }

    private static IEnumerable<Position> GetPositions()
    {
        return new[]
        {
            new Position
            {
                Id = Guid.Parse("88888888-8888-8888-8888-888888888001"),
                Title = "Analist",
                CreatedAt = DateTime.UtcNow,
            },
            new Position
            {
                Id = Guid.Parse("88888888-8888-8888-8888-888888888002"),
                Title = "Voorzitter",
                CreatedAt = DateTime.UtcNow,
            },
            new Position
            {
                Id = Guid.Parse("88888888-8888-8888-8888-888888888003"),
                Title = "Notulist",
                CreatedAt = DateTime.UtcNow,
            },
            new Position
            {
                Id = Guid.Parse("88888888-8888-8888-8888-888888888004"),
                Title = "Deelnemer",
                CreatedAt = DateTime.UtcNow,
            },
        };
    }

    private static IEnumerable<Organisation> GetOrganisations()
    {
        return new[]
        {
            new Organisation
            {
                Id = Guid.Parse("99999999-9999-9999-9999-999999999001"),
                Name = "MI6",
                Description = "Britse buitenlandse inlichtingendienst",
                TypeId = Guid.Parse("22222222-2222-2222-2222-222222222002"),
                CountryId = Guid.Parse("11111111-1111-1111-1111-111111111002"),
                CreatedAt = DateTime.UtcNow,
            },
            new Organisation
            {
                Id = Guid.Parse("99999999-9999-9999-9999-999999999002"),
                Name = "CSE",
                Description = "Canadese signals intelligence en cyber-defensie",
                TypeId = Guid.Parse("22222222-2222-2222-2222-222222222002"),
                CountryId = Guid.Parse("11111111-1111-1111-1111-111111111005"),
                CreatedAt = DateTime.UtcNow,
            },
            new Organisation
            {
                Id = Guid.Parse("99999999-9999-9999-9999-999999999003"),
                Name = "DGSI",
                Description = "Franse binnenlandse veiligheidsdienst",
                TypeId = Guid.Parse("22222222-2222-2222-2222-222222222001"),
                CountryId = Guid.Parse("11111111-1111-1111-1111-111111111004"),
                CreatedAt = DateTime.UtcNow,
            },
            new Organisation
            {
                Id = Guid.Parse("99999999-9999-9999-9999-999999999004"),
                Name = "MIVD",
                Description = "Nederlandse militaire inlichtingen- en veiligheidsdienst",
                TypeId = Guid.Parse("22222222-2222-2222-2222-222222222002"),
                CountryId = Guid.Parse("11111111-1111-1111-1111-111111111002"),
                CreatedAt = DateTime.UtcNow,
            },
            new Organisation
            {
                Id = Guid.Parse("99999999-9999-9999-9999-999999999005"),
                Name = "NATO",
                Description = "Internationaal liaisonkantoor voor coördinatie met NAVO-partners",
                TypeId = Guid.Parse("22222222-2222-2222-2222-222222222003"),
                CreatedAt = DateTime.UtcNow,
            },
        };
    }

    private static IEnumerable<Service> GetServices()
    {
        return new[]
        {
            new Service
            {
                Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa001"),
                Name = "Radisson Collection Grand Place Brussels",
                Street = "Wolvengrracht",
                Number = "47",
                PostalCode = "1000",
                City = "Brussels",
                CountryId = Guid.Parse("11111111-1111-1111-1111-111111111001"),
                CreatedAt = DateTime.UtcNow,
            },
            new Service
            {
                Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa002"),
                Name = "Hotel Le Plaza Brussels",
                Street = "Adolphe Maxlaan",
                Number = "118",
                PostalCode = "1000",
                City = "Brussels",
                CountryId = Guid.Parse("11111111-1111-1111-1111-111111111001"),
                CreatedAt = DateTime.UtcNow,
            },
            new Service
            {
                Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa003"),
                Name = "Taxisverts",
                Street = "Maliestraat",
                Number = "50",
                PostalCode = "1000",
                City = "Brussels",
                CountryId = Guid.Parse("11111111-1111-1111-1111-111111111001"),
                CreatedAt = DateTime.UtcNow,
            },
            new Service
            {
                Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa004"),
                Name = "Boury",
                Street = "Rumbeeksesteenweg",
                Number = "300",
                PostalCode = "8800",
                City = "Roeselare",
                CountryId = Guid.Parse("11111111-1111-1111-1111-111111111001"),
                CreatedAt = DateTime.UtcNow,
            },
        };
    }

    private static IEnumerable<Department> GetDepartments()
    {
        return new[]
        {
            new Department
            {
                Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb001"),
                Name = "Signals Intelligence Unit",
                Description = "SIGINT en telecominterceptie",
                Street = "Rijnstraat",
                Number = "12",
                PostalCode = "2511",
                City = "Den Haag",
                OrganisationId = Guid.Parse("99999999-9999-9999-9999-999999999004"),
                CreatedAt = DateTime.UtcNow,
            },
            new Department
            {
                Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb002"),
                Name = "London Station - Ops",
                Description = "MI6 veldoperatiedbureau",
                Street = "Vauxhall Bridge Road",
                Number = "85",
                PostalCode = "SW1V 2",
                City = "London",
                OrganisationId = Guid.Parse("99999999-9999-9999-9999-999999999001"),
                CreatedAt = DateTime.UtcNow,
            },
            new Department
            {
                Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb003"),
                Name = "Cyber security",
                Description = "Computer bescherming",
                Street = "Vanier Parkway",
                Number = "1625",
                PostalCode = "K1K 0A0",
                City = "Ottawa",
                OrganisationId = Guid.Parse("99999999-9999-9999-9999-999999999002"),
                CreatedAt = DateTime.UtcNow,
            },
            new Department
            {
                Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb004"),
                Name = "Anti terrorisme",
                Description = "Anti terrorisme afdeling",
                Street = "Rue de Villiers",
                Number = "84",
                PostalCode = "75008",
                City = "Parijs",
                OrganisationId = Guid.Parse("99999999-9999-9999-9999-999999999003"),
                CreatedAt = DateTime.UtcNow,
            },
            new Department
            {
                Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb005"),
                Name = "Science and Technology Organization",
                Description = "Afdeling voor innovatie, advies en wetenschappelijke oplossingen",
                Street = "B.P.",
                Number = "25",
                PostalCode = "F92201",
                City = "Neuilly-sur-Seine",
                OrganisationId = Guid.Parse("99999999-9999-9999-9999-999999999005"),
                CreatedAt = DateTime.UtcNow,
            },
            new Department
            {
                Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb006"),
                Name = "Allied Command Operations",
                Description = "Planning en uitvoeringsbureau militaire operaties",
                Street = "Rue Grande",
                Number = "",
                PostalCode = "7010",
                City = "Casteau",
                OrganisationId = Guid.Parse("99999999-9999-9999-9999-999999999005"),
                CreatedAt = DateTime.UtcNow,
            },
        };
    }

    private static IEnumerable<Person> GetPeople()
    {
        return new[]
        {
            new Person
            {
                Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc01"),
                FirstName = "Niels",
                LastName = "Vannieuwenborgh",
                Email = "Niels.VANNIEUWENBORGH@student.howest.be",
                Mobile = "+32 473 67 35 76",
                Street = "Edward Blaesstraat",
                Number = "17",
                PostalCode = "9050",
                City = "Ledeberg",
                Website = "https://www.instagram.com/shifty_hq/",
                DepartmentId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb005"),
                CountryId = Guid.Parse("11111111-1111-1111-1111-111111111004"),
                ClearanceLevelId = Guid.Parse("33333333-3333-3333-3333-333333333002"),
                RelationsAsPerson1 = [],
                RelationsAsPerson2 = [],
                LicensePlates = [],
                PointsOfContact = [],
                Documents = [],
                CreatedAt = DateTime.UtcNow,
            },
            new Person
            {
                Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc02"),
                FirstName = "Jeffrey",
                LastName = "Cornillie",
                Email = "Jeffrey.CORNILLIE@student.howest.be",
                DepartmentId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb002"),
                CountryId = Guid.Parse("11111111-1111-1111-1111-111111111003"),
                ClearanceLevelId = Guid.Parse("33333333-3333-3333-3333-333333333006"),
                RelationsAsPerson1 = [],
                RelationsAsPerson2 = [],
                LicensePlates = [],
                PointsOfContact = [],
                Documents = [],
                CreatedAt = DateTime.UtcNow,
            },
            new Person
            {
                Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc03"),
                FirstName = "Arne",
                LastName = "Hallez",
                Email = "Arne.HALLEZ@student.howest.be",
                DepartmentId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb001"),
                CountryId = Guid.Parse("11111111-1111-1111-1111-111111111002"),
                ClearanceLevelId = Guid.Parse("33333333-3333-3333-3333-333333333005"),
                RelationsAsPerson1 = [],
                RelationsAsPerson2 = [],
                LicensePlates = [],
                PointsOfContact = [],
                Documents = [],
                CreatedAt = DateTime.UtcNow,
            },
            new Person
            {
                Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc04"),
                FirstName = "Marlies",
                LastName = "Maenhout",
                Email = "Marlies.MAENHOUT@student.howest.be",
                DepartmentId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb003"),
                CountryId = Guid.Parse("11111111-1111-1111-1111-111111111005"),
                ClearanceLevelId = Guid.Parse("33333333-3333-3333-3333-333333333004"),
                RelationsAsPerson1 = [],
                RelationsAsPerson2 = [],
                LicensePlates = [],
                PointsOfContact = [],
                Documents = [],
                CreatedAt = DateTime.UtcNow,
            },
            new Person
            {
                Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc05"),
                FirstName = "Cédric",
                LastName = "Vanwynsberghe",
                Email = "Cedric.VANWYNSBERGHE@student.howest.be",
                DepartmentId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb006"),
                CountryId = Guid.Parse("11111111-1111-1111-1111-111111111001"),
                ClearanceLevelId = Guid.Parse("33333333-3333-3333-3333-333333333003"),
                RelationsAsPerson1 = [],
                RelationsAsPerson2 = [],
                LicensePlates = [],
                PointsOfContact = [],
                Documents = [],
                CreatedAt = DateTime.UtcNow,
            },
            new Person
            {
                Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc06"),
                FirstName = "Jan",
                LastName = "Jansen",
                Email = "jan.jansen@example.com",
                Phone = "+32 50 33 32 68",
                Street = "Rijselstraat",
                Number = "8",
                PostalCode = "8200",
                City = "Brugge",
                Website = "https://howest.be",
                DepartmentId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb005"),
                CountryId = Guid.Parse("11111111-1111-1111-1111-111111111004"),
                ClearanceLevelId = Guid.Parse("33333333-3333-3333-3333-333333333001"),
                RelationsAsPerson1 = [],
                RelationsAsPerson2 = [],
                LicensePlates = [],
                PointsOfContact = [],
                Documents = [],
                CreatedAt = DateTime.UtcNow,
            },
        };
    }

    private static IEnumerable<PointOfContact> GetPointsOfContact()
    {
        return new[]
        {
            new PointOfContact
            {
                Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddd01"),
                Name = "IT Helpdesk",
                EmailAddress = "helpdesk@unicorn.gov",
                Phone = "+32 2 111 22 33",
                Mobile = "+32 470 11 22 33",
                DepartmentId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb005"),
                PersonId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc01"),
                CreatedAt = DateTime.UtcNow,
            },
            new PointOfContact
            {
                Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddd02"),
                Name = "HR Support",
                EmailAddress = "hr@unicorn.corp",
                Phone = "+31 20 111 22 33",
                Mobile = "+31 6 11 22 33 44",
                DepartmentId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb001"),
                CreatedAt = DateTime.UtcNow,
            },
            new PointOfContact
            {
                Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddd03"),
                Name = "Intelligence",
                EmailAddress = "intel@mi6.gov.uk",
                DepartmentId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb002"),
                PersonId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc02"),
                CreatedAt = DateTime.UtcNow,
            },
            new PointOfContact
            {
                Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddd04"),
                Name = "HR Support",
                EmailAddress = "hr@cse.com",
                DepartmentId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb003"),
                CreatedAt = DateTime.UtcNow,
            },
            new PointOfContact
            {
                Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddd05"),
                Name = "HR Support",
                EmailAddress = "hr@dgsi.fr",
                DepartmentId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb004"),
                CreatedAt = DateTime.UtcNow,
            },
            new PointOfContact
            {
                Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddd06"),
                Name = "HR Support",
                EmailAddress = "hr@allied-dep.nato",
                DepartmentId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb006"),
                CreatedAt = DateTime.UtcNow,
            },
        };
    }

    private static IEnumerable<Document> GetDocuments()
    {
        return new[]
        {
            new Document
            {
                Id = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeee01"),
                DocumentUrl =
                    "https://upload.wikimedia.org/wikipedia/commons/9/90/Belgian_Passport_2008_cover.jpg",
                Name = "Passport",
                ContentType =  "image/jpeg",
                Description = "Niels his passport",
                PersonId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc01"),
                TypeId = Guid.Parse("44444444-4444-4444-4444-444444444001"),
                CreatedAt = DateTime.UtcNow,
            },
            new Document
            {
                Id = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeee02"),
                DocumentUrl =
                    "https://m.media-amazon.com/images/I/61GpRdshKCL._AC_UF894,1000_QL80_.jpg",
                Name = "id-card",
                ContentType =  "image/jpeg",
                Description = "Niels his ID card",
                PersonId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc01"),
                TypeId = Guid.Parse("44444444-4444-4444-4444-444444444002"),
                CreatedAt = DateTime.UtcNow,
            },
        };
    }

    private static IEnumerable<History> GetHistories()
    {
        return new[]
        {
            new History
            {
                Id = Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffff01"),
                Title = "Employment at Unicorn Gov",
                Description = "Joined IT department",
                StartDate = new DateTime(2021, 01, 01),
                PersonId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc01"),
                HistoryTypeId = Guid.Parse("55555555-5555-5555-5555-555555555001"),
                CreatedAt = DateTime.UtcNow,
            },
            new History
            {
                Id = Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffff02"),
                Title = "MSC Computer Science",
                Description = "Graduated with honors",
                StartDate = new DateTime(2018, 09, 01),
                EndDate = new DateTime(2020, 06, 30),
                PersonId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc02"),
                HistoryTypeId = Guid.Parse("55555555-5555-5555-5555-555555555002"),
                CreatedAt = DateTime.UtcNow,
            },
            new History
            {
                Id = Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffff03"),
                Title = "First Aid",
                Description = "Training for first aid in offices",
                StartDate = new DateTime(2025, 09, 01),
                EndDate = new DateTime(2025, 09, 30),
                PersonId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc03"),
                HistoryTypeId = Guid.Parse("55555555-5555-5555-5555-555555555003"),
                CreatedAt = DateTime.UtcNow,
            },
        };
    }

    private static IEnumerable<Insight> GetInsights()
    {
        return new[]
        {
            new Insight
            {
                Id = Guid.Parse("10101010-1010-1010-1010-101010101001"),
                Content = "Werk ervaring",
                PersonId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc01"),
                TypeId = Guid.Parse("66666666-6666-6666-6666-666666666001"),
                CreatedAt = DateTime.UtcNow,
            },
            new Insight
            {
                Id = Guid.Parse("10101010-1010-1010-1010-101010101002"),
                Content = "Behaald diploma industrieel ingenieur bouwkunde",
                PersonId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc01"),
                TypeId = Guid.Parse("66666666-6666-6666-6666-666666666002"),
                CreatedAt = DateTime.UtcNow,
            },
            new Insight
            {
                Id = Guid.Parse("10101010-1010-1010-1010-101010101003"),
                Content = "Werk ervaring",
                PersonId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc02"),
                TypeId = Guid.Parse("66666666-6666-6666-6666-666666666001"),
                CreatedAt = DateTime.UtcNow,
            },
            new Insight
            {
                Id = Guid.Parse("10101010-1010-1010-1010-101010101004"),
                Content = "Certificaat van de gevolgde opleiding cybersecurity",
                PersonId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc02"),
                TypeId = Guid.Parse("66666666-6666-6666-6666-666666666003"),
                CreatedAt = DateTime.UtcNow,
            },
        };
    }

    private static IEnumerable<LicensePlate> GetLicensePlates()
    {
        return new[]
        {
            new LicensePlate
            {
                Id = Guid.Parse("12121212-1212-1212-1212-121212121201"),
                Plate = "1-ABC-123",
                CreatedAt = DateTime.UtcNow,
            },
            new LicensePlate
            {
                Id = Guid.Parse("12121212-1212-1212-1212-121212121202"),
                Plate = "2-XYZ-789",
                CreatedAt = DateTime.UtcNow,
            },
            new LicensePlate
            {
                Id = Guid.Parse("12121212-1212-1212-1212-121212121203"),
                Plate = "2-HHA-413",
                CreatedAt = DateTime.UtcNow,
            },
        };
    }

    private static IEnumerable<Relation> GetRelations()
    {
        return new[]
        {
            new Relation
            {
                Id = Guid.Parse("13131313-1313-1313-1313-131313131301"),
                Person1Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc01"),
                Person2Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc02"),
                CreatedAt = DateTime.UtcNow,
            },
            new Relation
            {
                Id = Guid.Parse("13131313-1313-1313-1313-131313131302"),
                Person1Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc01"),
                Person2Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc03"),
                CreatedAt = DateTime.UtcNow,
            },
            new Relation
            {
                Id = Guid.Parse("13131313-1313-1313-1313-131313131303"),
                Person1Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc01"),
                Person2Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc04"),
                CreatedAt = DateTime.UtcNow,
            },
            new Relation
            {
                Id = Guid.Parse("13131313-1313-1313-1313-131313131304"),
                Person1Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc01"),
                Person2Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc05"),
                CreatedAt = DateTime.UtcNow,
            },
            new Relation
            {
                Id = Guid.Parse("13131313-1313-1313-1313-131313131305"),
                Person1Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc02"),
                Person2Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc03"),
                CreatedAt = DateTime.UtcNow,
            },
            new Relation
            {
                Id = Guid.Parse("13131313-1313-1313-1313-131313131306"),
                Person1Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc02"),
                Person2Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc04"),
                CreatedAt = DateTime.UtcNow,
            },
            new Relation
            {
                Id = Guid.Parse("13131313-1313-1313-1313-131313131307"),
                Person1Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc02"),
                Person2Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc05"),
                CreatedAt = DateTime.UtcNow,
            },
            new Relation
            {
                Id = Guid.Parse("13131313-1313-1313-1313-131313131308"),
                Person1Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc03"),
                Person2Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc04"),
                CreatedAt = DateTime.UtcNow,
            },
            new Relation
            {
                Id = Guid.Parse("13131313-1313-1313-1313-131313131309"),
                Person1Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc03"),
                Person2Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc05"),
                CreatedAt = DateTime.UtcNow,
            },
            new Relation
            {
                Id = Guid.Parse("13131313-1313-1313-1313-131313131310"),
                Person1Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc04"),
                Person2Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc05"),
                CreatedAt = DateTime.UtcNow,
            },
        };
    }

    private static IEnumerable<Object> GetAmenitesServices()
    {
        return new[]
        {
            new
            {
                ServicesId = new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa001"),
                AmenitiesId = new Guid("77777777-7777-7777-7777-777777777001"),
            },
            new
            {
                ServicesId = new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa001"),
                AmenitiesId = new Guid("77777777-7777-7777-7777-777777777002"),
            },
            new
            {
                ServicesId = new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa001"),
                AmenitiesId = new Guid("77777777-7777-7777-7777-777777777003"),
            },
            new
            {
                ServicesId = new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa001"),
                AmenitiesId = new Guid("77777777-7777-7777-7777-777777777004"),
            },
            new
            {
                ServicesId = new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa001"),
                AmenitiesId = new Guid("77777777-7777-7777-7777-777777777005"),
            },
            new
            {
                ServicesId = new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa001"),
                AmenitiesId = new Guid("77777777-7777-7777-7777-777777777006"),
            },
            new
            {
                ServicesId = new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa002"),
                AmenitiesId = new Guid("77777777-7777-7777-7777-777777777001"),
            },
            new
            {
                ServicesId = new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa002"),
                AmenitiesId = new Guid("77777777-7777-7777-7777-777777777002"),
            },
            new
            {
                ServicesId = new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa002"),
                AmenitiesId = new Guid("77777777-7777-7777-7777-777777777003"),
            },
            new
            {
                ServicesId = new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa002"),
                AmenitiesId = new Guid("77777777-7777-7777-7777-777777777004"),
            },
            new
            {
                ServicesId = new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa002"),
                AmenitiesId = new Guid("77777777-7777-7777-7777-777777777005"),
            },
            new
            {
                ServicesId = new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa002"),
                AmenitiesId = new Guid("77777777-7777-7777-7777-777777777006"),
            },
            new
            {
                ServicesId = new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa004"),
                AmenitiesId = new Guid("77777777-7777-7777-7777-777777777002"),
            },
            new
            {
                ServicesId = new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa004"),
                AmenitiesId = new Guid("77777777-7777-7777-7777-777777777008"),
            },
        };
    }

    private static IEnumerable<object> GetLicensePlatesPeople()
    {
        return new[]
        {
            new
            {
                LicensePlatesId = new Guid("12121212-1212-1212-1212-121212121201"),
                PeopleId = new Guid("cccccccc-cccc-cccc-cccc-cccccccccc03"),
            },
            new
            {
                LicensePlatesId = new Guid("12121212-1212-1212-1212-121212121202"),
                PeopleId = new Guid("cccccccc-cccc-cccc-cccc-cccccccccc06"),
            },
            new
            {
                LicensePlatesId = new Guid("12121212-1212-1212-1212-121212121203"),
                PeopleId = new Guid("cccccccc-cccc-cccc-cccc-cccccccccc01"),
            },
        };
    }

    private static IEnumerable<object> GetDepartementsLicensePlates()
    {
        return new[]
        {
            new
            {
                LicensePlatesId = new Guid("12121212-1212-1212-1212-121212121201"),
                DepartmentsId = new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb005"),
            },
            new
            {
                LicensePlatesId = new Guid("12121212-1212-1212-1212-121212121202"),
                DepartmentsId = new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb001"),
            },
            new
            {
                LicensePlatesId = new Guid("12121212-1212-1212-1212-121212121203"),
                DepartmentsId = new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb005"),
            },
        };
    }

    private static IEnumerable<object> GetPersonPosition()
    {
        return new[]
        {
            new
            {
                PeopleId = new Guid("cccccccc-cccc-cccc-cccc-cccccccccc01"),
                PositionsId = new Guid("88888888-8888-8888-8888-888888888003"),
            },
            new
            {
                PeopleId = new Guid("cccccccc-cccc-cccc-cccc-cccccccccc01"),
                PositionsId = new Guid("88888888-8888-8888-8888-888888888004"),
            },
            new
            {
                PeopleId = new Guid("cccccccc-cccc-cccc-cccc-cccccccccc02"),
                PositionsId = new Guid("88888888-8888-8888-8888-888888888002"),
            },
            new
            {
                PeopleId = new Guid("cccccccc-cccc-cccc-cccc-cccccccccc03"),
                PositionsId = new Guid("88888888-8888-8888-8888-888888888001"),
            },
            new
            {
                PeopleId = new Guid("cccccccc-cccc-cccc-cccc-cccccccccc04"),
                PositionsId = new Guid("88888888-8888-8888-8888-888888888004"),
            },
            new
            {
                PeopleId = new Guid("cccccccc-cccc-cccc-cccc-cccccccccc05"),
                PositionsId = new Guid("88888888-8888-8888-8888-888888888004"),
            },
            new
            {
                PeopleId = new Guid("cccccccc-cccc-cccc-cccc-cccccccccc06"),
                PositionsId = new Guid("88888888-8888-8888-8888-888888888004"),
            },
        };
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
}
