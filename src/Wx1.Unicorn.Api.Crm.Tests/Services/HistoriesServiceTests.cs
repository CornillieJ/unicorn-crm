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
    public class HistoriesServiceTests
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IHistoriesService _service;
        private readonly List<Person> _people;
        private readonly List<HistoryType> _historyTypes;
        private readonly List<History> _histories;

        public HistoriesServiceTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _dbContext = new ApplicationDbContext(options);
            var historyTypesService = new HistoryTypesService(_dbContext);
            _service = new HistoriesService(_dbContext, historyTypesService);

            // Setup test data
            _people =
            [
                new()
                {
                    Id = Guid.NewGuid(),
                    FirstName = "First 1",
                    LastName = "Last 1",
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    FirstName = "First 2",
                    LastName = "Last 2",
                },
            ];

            _historyTypes =
            [
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Opleiding",
                    Description = "Gevolgde opleidingen",
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Ervaring",
                    Description = "Werkgeschiedenis",
                },
            ];

            _histories =
            [
                new()
                {
                    Id = Guid.NewGuid(),
                    Title = "opleiding_person1",
                    Description = "opleiding van Person1",
                    PersonId = _people[0].Id,
                    HistoryTypeId = _historyTypes[0].Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Title = "ervaring_person1",
                    Description = "Ervaring van Person1",
                    PersonId = _people[0].Id,
                    HistoryTypeId = _historyTypes[1].Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-15),
                    UpdatedAt = DateTime.UtcNow.AddDays(-15),
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Title = "opleiding_person2",
                    Description = "opleiding van Person2",
                    PersonId = _people[1].Id,
                    HistoryTypeId = _historyTypes[1].Id,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                },
            ];

            _dbContext.People.AddRange(_people);
            _dbContext.HistoryTypes.AddRange(_historyTypes);
            _dbContext.Histories.AddRange(_histories);
            _dbContext.SaveChanges();
        }

        #region GetAll
        [Fact]
        public async Task GetAllAsync_ReturnsAllHistories()
        {
            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.True(result.IsSuccess);
            var histories = result.Data.ToList();
            Assert.Equal(3, histories.Count);
            Assert.Contains(histories, h => h.Id == _histories[0].Id);
            Assert.Contains(histories, h => h.Id == _histories[1].Id);
            Assert.Contains(histories, h => h.Id == _histories[2].Id);
        }
        #endregion

        #region GetById
        [Fact]
        public async Task GetByIdAsync_WithValidId_ReturnsHistory()
        {
            // Arrange
            var historyId = _histories[0].Id;

            // Act
            var result = await _service.GetByIdAsync(historyId);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(_histories[0].Title, result.Data.Title);
            Assert.Equal(_people[0].Id, result.Data.PersonId);
            Assert.Equal(_historyTypes[0].Id, result.Data.HistoryTypeId);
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

        #region GetByPersonId
        [Fact]
        public async Task GetByPersonIdAsync_WithValidPersonId_ReturnsHistories()
        {
            // Arrange
            var personId = _people[0].Id;

            // Act
            var result = await _service.GetByPersonIdAsync(personId);

            // Assert
            Assert.True(result.IsSuccess);
            var histories = result.Data.ToList();
            Assert.Equal(2, histories.Count);
            Assert.All(histories, d => Assert.Equal(personId, d.PersonId));
        }

        [Fact]
        public async Task GetByPersonIdAsync_WithNoHistory_ReturnsEmptyList()
        {
            // Arrange
            var personWithNoHistory = new Person
            {
                Id = Guid.NewGuid(),
                FirstName = "No",
                LastName = "History",
            };
            _dbContext.People.Add(personWithNoHistory);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _service.GetByPersonIdAsync(personWithNoHistory.Id);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Empty(result.Data);
        }
        #endregion

        #region CreateNew
        [Fact]
        public async Task CreateNewAsync_WithValidData_CreatesHistory()
        {
            // Arrange
            var newHistory = new HistoryCreateRequestModel
            {
                Title = "opleiding_new",
                Description = "een nieuwe opleiding",
                PersonId = _people[1].Id,
                HistoryTypeId = _historyTypes[0].Id,
            };

            // Act
            var result = await _service.CreateNewAsync(newHistory);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("opleiding_new", result.Data.Title);
            Assert.Equal(_people[1].Id, result.Data.PersonId);
            Assert.Equal(_historyTypes[0].Id, result.Data.HistoryTypeId);

            // Verify in database
            var historyInDb = await _dbContext.Histories.FindAsync(result.Data.Id);
            Assert.NotNull(historyInDb);
            Assert.Equal("opleiding_new", historyInDb.Title);
        }

        [Fact]
        public async Task CreateNewAsync_WithInvalidPersonId_ReturnsError()
        {
            // Arrange
            var invalidHistory = new HistoryCreateRequestModel
            {
                Title = "Invalid History",
                Description = "History with invalid person ID",
                PersonId = Guid.NewGuid(),
                HistoryTypeId = _historyTypes[0].Id,
            };

            // Act
            var result = await _service.CreateNewAsync(invalidHistory);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.NotFound, result.ErrorType);
        }

        [Fact]
        public async Task CreateNewAsync_WithInvalidHistoryTypeId_ReturnsError()
        {
            // Arrange
            var invalidHistory = new HistoryCreateRequestModel
            {
                Title = "Invalid HistoryType",
                Description = "History with invalid type ID",
                PersonId = _people[0].Id,
                HistoryTypeId = Guid.NewGuid(), // Invalid type ID
            };

            // Act
            var result = await _service.CreateNewAsync(invalidHistory);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.NotFound, result.ErrorType);
        }
        #endregion

        #region Update
        [Fact]
        public async Task UpdateAsync_WithValidData_UpdatesHistory()
        {
            // Arrange
            var historyToUpdate = _histories[0];
            var updateModel = new HistoryUpdateRequestModel
            {
                Id = historyToUpdate.Id,
                Title = "updated_opleiding",
                Description = "Updated opleiding",
                PersonId = _people[1].Id, // Change person
                HistoryTypeId = _historyTypes[1].Id, // Change type
            };

            // Act
            var result = await _service.UpdateAsync(updateModel);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("updated_opleiding", result.Data.Title);
            Assert.Equal(_people[1].Id, result.Data.PersonId);
            Assert.Equal(_historyTypes[1].Id, result.Data.HistoryTypeId);

            // Verify in database
            var updatedInDb = await _dbContext.Histories.FindAsync(historyToUpdate.Id);
            Assert.Equal("updated_opleiding", updatedInDb.Title);
            Assert.Equal(_people[1].Id, updatedInDb.PersonId);
            Assert.Equal(_historyTypes[1].Id, updatedInDb.HistoryTypeId);
        }

        [Fact]
        public async Task UpdateAsync_WithNonExistentId_ReturnsNotFound()
        {
            // Arrange
            var updateModel = new HistoryUpdateRequestModel
            {
                Id = Guid.NewGuid(), // Non-existent ID
                Title = "Non-existent History",
                Description = "This history doesn't exist",
                PersonId = _people[0].Id,
                HistoryTypeId = _historyTypes[0].Id,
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
        public async Task DeleteAsync_WithValidId_DeletesHistory()
        {
            // Arrange
            var historyToDelete = _histories[0];

            // Act
            var result = await _service.DeleteAsync(historyToDelete.Id);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.True(result.Data);

            // Verify history is deleted
            var deletedHistory = await _dbContext.Histories.FindAsync(historyToDelete.Id);
            Assert.Null(deletedHistory);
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
            var existingId = _histories[0].Id;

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
