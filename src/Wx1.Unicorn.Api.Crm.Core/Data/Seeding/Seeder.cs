using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Crm.Core.Entities;

namespace Wx1.Unicorn.Api.Crm.Core.Data.Seeding;

public static class Seeder
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        #region Get data

        //Example of seeding, build seeding in separate method
        //IEnumerable<ApplicationUser> users = GetUsers();

        IEnumerable<Country> countries = GetCountries();
        IEnumerable<OrganisationType> organisationTypes = GetOrganisationTypes();
        IEnumerable<ClearanceLevel> clearanceLevels = GetClearanceLevels();
        IEnumerable<DocumentType> documentTypes = GetDocumentTypes();
        IEnumerable<HistoryType> historyTypes = GetHistoryTypes();
        IEnumerable<InsightType> insightTypes = GetInsightTypes();
        IEnumerable<Amenity> amenities = GetAmenities();
        IEnumerable<Position> positions = GetPositions();

        IEnumerable<Organisation> organisations = GetOrganisations(organisationTypes, countries);
        IEnumerable<Service> services = GetServices(countries);
        IEnumerable<Department> departments = GetDepartments(organisations);
        IEnumerable<Person> people = GetPeople(departments, countries, clearanceLevels);
        IEnumerable<PointOfContact> pointsOfContact = GetPointsOfContact(departments, people);
        IEnumerable<Document> documents = GetDocuments(people, documentTypes);
        IEnumerable<History> histories = GetHistories(people, historyTypes);
        IEnumerable<Insight> insights = GetInsights(people, insightTypes);
        IEnumerable<LicensePlate> licensePlates = GetLicensePlates();
        IEnumerable<Relation> relations = GetRelations(people);

        IEnumerable<Object> AmenitiesServices = GetAmenitesServices();
        IEnumerable<Object> LicensePlatesPeople = GetLicensePlatesPeople();
        IEnumerable<Object> DepartementsLicensePlates = GetDepartementsLicensePlates();
        IEnumerable<Object> PersonPosition = GetPersonPosition();

        #endregion Get data

        #region hasData methods

        //modelBuilder.Entity<ApplicationUser>().HasData(users);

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


        modelBuilder.Entity(nameof(Amenity) + nameof(Service)).HasData(AmenitiesServices);
        modelBuilder.Entity(nameof(LicensePlate) + nameof(Person)).HasData(LicensePlatesPeople);
        modelBuilder.Entity(nameof(Department) + nameof(LicensePlate)).HasData(DepartementsLicensePlates);
        modelBuilder.Entity(nameof(Person) + nameof(Position)).HasData(PersonPosition);

        #endregion hasData methods
    }

    private static IEnumerable<Country> GetCountries()
    {
        return new[]
        {
            new Country { Id = Guid.Parse("11111111-1111-1111-1111-111111111001"), Name = "België", Abbreviation = "BE" },
            new Country { Id = Guid.Parse("11111111-1111-1111-1111-111111111002"), Name = "Nederland", Abbreviation = "NL" },
            new Country { Id = Guid.Parse("11111111-1111-1111-1111-111111111003"), Name = "Verenigd Koninkrijk", Abbreviation = "VK" },
            new Country { Id = Guid.Parse("11111111-1111-1111-1111-111111111004"), Name = "Frankrijk", Abbreviation = "FR" },
            new Country { Id = Guid.Parse("11111111-1111-1111-1111-111111111005"), Name = "Canada", Abbreviation = "CA" },
        };
    }

    private static IEnumerable<OrganisationType> GetOrganisationTypes()
    {
        return new[]
        {
            new OrganisationType { Id = Guid.Parse("22222222-2222-2222-2222-222222222001"), Name = "Defensie", Description = "Nationaal defensie/leger" },
            new OrganisationType { Id = Guid.Parse("22222222-2222-2222-2222-222222222002"), Name = "Inlichtingendienst", Description = "Inlichtingen- en veiligheidsdienst" },
            new OrganisationType { Id = Guid.Parse("22222222-2222-2222-2222-222222222003"), Name = "Internationale partner", Description = "Buitenlandse partnerorganisatie" },
            new OrganisationType { Id = Guid.Parse("22222222-2222-2222-2222-222222222004"), Name = "Dienstverlener", Description = "Externe leverancier of contractant" },
        };
    }

    private static IEnumerable<ClearanceLevel> GetClearanceLevels()
    {
        return new[]
        {
            new ClearanceLevel { Id = Guid.Parse("33333333-3333-3333-3333-333333333001"), Name = "Publiek" },
            new ClearanceLevel { Id = Guid.Parse("33333333-3333-3333-3333-333333333002"), Name = "Gevoelig - niet geclassificeerd" },
            new ClearanceLevel { Id = Guid.Parse("33333333-3333-3333-3333-333333333003"), Name = "Vertrouwelijk" },
            new ClearanceLevel { Id = Guid.Parse("33333333-3333-3333-3333-333333333004"), Name = "Geheim" },
            new ClearanceLevel { Id = Guid.Parse("33333333-3333-3333-3333-333333333005"), Name = "Zeer geheim" },
            new ClearanceLevel { Id = Guid.Parse("33333333-3333-3333-3333-333333333006"), Name = "Zeer geheim - Codewoord" },
        };
    }

    private static IEnumerable<DocumentType> GetDocumentTypes()
    {
        return new[]
        {
            new DocumentType { Id = Guid.Parse("44444444-4444-4444-4444-444444444001"), Name = "Passport", Description = "Passport" },
            new DocumentType { Id = Guid.Parse("44444444-4444-4444-4444-444444444002"), Name = "Identiteitskaart", Description = "Identiteitskaart" },
            new DocumentType { Id = Guid.Parse("44444444-4444-4444-4444-444444444003"), Name = "Rijbewijs", Description = "Rijbewijs" },
            new DocumentType { Id = Guid.Parse("44444444-4444-4444-4444-444444444004"), Name = "Certificaat van veiligheidsmachtiging", Description = "Bewijs van veiligheidsmachtiging" },
            new DocumentType { Id = Guid.Parse("44444444-4444-4444-4444-444444444005"), Name = "Werknemers contract", Description = "Contract" },
        };
    }

    private static IEnumerable<HistoryType> GetHistoryTypes()
    {
        return new[]
        {
            new HistoryType { Id = Guid.Parse("55555555-5555-5555-5555-555555555001"), Name = "Cirriculum vitae", Description = "overzicht van vorige werkervaringen" },
            new HistoryType { Id = Guid.Parse("55555555-5555-5555-5555-555555555002"), Name = "Diploma", Description = "Diploma van de gevolgde opleiding" },
            new HistoryType { Id = Guid.Parse("55555555-5555-5555-5555-555555555003"), Name = "Training", Description = "Bewijs van de gevolgde training" },
        };
    }

    private static IEnumerable<InsightType> GetInsightTypes()
    {
        return new[]
        {
            new InsightType { Id = Guid.Parse("66666666-6666-6666-6666-666666666001"), Name = "Notitie", Description = "Algemene notitie" },
            new InsightType { Id = Guid.Parse("66666666-6666-6666-6666-666666666002"), Name = "Risico", Description = "Risico gerelateerde informatie" },
            new InsightType { Id = Guid.Parse("66666666-6666-6666-6666-666666666003"), Name = "Voorkeur", Description = "Voorkeuren" },
            new InsightType { Id = Guid.Parse("66666666-6666-6666-6666-666666666004"), Name = "Allergie", Description = "Allergieën" },
        };
    }

    private static IEnumerable<Amenity> GetAmenities()
    {
        return new[]
        {
            new Amenity { Id = Guid.Parse("77777777-7777-7777-7777-777777777001"), Name = "Wi-Fi" },
            new Amenity { Id = Guid.Parse("77777777-7777-7777-7777-777777777002"), Name = "Parking" },
            new Amenity { Id = Guid.Parse("77777777-7777-7777-7777-777777777003"), Name = "Ontbijt" },
            new Amenity { Id = Guid.Parse("77777777-7777-7777-7777-777777777004"), Name = "Restaurant" },
            new Amenity { Id = Guid.Parse("77777777-7777-7777-7777-777777777005"), Name = "Gym" },
            new Amenity { Id = Guid.Parse("77777777-7777-7777-7777-777777777006"), Name = "Bar" },
            new Amenity { Id = Guid.Parse("77777777-7777-7777-7777-777777777008"), Name = "Airco" },
        };
    }

    private static IEnumerable<Position> GetPositions()
    {
        return new[]
        {
            new Position { Id = Guid.Parse("88888888-8888-8888-8888-888888888001"), Title = "Analist" },
            new Position { Id = Guid.Parse("88888888-8888-8888-8888-888888888002"), Title = "Voorzitter" },
            new Position { Id = Guid.Parse("88888888-8888-8888-8888-888888888003"), Title = "Notulist" },
            new Position { Id = Guid.Parse("88888888-8888-8888-8888-888888888004"), Title = "Deelnemer" },
        };
    }

    private static IEnumerable<Organisation> GetOrganisations(IEnumerable<OrganisationType> organisationTypes, IEnumerable<Country> countries)
    {
        Guid defenseTypeId = organisationTypes.First().Id;
        Guid intelligenceTypeId = organisationTypes.Skip(1).First().Id;
        Guid internationalPartnerTypeId = organisationTypes.Skip(2).First().Id;
        Guid nlId = countries.Skip(1).First().Id;
        Guid vkId = countries.Skip(2).First().Id;
        Guid frId = countries.Skip(3).First().Id;
        Guid caId = countries.Skip(4).First().Id;

        return new[]
        {
            new Organisation
            {
                Id = Guid.Parse("99999999-9999-9999-9999-999999999001"),
                Name = "MI6",
                Description = "Britse buitenlandse inlichtingendienst",
                TypeId = intelligenceTypeId,
                CountryId = vkId,
            },
            new Organisation
            {
                Id = Guid.Parse("99999999-9999-9999-9999-999999999002"),
                Name = "CSE",
                Description = "Canadese signals intelligence en cyber-defensie",
                TypeId = intelligenceTypeId,
                CountryId = caId,
            },
            new Organisation
            {
                Id = Guid.Parse("99999999-9999-9999-9999-999999999003"),
                Name = "DGSI",
                Description = "Franse binnenlandse veiligheidsdienst",
                TypeId = defenseTypeId,
                CountryId = frId,
            },
            new Organisation
            {
                Id = Guid.Parse("99999999-9999-9999-9999-999999999004"),
                Name = "MIVD",
                Description = "Nederlandse militaire inlichtingen- en veiligheidsdienst",
                TypeId = intelligenceTypeId,
                CountryId = nlId,
            },
            new Organisation
            {
                Id = Guid.Parse("99999999-9999-9999-9999-999999999005"),
                Name = "NATO",
                Description = "Internationaal liaisonkantoor voor coördinatie met NAVO-partners",
                TypeId = internationalPartnerTypeId,
            },
        };
    }

    private static IEnumerable<Service> GetServices(IEnumerable<Country> countries)
    {
        Guid beId = countries.First().Id;
        Guid nlId = countries.Skip(1).First().Id;
        Guid vkId = countries.Skip(2).First().Id;
        Guid frId = countries.Skip(3).First().Id;
        Guid caId = countries.Skip(4).First().Id;

        return new[]
        {
            new Service { Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa001"), Name = "Radisson Collection Grand Place Brussels", Street="Wolvengrracht", Number="47", PostalCode="1000", City="Brussels", CountryId = beId },
            new Service { Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa002"), Name = "Hotel Le Plaza Brussels", Street="Adolphe Maxlaan", Number="118", PostalCode="1000", City="Brussels", CountryId = beId },
            new Service { Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa003"), Name = "Taxisverts", Street="Maliestraat", Number="50", PostalCode="1000", City="Brussels", CountryId = beId },
            new Service { Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa004"), Name = "Boury", Street="Rumbeeksesteenweg", Number="300", PostalCode="8800", City="Roeselare", CountryId = beId },
        };
    }

    private static IEnumerable<Department> GetDepartments(IEnumerable<Organisation> organisations)
    {
        Guid mi6Orginasation = organisations.First().Id;
        Guid cseOrginasation = organisations.Skip(1).First().Id;
        Guid dgsiOrginasation = organisations.Skip(2).First().Id;
        Guid mivdOrginasation = organisations.Skip(3).First().Id;
        Guid natoOrginasation = organisations.Skip(4).First().Id;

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
                OrganisationId = mivdOrginasation,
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
                OrganisationId = mi6Orginasation,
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
                OrganisationId = cseOrginasation,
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
                OrganisationId = dgsiOrginasation,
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
                OrganisationId = natoOrginasation,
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
                OrganisationId = natoOrginasation,
            },
        };
    }

    private static IEnumerable<Person> GetPeople(IEnumerable<Department> departments, IEnumerable<Country> countries, IEnumerable<ClearanceLevel> clearanceLevels)
    {
        Guid sigintDepartement = departments.First().Id;
        Guid mi6Departemnet = departments.Skip(1).First().Id;
        Guid cyberSecurityDepartemnet = departments.Skip(2).First().Id;
        Guid antiTerrorismeDepartemnet = departments.Skip(3).First().Id;
        Guid scienceDepartemnet = departments.Skip(4).First().Id;
        Guid alliedDepartemnet = departments.Skip(5).First().Id;
        Guid beId = countries.First().Id;
        Guid nlId = countries.Skip(1).First().Id;
        Guid vkId = countries.Skip(2).First().Id;
        Guid frId = countries.Skip(3).First().Id;
        Guid caId = countries.Skip(4).First().Id;
        Guid publicClearance = clearanceLevels.First().Id;
        Guid sensitive = clearanceLevels.Skip(1).First().Id;
        Guid confidential = clearanceLevels.Skip(2).First().Id;
        Guid secret = clearanceLevels.Skip(3).First().Id;
        Guid topSecret = clearanceLevels.Skip(4).First().Id;
        Guid topSecretPassword = clearanceLevels.Skip(5).First().Id;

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
                DepartmentId = scienceDepartemnet,
                CountryId = frId,
                ClearanceLevelId = sensitive,
            },
            new Person
            {
                Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc02"),
                FirstName = "Jeffrey",
                LastName = "Cornillie",
                Email = "Jeffrey.CORNILLIE@student.howest.be",
                DepartmentId = mi6Departemnet,
                CountryId = vkId,
                ClearanceLevelId = topSecretPassword,
            },
            new Person
            {
                Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc03"),
                FirstName = "Arne",
                LastName = "Hallez",
                Email = "Arne.HALLEZ@student.howest.be",
                DepartmentId = sigintDepartement,
                CountryId = nlId,
                ClearanceLevelId = topSecret,
            },
            new Person
            {
                Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc04"),
                FirstName = "Marlies",
                LastName = "Maenhout",
                Email = "Marlies.MAENHOUT@student.howest.be",
                DepartmentId = cyberSecurityDepartemnet,
                CountryId = caId,
                ClearanceLevelId = secret,
            },
            new Person
            {
                Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccc05"),
                FirstName = "Cédric",
                LastName = "Vanwynsberghe",
                Email = "Cedric.VANWYNSBERGHE@student.howest.be",
                DepartmentId = alliedDepartemnet,
                CountryId = beId,
                ClearanceLevelId = confidential,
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
                DepartmentId = scienceDepartemnet,
                CountryId = frId,
                ClearanceLevelId = publicClearance,
            },
        };
    }

    private static IEnumerable<PointOfContact> GetPointsOfContact(IEnumerable<Department> departments, IEnumerable<Person> people)
    {
        Guid sigintDepartement = departments.First().Id;
        Guid mi6Departemnet = departments.Skip(1).First().Id;
        Guid cyberSecurityDepartemnet = departments.Skip(2).First().Id;
        Guid antiTerrorismeDepartemnet = departments.Skip(3).First().Id;
        Guid scienceDepartemnet = departments.Skip(4).First().Id;
        Guid alliedDepartemnet = departments.Skip(5).First().Id;
        Guid person1 = people.First().Id;
        Guid person2 = people.Skip(1).First().Id;

        return new[]
        {
            new PointOfContact { Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddd01"), Name = "IT Helpdesk", EmailAddress = "helpdesk@unicorn.gov", Phone = "+32 2 111 22 33", Mobile = "+32 470 11 22 33", DepartmentId = scienceDepartemnet, PersonId = person1 },
            new PointOfContact { Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddd02"), Name = "HR Support", EmailAddress = "hr@unicorn.corp", Phone = "+31 20 111 22 33", Mobile = "+31 6 11 22 33 44", DepartmentId = sigintDepartement },
            new PointOfContact { Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddd03"), Name = "Intelligence", EmailAddress = "intel@mi6.gov.uk", DepartmentId = mi6Departemnet, PersonId = person2 },
            new PointOfContact { Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddd04"), Name = "HR Support", EmailAddress = "hr@cse.com", DepartmentId = cyberSecurityDepartemnet },
            new PointOfContact { Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddd05"), Name = "HR Support", EmailAddress = "hr@dgsi.fr", DepartmentId = antiTerrorismeDepartemnet },
            new PointOfContact { Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddd06"), Name = "HR Support", EmailAddress = "hr@allied-dep.nato", DepartmentId = alliedDepartemnet },
        };
    }

    private static IEnumerable<Document> GetDocuments(IEnumerable<Person> people, IEnumerable<DocumentType> documentTypes)
    {
        Guid person1 = people.First().Id;
        Guid passport = documentTypes.First().Id;
        Guid id = documentTypes.Skip(1).First().Id;

        return new[]
        {
            new Document { Id = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeee01"), DocumentUrl = "https://upload.wikimedia.org/wikipedia/commons/9/90/Belgian_Passport_2008_cover.jpg", Description = "Niels his passport", PersonId = person1, TypeId = passport },
            new Document { Id = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeee02"), DocumentUrl = "https://m.media-amazon.com/images/I/61GpRdshKCL._AC_UF894,1000_QL80_.jpg", Description = "Niels his ID card", PersonId = person1, TypeId = id },
        };
    }

    private static IEnumerable<History> GetHistories(IEnumerable<Person> people, IEnumerable<HistoryType> historyTypes)
    {
        Guid person1 = people.First().Id;
        Guid person2 = people.Skip(1).First().Id;
        Guid person3 = people.Skip(2).First().Id;
        Guid emp = historyTypes.First().Id;
        Guid edu = historyTypes.Skip(1).First().Id;
        Guid training = historyTypes.Skip(2).First().Id;

        return new[]
        {
            new History { Id = Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffff01"), Title = "Employment at Unicorn Gov", Description = "Joined IT department", StartDate = new DateTime(2021, 01, 01), PersonId = person1, HistoryTypeId = emp },
            new History { Id = Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffff02"), Title = "MSC Computer Science", Description = "Graduated with honors", StartDate = new DateTime(2018, 09, 01), EndDate = new DateTime(2020, 06, 30), PersonId = person2, HistoryTypeId = edu },
            new History { Id = Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffff02"), Title = "First Aid", Description = "Training for first aid in offices", StartDate = new DateTime(2025, 09, 01), EndDate = new DateTime(2025, 09, 30), PersonId = person3, HistoryTypeId = training },
        };
    }

    private static IEnumerable<Insight> GetInsights(IEnumerable<Person> people, IEnumerable<InsightType> insightTypes)
    {
        Guid p1 = people.First().Id;
        Guid p2 = people.Skip(1).First().Id;
        Guid cv = insightTypes.First().Id;
        Guid degree = insightTypes.Skip(1).First().Id;
        Guid training = insightTypes.Skip(2).First().Id;

        return new[]
        {
            new Insight { Id = Guid.Parse("10101010-1010-1010-1010-101010101001"), Content = "Werk ervaring", PersonId = p1, TypeId = cv },
            new Insight { Id = Guid.Parse("10101010-1010-1010-1010-101010101002"), Content = "Behaald diploma industrieel ingenieur bouwkunde", PersonId = p1, TypeId = degree },
            new Insight { Id = Guid.Parse("10101010-1010-1010-1010-101010101003"), Content = "Werk ervaring", PersonId = p2, TypeId = cv },
            new Insight { Id = Guid.Parse("10101010-1010-1010-1010-101010101004"), Content = "Certificaat van de gevolgde opleiding cybersecurity", PersonId = p2, TypeId = training },
        };
    }

    private static IEnumerable<LicensePlate> GetLicensePlates()
    {
        return new[]
        {
            new LicensePlate { Id = Guid.Parse("12121212-1212-1212-1212-121212121201"), Plate = "1-ABC-123" },
            new LicensePlate { Id = Guid.Parse("12121212-1212-1212-1212-121212121202"), Plate = "2-XYZ-789" },
            new LicensePlate { Id = Guid.Parse("12121212-1212-1212-1212-121212121203"), Plate = "2-HHA-413" },
        };
    }

    private static IEnumerable<Relation> GetRelations(IEnumerable<Person> people)
    {
        Guid person1 = people.First().Id;
        Guid person2 = people.Skip(1).First().Id;
        Guid person3 = people.Skip(2).First().Id;
        Guid person4 = people.Skip(3).First().Id;
        Guid person5 = people.Skip(4).First().Id;
        return new[]
        {
            new Relation { Id = Guid.Parse("13131313-1313-1313-1313-131313131301"), Person1Id = person1, Person2Id = person2 },
            new Relation { Id = Guid.Parse("13131313-1313-1313-1313-131313131302"), Person1Id = person1, Person2Id = person3 },
            new Relation { Id = Guid.Parse("13131313-1313-1313-1313-131313131303"), Person1Id = person1, Person2Id = person4 },
            new Relation { Id = Guid.Parse("13131313-1313-1313-1313-131313131304"), Person1Id = person1, Person2Id = person5 },
            new Relation { Id = Guid.Parse("13131313-1313-1313-1313-131313131305"), Person1Id = person2, Person2Id = person3 },
            new Relation { Id = Guid.Parse("13131313-1313-1313-1313-131313131306"), Person1Id = person2, Person2Id = person4 },
            new Relation { Id = Guid.Parse("13131313-1313-1313-1313-131313131307"), Person1Id = person2, Person2Id = person5 },
            new Relation { Id = Guid.Parse("13131313-1313-1313-1313-131313131308"), Person1Id = person3, Person2Id = person4 },
            new Relation { Id = Guid.Parse("13131313-1313-1313-1313-131313131309"), Person1Id = person3, Person2Id = person5 },
            new Relation { Id = Guid.Parse("13131313-1313-1313-1313-131313131310"), Person1Id = person4, Person2Id = person5 },
        };
    }

    private static IEnumerable<Object> GetAmenitesServices()
    {
        return new[]
        {
            new {AmenitiesId = new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa001"), ServicesId = new Guid("77777777-7777-7777-7777-777777777001")},
            new {AmenitiesId = new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa001"), ServicesId = new Guid("77777777-7777-7777-7777-777777777002")},
            new {AmenitiesId = new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa001"), ServicesId = new Guid("77777777-7777-7777-7777-777777777003")},
            new {AmenitiesId = new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa001"), ServicesId = new Guid("77777777-7777-7777-7777-777777777004")},
            new {AmenitiesId = new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa001"), ServicesId = new Guid("77777777-7777-7777-7777-777777777005")},
            new {AmenitiesId = new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa001"), ServicesId = new Guid("77777777-7777-7777-7777-777777777006")},
            new {AmenitiesId = new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa002"), ServicesId = new Guid("77777777-7777-7777-7777-777777777001")},
            new {AmenitiesId = new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa002"), ServicesId = new Guid("77777777-7777-7777-7777-777777777002")},
            new {AmenitiesId = new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa002"), ServicesId = new Guid("77777777-7777-7777-7777-777777777003")},
            new {AmenitiesId = new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa002"), ServicesId = new Guid("77777777-7777-7777-7777-777777777004")},
            new {AmenitiesId = new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa002"), ServicesId = new Guid("77777777-7777-7777-7777-777777777005")},
            new {AmenitiesId = new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa002"), ServicesId = new Guid("77777777-7777-7777-7777-777777777006")},
            new {AmenitiesId = new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa004"), ServicesId = new Guid("77777777-7777-7777-7777-777777777002")},
            new {AmenitiesId = new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa004"), ServicesId = new Guid("77777777-7777-7777-7777-777777777008")},
        };
    }

    private static IEnumerable<object> GetLicensePlatesPeople()
    {
        return new[]
        {
            new{LicensePlatesId = new Guid("12121212-1212-1212-1212-121212121201"), PeopleId = new Guid("cccccccc-cccc-cccc-cccc-cccccccccc03")},
            new{LicensePlatesId = new Guid("12121212-1212-1212-1212-121212121202"), PeopleId = new Guid("cccccccc-cccc-cccc-cccc-cccccccccc06")},
            new{LicensePlatesId = new Guid("12121212-1212-1212-1212-121212121203"), PeopleId = new Guid("cccccccc-cccc-cccc-cccc-cccccccccc01")},
        };
    }

    private static IEnumerable<object> GetDepartementsLicensePlates()
    {
        return new[]
        {
            new{LicensePlatesId = new Guid("12121212-1212-1212-1212-121212121201"), DepartmentsId = new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb005")},
            new{LicensePlatesId = new Guid("12121212-1212-1212-1212-121212121202"), DepartmentsId = new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb001")},
            new{LicensePlatesId = new Guid("12121212-1212-1212-1212-121212121203"), DepartmentsId = new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbb005")},
        };
    }

    private static IEnumerable<object> GetPersonPosition()
    {
        return new[]
        {
            new {PeopleId = new Guid("cccccccc-cccc-cccc-cccc-cccccccccc01"), PositionsId = new Guid("88888888-8888-8888-8888-888888888003")},
            new {PeopleId = new Guid("cccccccc-cccc-cccc-cccc-cccccccccc01"), PositionsId = new Guid("88888888-8888-8888-8888-888888888004")},
            new {PeopleId = new Guid("cccccccc-cccc-cccc-cccc-cccccccccc02"), PositionsId = new Guid("88888888-8888-8888-8888-888888888002")},
            new {PeopleId = new Guid("cccccccc-cccc-cccc-cccc-cccccccccc03"), PositionsId = new Guid("88888888-8888-8888-8888-888888888001")},
            new {PeopleId = new Guid("cccccccc-cccc-cccc-cccc-cccccccccc04"), PositionsId = new Guid("88888888-8888-8888-8888-888888888004")},
            new {PeopleId = new Guid("cccccccc-cccc-cccc-cccc-cccccccccc05"), PositionsId = new Guid("88888888-8888-8888-8888-888888888004")},
            new {PeopleId = new Guid("cccccccc-cccc-cccc-cccc-cccccccccc06"), PositionsId = new Guid("88888888-8888-8888-8888-888888888004")},
        };
    }

    //private static IEnumerable<ApplicationUser> GetUsers()
    //{
    //    ApplicationUser[] users =
    //    [
    //        new ApplicationUser
    //        {
    //            Id = "00000000-0000-0000-0000-000000000001",
    //            Email = "admin@howest.be",
    //            UserName = "admin",
    //            EmailConfirmed = true,
    //            SecurityStamp = "MQJ6FFIGKZG6HDXPLT2ZKZ7RY9AK1LMN",
    //            ConcurrencyStamp = "6c42ag5f-4df6-4e9e-afd5-98884a8b7c4d",
    //        },
    //    ];
    //    PasswordHasher<ApplicationUser> hasher = new PasswordHasher<ApplicationUser>();
    //    string hash1 = hasher.HashPassword(users[0], "Test123?");
    //    users[0].PasswordHash = hash1;
    //    return users;
    //}
}
