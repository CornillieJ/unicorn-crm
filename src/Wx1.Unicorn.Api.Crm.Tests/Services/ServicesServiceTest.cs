using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared;

namespace Wx1.Unicorn.Api.Crm.Tests.Services
{
    public class ServicesServiceTest : IDisposable
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ServicesService _serviceService;
        private readonly List<Service> _services;
        private readonly List<Country> _countries;
        private readonly List<Amenity> _amenities;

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
            _services = new List<Service>
            {
                new Service
                {
                    Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa001"),
                    Name = "Radisson Collection Grand Place Brussels",
                    Street = "Wolvengrracht",
                    Number = "47",
                    PostalCode = "1000",
                    City = "Brussels",
                    CountryId = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
                new Service
                {
                    Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa002"),
                    Name = "Hotel Le Plaza Brussels",
                    Street = "Adolphe Maxlaan",
                    Number = "118",
                    PostalCode = "1000",
                    City = "Brussels",
                    CountryId = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
                new Service
                {
                    Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaa003"),
                    Name = "Taxisverts",
                    Street = "Maliestraat",
                    Number = "50",
                    PostalCode = "1000",
                    City = "Brussels",
                    CountryId = Guid.Parse("33333333-3333-3333-3333-333333333333"),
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

            _amenities = new List<Amenity>
            {
                new()
                {
                    Id = Guid.Parse("55555555-5555-5555-5555-555555555555"),
                    Name = "Free WiFi",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
                new()
                {
                    Id = Guid.Parse("66666666-6666-6666-6666-666666666666"),
                    Name = "Swimming Pool",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
            };

            //Add test data to inMemory db
            _dbContext.Services.AddRange(_services);
            _dbContext.Countries.AddRange(_countries);
            _dbContext.Amenities.AddRange(_amenities);
            _dbContext.SaveChanges();

            //Create service
            _serviceService = new ServicesService(_dbContext);
        }

        #region Get All
        [Fact]
        public async Task GetAllAsync_ReturnsAllServices()
        {
            // Act
            var result = await _serviceService.GetAllAsync();

            // Assert
            Assert.True(result.IsSuccess);
            var services = result.Data.ToList();
            Assert.Equal(3, services.Count);
            Assert.Contains(services, o => o.Name == "Radisson Collection Grand Place Brussels");
            Assert.Contains(services, o => o.Name == "Hotel Le Plaza Brussels");
            Assert.Contains(services, o => o.Name == "Taxisverts");
        }
        #endregion Get All

        #region Get By Id
        [Fact]
        public async Task GetByIdAsync_WithValidId_ReturnsService()
        {
            // Arrange
            var serviceId = _services[2].Id;

            // Act
            var result = await _serviceService.GetByIdAsync(serviceId);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Taxisverts", result.Data.Name);
        }

        [Fact]
        public async Task GetByIdAsync_WithValidId_IncludesCountry()
        {
            // Arrange
            var serviceId = _services[0].Id;

            // Act
            var result = await _serviceService.GetByIdAsync(serviceId);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data.Country);
            Assert.Equal(_countries[1].Id, result.Data.Country.Id);
        }

        [Fact]
        public async Task GetByIdAsync_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            var invalidId = Guid.NewGuid();

            // Act
            var result = await _serviceService.GetByIdAsync(invalidId);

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
                Street = "new street",
                Number = "1",
                PostalCode = "8000",
                City = "new city",
                CountryId = _countries[0].Id,
                AmenitiesIds = new List<Guid>
                {
                    _amenities[0].Id, /*, _amenities[1].Id*/
                },
            };

            // Act
            var result = await _serviceService.CreateNewAsync(newService);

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
        public async Task CreateNewAsync_WithDuplicateNameAndAddress_ReturnsConflict()
        {
            // Arrange
            var duplicateService = new ServiceCreateRequestModel
            {
                Name = "Taxisverts",
                Street = "Maliestraat",
                Number = "50",
                PostalCode = "8000",
                City = "new city",
                CountryId = _countries[0].Id,
            };

            // Act
            var result = await _serviceService.CreateNewAsync(duplicateService);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.Conflict, result.ErrorType);
        }

        [Fact]
        public async Task CreateNewAsync_WithDuplicateNameButDifferentAddress_CreatesService()
        {
            // Arrange
            var duplicateService = new ServiceCreateRequestModel
            {
                Name = "Taxisverts",
                Street = "Andere straat",
                Number = "10",
                PostalCode = "8000",
                City = "new city",
                CountryId = _countries[0].Id,
            };

            // Act
            var result = await _serviceService.CreateNewAsync(duplicateService);

            // Assert
            Assert.True(result.IsSuccess);

            // Verify the service was added to the database
            var serviceInDb = await _dbContext.Services.FirstOrDefaultAsync(o =>
                o.Name == "Taxisverts"
            );
            Assert.NotNull(serviceInDb);
        }

        [Fact]
        public async Task CreateNewAsync_WithDifferentNameButDuplicateAddress_CreatesService()
        {
            // Arrange
            var duplicateService = new ServiceCreateRequestModel
            {
                Name = "Andere naam zelfde adres",
                Street = "Maliestraat",
                Number = "50",
                PostalCode = "8000",
                City = "new city",
                CountryId = _countries[0].Id,
            };

            // Act
            var result = await _serviceService.CreateNewAsync(duplicateService);

            // Assert
            Assert.True(result.IsSuccess);

            // Verify the service was added to the database
            var serviceInDb = await _dbContext.Services.FirstOrDefaultAsync(o =>
                o.Name == "Andere naam zelfde adres"
            );
            Assert.NotNull(serviceInDb);
        }

        [Fact]
        public async Task CreateNewAsync_WithInvalidCountryId_ReturnsNotFound()
        {
            // Arrange
            var newService = new ServiceCreateRequestModel
            {
                Name = "New Service",
                Street = "new street",
                Number = "1",
                PostalCode = "8000",
                City = "new city",
                CountryId = Guid.NewGuid(),
            };

            // Act
            var result = await _serviceService.CreateNewAsync(newService);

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
                Street = "new street",
                Number = "1",
                PostalCode = "8000",
                City = "new city",
                CountryId = _countries[0].Id,
                AmenitiesIds = new List<Guid> { _amenities[0].Id, _amenities[1].Id },
            };

            // Act
            var result = await _serviceService.UpdateAsync(updateModel);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Updated Service", result.Data.Name);

            // Verify the update in the database
            var updatedService = await _dbContext.Services.FindAsync(service.Id);
            Assert.Equal("Updated Service", updatedService?.Name);
        }

        [Fact]
        public async Task UpdateAsync_WithDuplicateNameAndAddress_ReturnsConflict()
        {
            // Arrange
            var service = _services[0];
            var updateModel = new ServiceUpdateRequestModel
            {
                Id = service.Id,
                Name = "Taxisverts",
                Street = "Maliestraat",
                Number = "50",
                PostalCode = "8000",
                City = "new city",
                CountryId = service.CountryId,
            };

            // Act
            var result = await _serviceService.UpdateAsync(updateModel);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.Conflict, result.ErrorType);
        }

        [Fact]
        public async Task UpdateAsync_WithDuplicateNameButDifferentAddress_UpdatesService()
        {
            // Arrange
            var service = _services[0];
            var updateModel = new ServiceUpdateRequestModel
            {
                Id = service.Id,
                Name = "Taxisverts",
                Street = "ander adres",
                Number = "10",
                PostalCode = "8000",
                City = "new city",
                CountryId = service.CountryId,
            };

            // Act
            var result = await _serviceService.UpdateAsync(updateModel);

            // Assert
            Assert.True(result.IsSuccess);

            // Verify the update in the database
            var updatedService = await _dbContext.Services.FindAsync(service.Id);
            Assert.Equal("Taxisverts", updatedService?.Name);
        }

        [Fact]
        public async Task UpdateAsync_WithDifferentNameButDuplicateAddress_UpdatesService()
        {
            // Arrange
            var service = _services[0];
            var updateModel = new ServiceUpdateRequestModel
            {
                Id = service.Id,
                Name = "Andere naam",
                Street = "Maliestraat",
                Number = "50",
                PostalCode = "8000",
                City = "new city",
                CountryId = service.CountryId,
            };

            // Act
            var result = await _serviceService.UpdateAsync(updateModel);

            // Assert
            Assert.True(result.IsSuccess);

            // Verify the update in the database
            var updatedService = await _dbContext.Services.FindAsync(service.Id);
            Assert.Equal("Andere naam", updatedService?.Name);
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
                Street = "new street",
                Number = "1",
                PostalCode = "8000",
                City = "new city",
                CountryId = _countries[0].Id,
            };

            // Act
            var result = await _serviceService.UpdateAsync(updateModel);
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
            var result = await _serviceService.DeleteAsync(serviceId);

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
            var result = await _serviceService.DeleteAsync(nonExistentId);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.NotFound, result.ErrorType);
        }
        #endregion Delete
    }
}
