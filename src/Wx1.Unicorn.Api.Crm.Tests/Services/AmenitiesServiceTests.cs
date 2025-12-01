using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared;

namespace Wx1.Unicorn.Api.Crm.Tests.Services
{
    public class AmenitiesServiceTests
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IAmenitiesService _service;
        private readonly List<Service> _services;
        private readonly List<Amenity> _amenities;

        public AmenitiesServiceTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _dbContext = new ApplicationDbContext(options);
            _service = new AmenitiesService(_dbContext);

            // Setup test data
            Country belgie = new Country()
            {
                Id = Guid.NewGuid(),
                Name = "België",
                Abbreviation = "BE",
            };

            _services =
            [
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Hotel",
                    Street = "Straat",
                    Number = "1",
                    PostalCode = "9000",
                    City = "Gent",
                    CountryId = belgie.Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Restaurant",
                    Street = "Straat",
                    Number = "2",
                    PostalCode = "9000",
                    City = "Gent",
                    CountryId = belgie.Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
            ];

            _amenities =
            [
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Wellness",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                    Services = new List<Service> { _services[0] },
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Roomservice",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                    Services = new List<Service> { _services[0] },
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Private dining room",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                    Services = new List<Service> { _services[0], _services[1] },
                },
            ];

            _dbContext.Services.AddRange(_services);
            _dbContext.Amenities.AddRange(_amenities);
            _dbContext.SaveChanges();
        }

        #region GetAll
        [Fact]
        public async Task GetAllAsync_ReturnsAllAmenities()
        {
            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.True(result.IsSuccess);
            var amenities = result.Data.ToList();
            Assert.Equal(3, amenities.Count);
            Assert.Contains(amenities, h => h.Id == _amenities[0].Id);
            Assert.Contains(amenities, h => h.Id == _amenities[1].Id);
            Assert.Contains(amenities, h => h.Id == _amenities[2].Id);
        }
        #endregion

        #region GetById
        [Fact]
        public async Task GetByIdAsync_WithValidId_ReturnsAmenity()
        {
            // Arrange
            var amenityId = _amenities[0].Id;

            // Act
            var result = await _service.GetByIdAsync(amenityId);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(_amenities[0].Name, result.Data.Name);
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
        #endregion

        #region CreateNew
        [Fact]
        public async Task CreateNewAsync_WithValidData_CreatesAmenity()
        {
            // Arrange
            var newAmenity = new AmenityCreateRequestModel
            {
                Name = "amenity_new",
                ServiceIds = new List<Guid>(),
            };

            // Act
            var result = await _service.CreateNewAsync(newAmenity);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("amenity_new", result.Data.Name);

            // Verify in database
            var amenityInDb = await _dbContext.Amenities.FindAsync(result.Data.Id);
            Assert.NotNull(amenityInDb);
            Assert.Equal("amenity_new", amenityInDb.Name);
        }
        #endregion

        #region Update
        [Fact]
        public async Task UpdateAsync_WithValidData_UpdatesAmenity()
        {
            // Arrange
            var amenityToUpdate = _amenities[2];
            List<Guid> serviceIds = new List<Guid>();
            foreach (var service in amenityToUpdate.Services)
            {
                serviceIds.Add(service.Id);
            }
            var updateModel = new AmenityUpdateRequestModel
            {
                Id = amenityToUpdate.Id,
                Name = "updated_amenity",
                ServiceIds = serviceIds,
            };

            // Act
            var result = await _service.UpdateAsync(updateModel);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("updated_amenity", result.Data.Name);

            // Verify in database
            var updatedInDb = await _dbContext.Amenities.FindAsync(amenityToUpdate.Id);
            Assert.Equal("updated_amenity", updatedInDb?.Name);
        }

        [Fact]
        public async Task UpdateAsync_WithNonExistentId_ReturnsNotFound()
        {
            // Arrange
            var updateModel = new AmenityUpdateRequestModel
            {
                Id = Guid.NewGuid(), // Non-existent ID
                Name = "Non-existent_amenity",
                ServiceIds = new List<Guid> { _services[0].Id },
            };

            // Act
            var result = await _service.UpdateAsync(updateModel);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.NotFound, result.ErrorType);
        }
        #endregion

        #region Delete
        [Fact]
        public async Task DeleteAsync_WithValidId_DeletesAmenity()
        {
            // Arrange
            var amenityToDelete = _amenities[0];

            // Act
            var result = await _service.DeleteAsync(amenityToDelete.Id);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.True(result.Data);

            // Verify amenity is deleted
            var deletedAmenity = await _dbContext.Amenities.FindAsync(amenityToDelete.Id);
            Assert.Null(deletedAmenity);
        }

        [Fact]
        public async Task DeleteAsync_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            var invalidId = Guid.NewGuid();

            // Act
            var result = await _service.DeleteAsync(invalidId);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.NotFound, result.ErrorType);
        }
        #endregion

        #region DoesEntityExist
        [Fact]
        public async Task DoesEntityExistAsync_WithExistingId_ReturnsTrue()
        {
            // Arrange
            var existingId = _amenities[0].Id;

            // Act
            var result = await _service.DoesEntityExistAsync(existingId);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.True(result.Data);
        }

        [Fact]
        public async Task DoesEntityExistAsync_WithNonExistingId_ReturnsFalse()
        {
            // Arrange
            var nonExistingId = Guid.NewGuid();

            // Act
            var result = await _service.DoesEntityExistAsync(nonExistingId);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.False(result.Data);
        }

        [Fact]
        public async Task DoesEntityExistAsync_WithNullId_ReturnsFalse()
        {
            // Act
            var result = await _service.DoesEntityExistAsync(null);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.False(result.Data);
        }
        #endregion
    }
}
