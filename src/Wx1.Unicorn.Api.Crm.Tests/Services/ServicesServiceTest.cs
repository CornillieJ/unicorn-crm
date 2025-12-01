using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared;

namespace Wx1.Unicorn.Api.Crm.Tests.Services
{
    public class ServicesServiceTest : IDisposable
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly InsightTypesService _service;
        private readonly List<InsightType> _testInsightTypes;

        public void Dispose()
        {
            _dbContext.Dispose();
        }

        public ServicesServiceTest()
        {
            //Setup inMemory db
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _dbContext = new ApplicationDbContext(options);

            //Setup test data
            _organisationTypes = new List<OrganisationType>
        {
            new()
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Name = "Defensie",
                Description = "Nationaal defensie/leger",
                CreatedAt = DateTime.UtcNow.AddDays(-30),
                UpdatedAt = DateTime.UtcNow.AddDays(-30),
            },
            new()
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Name = "Inlichtingendienst",
                Description = "Inlichtingen- en veiligheidsdienst",
                CreatedAt = DateTime.UtcNow.AddDays(-30),
                UpdatedAt = DateTime.UtcNow.AddDays(-30),
            },
        };

            _countries = new List<Country>
        {
            new()
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                Name = "Belgium",
                Abbreviation = "BE",
                CreatedAt = DateTime.UtcNow.AddDays(-30),
                UpdatedAt = DateTime.UtcNow.AddDays(-30),
            },
            new()
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                Name = "Netherlands",
                Abbreviation = "NL",
                CreatedAt = DateTime.UtcNow.AddDays(-30),
                UpdatedAt = DateTime.UtcNow.AddDays(-30),
            },
        };

            _organisations = new List<Organisation>
        {
            new()
            {
                Id = Guid.Parse("672a4ca5-b2a7-43ef-a97c-df104b185051"),
                Name = "Belgian Defense",
                Description = "Belgian military organization",
                TypeId = _organisationTypes[0].Id,
                CountryId = _countries[0].Id,
                CreatedAt = DateTime.UtcNow.AddDays(-10),
                UpdatedAt = DateTime.UtcNow.AddDays(-10),
            },
            new()
            {
                Id = Guid.Parse("75378667-821d-47ba-80c8-a355aef8cb02"),
                Name = "Dutch Intelligence",
                Description = "Dutch intelligence service",
                TypeId = _organisationTypes[1].Id,
                CountryId = _countries[1].Id,
                CreatedAt = DateTime.UtcNow.AddDays(-10),
                UpdatedAt = DateTime.UtcNow.AddDays(-10),
            },
        };

            //Add test data to inMemory db
            _dbContext.OrganisationTypes.AddRange(_organisationTypes);
            _dbContext.Countries.AddRange(_countries);
            _dbContext.Organisations.AddRange(_organisations);
            _dbContext.SaveChanges();

            //Create service
            var organisationTypesService = new OrganisationTypesService(_dbContext);
            _service = new OrganisationsService(_dbContext, organisationTypesService);
        }


        #region Get All
        [Fact]
        public async Task GetAllAsync_ReturnsAllServices()
        {
            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.True(result.IsSuccess);
            var services = result.Data.ToList();
            Assert.Equal(2, services.Count);
            Assert.Contains(services, o => o.Name == "Belgian Defense");
            Assert.Contains(services, o => o.Name == "Dutch Intelligence");
        }
        #endregion Get All

        #region Get By Id
        [Fact]
        public async Task GetByIdAsync_WithValidId_ReturnsService()
        {
            // Arrange
            var serviceId = _services[0].Id;

            // Act
            var result = await _service.GetByIdAsync(serviceId);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Belgian Defense", result.Data.Name);
        }

        [Fact]
        public async Task GetByIdAsync_WithValidId_IncludesType()
        {
            // Arrange
            var serviceId = _services[0].Id;

            // Act
            var result = await _service.GetByIdAsync(serviceId);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data.Type);
            Assert.Equal(_serviceTypes[0].Id, result.Data.Type.Id);
        }

        [Fact]
        public async Task GetByIdAsync_WithValidId_IncludesCountry()
        {
            // Arrange
            var serviceId = _services[0].Id;

            // Act
            var result = await _service.GetByIdAsync(serviceId);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data.Country);
            Assert.Equal(_countries[0].Id, result.Data.Country.Id);
        }

        [Fact]
        public async Task GetByIdAsync_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            var invalidId = Guid.NewGuid();

            // Act
            var result = await _service.GetByIdAsync(invalidId);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.NotFound, result.ErrorType);
        }
        #endregion Get By Id

        #region Create
        [Fact]
        public async Task CreateNewAsync_WithValidData_CreatesService()
        {
            // Arrange
            var newService = new ServiceCreateRequestModel
            {
                Name = "New Service",
                Description = "A new service",
                TypeId = _serviceTypes[0].Id,
                CountryId = _countries[0].Id,
            };

            // Act
            var result = await _service.CreateNewAsync(newService);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("New Service", result.Data.Name);

            // Verify the service was added to the database
            var serviceInDb = await _dbContext.Services.FirstOrDefaultAsync(o =>
                o.Name == "New Service"
            );
            Assert.NotNull(serviceInDb);
        }

        [Fact]
        public async Task CreateNewAsync_WithValidDataWithoutCountry_CreatesService()
        {
            // Arrange
            var newService = new ServiceCreateRequestModel
            {
                Name = "New Service Without Country",
                Description = "A new service without country",
                TypeId = _serviceTypes[0].Id,
                CountryId = null,
            };

            // Act
            var result = await _service.CreateNewAsync(newService);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("New Service Without Country", result.Data.Name);
            Assert.Null(result.Data.CountryId);
        }

        [Fact]
        public async Task CreateNewAsync_WithDuplicateName_ReturnsConflict()
        {
            // Arrange
            var duplicateService = new ServiceCreateRequestModel
            {
                Name = "Belgian Defense",
                Description = "Duplicate",
                TypeId = _serviceTypes[0].Id,
            };

            // Act
            var result = await _service.CreateNewAsync(duplicateService);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.Conflict, result.ErrorType);
        }

        [Fact]
        public async Task CreateNewAsync_WithInvalidTypeId_ReturnsNotFound()
        {
            // Arrange
            var newService = new ServiceCreateRequestModel
            {
                Name = "New Service",
                Description = "A new service",
                TypeId = Guid.NewGuid(),
            };

            // Act
            var result = await _service.CreateNewAsync(newService);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.NotFound, result.ErrorType);
        }

        [Fact]
        public async Task CreateNewAsync_WithInvalidCountryId_ReturnsNotFound()
        {
            // Arrange
            var newService = new ServiceCreateRequestModel
            {
                Name = "New Service",
                Description = "A new service",
                TypeId = _serviceTypes[0].Id,
                CountryId = Guid.NewGuid(),
            };

            // Act
            var result = await _service.CreateNewAsync(newService);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.NotFound, result.ErrorType);
        }
        #endregion Create

        #region Update
        [Fact]
        public async Task UpdateAsync_WithValidData_UpdatesService()
        {
            // Arrange
            var service = _services[0];
            var updateModel = new ServiceUpdateRequestModel
            {
                Id = service.Id,
                Name = "Updated Service",
                Description = "Updated description",
                TypeId = _serviceTypes[0].Id,
                CountryId = _countries[0].Id,
            };

            // Act
            var result = await _service.UpdateAsync(updateModel);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Updated Service", result.Data.Name);

            // Verify the update in the database
            var updatedService = await _dbContext.Services.FindAsync(service.Id);
            Assert.Equal("Updated Service", updatedService?.Name);
        }

        [Fact]
        public async Task UpdateAsync_WithDuplicateName_ReturnsConflict()
        {
            // Arrange
            var service = _services[0];
            var updateModel = new ServiceUpdateRequestModel
            {
                Id = service.Id,
                Name = "Dutch Intelligence",
                Description = service.Description,
                TypeId = service.TypeId,
                CountryId = service.CountryId,
            };

            // Act
            var result = await _service.UpdateAsync(updateModel);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.Conflict, result.ErrorType);
        }

        [Fact]
        public async Task UpdateAsync_WithNonExistentId_ReturnsNotFoundResult()
        {
            // Arrange
            var nonExistentId = Guid.NewGuid();
            var updateModel = new ServiceUpdateRequestModel
            {
                Id = nonExistentId,
                Name = "New Name",
                Description = "New description",
                TypeId = _serviceTypes[0].Id,
            };

            // Act
            var result = await _service.UpdateAsync(updateModel);
            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.NotFound, result.ErrorType);
        }

        [Fact]
        public async Task UpdateAsync_WithInvalidTypeId_ReturnsNotFound()
        {
            // Arrange
            var service = _services[0];
            var updateModel = new ServiceUpdateRequestModel
            {
                Id = service.Id,
                Name = "Updated Service",
                Description = "Updated description",
                TypeId = Guid.NewGuid(),
            };

            // Act
            var result = await _service.UpdateAsync(updateModel);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.NotFound, result.ErrorType);
        }
        #endregion Update

        #region Delete
        [Fact]
        public async Task DeleteAsync_WithValidId_DeletesService()
        {
            // Arrange
            var service = _services[0];
            var serviceId = service.Id;

            // Act
            var result = await _service.DeleteAsync(serviceId);

            // Assert
            Assert.True(result.IsSuccess);

            // Verify the service was removed from the database
            var deletedService = await _dbContext.Services.FindAsync(serviceId);
            Assert.Null(deletedService);
        }

        [Fact]
        public async Task DeleteAsync_WithNonExistentId_ReturnsNotFound()
        {
            // Arrange
            var nonExistentId = Guid.NewGuid();

            // Act
            var result = await _service.DeleteAsync(nonExistentId);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.NotFound, result.ErrorType);
        }
        #endregion Delete

        #region Get By Service Type Id
        [Fact]
        public async Task GetServicesByServiceTypeIdAsync_WithValidTypeId_ReturnsServices()
        {
            // Arrange
            var serviceTypeId = _serviceTypes[0].Id;

            // Act
            var result = await _service.GetServicesByServiceTypeIdAsync(serviceTypeId);

            // Assert
            Assert.True(result.IsSuccess);
            var services = result.Data.ToList();
            Assert.Single(services);
            Assert.Contains(services, o => o.Name == "Belgian Defense");
        }

        [Fact]
        public async Task GetServicesByServiceTypeIdAsync_WithInvalidTypeId_ReturnsNotFound()
        {
            // Arrange
            var invalidTypeId = Guid.NewGuid();

            // Act
            var result = await _service.GetServicesByServiceTypeIdAsync(invalidTypeId);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.NotFound, result.ErrorType);
        }
        #endregion Get By Service Type Id


    }
}
