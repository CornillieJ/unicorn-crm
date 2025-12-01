using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared;

namespace Wx1.Unicorn.Api.Crm.Tests.Services
{
    public class PointsOfContactServiceTests
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IPointsOfContactService _service;
        private readonly List<PointOfContact> _poc;
        private readonly List<Person> _people;
        private readonly List<Department> _departments;

        public PointsOfContactServiceTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _dbContext = new ApplicationDbContext(options);
            _service = new PointsOfContactService(_dbContext);

            // Setup test data
            OrganisationType organisationType = new()
            {
                Id = Guid.NewGuid(),
                Name = "Nationaal",
                Description = "Nationale organisatie"
            };
            Country belgie = new Country()
            {
                Id = Guid.NewGuid(),
                Name = "België",
                Abbreviation = "BE",
            };
            Organisation organisation =            
                new()
                {
                    Name = "Stad Gent",
                    Description = "Stadsdiensten van Gent",
                    TypeId = organisationType.Id,
                    CountryId = belgie.Id
                };

            _departments =
            [
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Financiën",
                    Description = "Fiscale en boekhoudkundige vragen",
                    Street = "Straat",
                    Number = "1",
                    PostalCode = "9000",
                    City = "Gent",
                    OrganisationId = organisation.Id,
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Juridisch",
                    Description = "Juridische vragen en problemen",
                    Street = "Straat",
                    Number = "1",
                    PostalCode = "9000",
                    City = "Gent",
                    OrganisationId = organisation.Id,
                },
            ];

            Person person1 = new()
            {
                FirstName = "Eerste",
                LastName = "Persoon",
                Email = "eerstepersoon@gmail.com",
                Phone = "093334455",
                Mobile = "0477889900",
                Street = "",
                Number = "",
                PostalCode = "",
                City = "",
                Website = "",
                DepartmentId = _departments[0].Id,
                CountryId = belgie.Id,
                ClearanceLevelId = null
            };

            _people = new List<Person> { person1 };

            _poc =
            [
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "poc1",
                    EmailAddress = "poc1@gmail.com",
                    Phone = "093334455",
                    Mobile = "0477889900",
                    DepartmentId = _departments[0].Id,
                    PersonId = person1.Id,
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "poc2",
                    EmailAddress = "poc2@gmail.com",
                    Phone = "093334455",
                    Mobile = "0477889900",
                    DepartmentId = _departments[0].Id,
                    PersonId = person1.Id,
                },
            ];

            _dbContext.Departments.AddRange(_departments);
            _dbContext.People.AddRange(_people);
            _dbContext.PointsOfContact.AddRange(_poc);
            _dbContext.SaveChanges();
        }

        #region GetAll
        [Fact]
        public async Task GetAllAsync_ReturnsAllPointsOfContact()
        {
            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.True(result.IsSuccess);
            var poc = result.Data.ToList();
            Assert.Equal(2, poc.Count);
            Assert.Contains(poc, poc => poc.Id == _poc[0].Id);
            Assert.Contains(poc, poc => poc.Id == _poc[1].Id);
        }
        #endregion

        #region GetById
        [Fact]
        public async Task GetByIdAsync_WithValidId_ReturnsPointOfContact()
        {
            // Arrange
            var pocId = _poc[0].Id;

            // Act
            var result = await _service.GetByIdAsync(pocId);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(_poc[0].Name, result.Data.Name);
            Assert.Equal(_departments[0].Id, result.Data.DepartmentId);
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
        public async Task CreateNewAsync_WithValidData_CreatesPointOfContact()
        {
            // Arrange
            var newPOC = new PointOfContactCreateRequestModel
            {
                Name = "poc_new",
                EmailAddress = "poc_new@gmail.com",
                Phone = "093334455",
                Mobile = "0477889900",
                DepartmentId = _departments[1].Id,
                PersonId = _people[0].Id,
            };

            // Act
            var result = await _service.CreateNewAsync(newPOC);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("poc_new", result.Data.Name);
            Assert.Equal(_departments[1].Id, result.Data.DepartmentId);

            // Verify in database
            var pocInDb = await _dbContext.PointsOfContact.FindAsync(result.Data.Id);
            Assert.NotNull(pocInDb);
            Assert.Equal("poc_new", pocInDb.Name);
        }

        [Fact]
        public async Task CreateNewAsync_WithInvalidDepartmentId_ReturnsError()
        {
            // Arrange
            var invalidPOC = new PointOfContactCreateRequestModel
            {
                Name = "Invalid POC",
                DepartmentId = Guid.NewGuid(),
            };

            // Act
            var result = await _service.CreateNewAsync(invalidPOC);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.NotFound, result.ErrorType);
        }

        [Fact]
        public async Task CreateNewAsync_WithInvalidPersonId_ReturnsError()
        {
            // Arrange
            var invalidPOC = new PointOfContactCreateRequestModel
            {
                Name = "Invalid POC",
                DepartmentId = _departments[1].Id,
                PersonId = Guid.NewGuid()
            };

            // Act
            var result = await _service.CreateNewAsync(invalidPOC);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.NotFound, result.ErrorType);
        }
        #endregion

        #region Update
        [Fact]
        public async Task UpdateAsync_WithValidData_UpdatesPointOfContact()
        {
            // Arrange
            var pocToUpdate = _poc[0];
            var updateModel = new PointOfContactUpdateRequestModel
            {
                Id = pocToUpdate.Id,
                Name = "poc1",
                PersonId = _people[0].Id,
                DepartmentId = _departments[1].Id, // Change type
            };

            // Act
            var result = await _service.UpdateAsync(updateModel);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("poc1", result.Data.Name);
            Assert.Equal(_people[0].Id, result.Data.PersonId);
            Assert.Equal(_departments[1].Id, result.Data.DepartmentId);

            // Verify in database
            var updatedInDb = await _dbContext.PointsOfContact.FindAsync(pocToUpdate.Id);
            Assert.Equal("poc1", updatedInDb?.Name);
            Assert.Equal(_people[0].Id, updatedInDb?.PersonId);
            Assert.Equal(_departments[1].Id, updatedInDb?.DepartmentId);
        }

        [Fact]
        public async Task UpdateAsync_WithNonExistentId_ReturnsNotFound()
        {
            // Arrange
            var updateModel = new PointOfContactUpdateRequestModel
            {
                Id = Guid.NewGuid(), // Non-existent ID
                Name = "Non-existent poc",
                PersonId = _people[0].Id,
                DepartmentId = _departments[0].Id,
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
        public async Task DeleteAsync_WithValidId_DeletesPointOfContact()
        {
            // Arrange
            var pocToDelete = _poc[0];

            // Act
            var result = await _service.DeleteAsync(pocToDelete.Id);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.True(result.Data);

            // Verify history is deleted
            var deletedPoc = await _dbContext.PointsOfContact.FindAsync(pocToDelete.Id);
            Assert.Null(deletedPoc);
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
            var existingId = _poc[0].Id;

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
