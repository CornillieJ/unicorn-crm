using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared;
using Xunit;

namespace Wx1.Unicorn.Api.Crm.Tests.Services
{
    public class ClearanceLevelsServiceTests : IDisposable
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ClearanceLevelsService _service;
        private readonly List<ClearanceLevel> _clearanceLevels;
        private readonly List<Person> _people;

        public void Dispose()
        {
            throw new NotImplementedException();
        }

        public ClearanceLevelsServiceTests()
        {
            // Setup InMemory database
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _dbContext = new ApplicationDbContext(options);

            // Seed people linked to clearance levels
            _people = new List<Person>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    FirstName = "John",
                    LastName = "Doe",
                    // Adjust this property name if your model uses a different FK name
                    ClearanceLevelId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    FirstName = "Jane",
                    LastName = "Smith",
                    ClearanceLevelId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                },
            };

            // Seed clearance levels with navigation collections
            _clearanceLevels = new List<ClearanceLevel>
            {
                new()
                {
                    Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                    Name = "Confidential",
                    CreatedAt = DateTime.UtcNow.AddDays(-2),
                    UpdatedAt = DateTime.UtcNow.AddDays(-1),
                    People = new List<Person> { _people[0] },
                },
                new()
                {
                    Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                    Name = "Secret",
                    CreatedAt = DateTime.UtcNow.AddDays(-2),
                    UpdatedAt = DateTime.UtcNow.AddDays(-1),
                    People = new List<Person> { _people[1] },
                },
            };

            _dbContext.ClearanceLevels.AddRange(_clearanceLevels);
            _dbContext.People.AddRange(_people);
            _dbContext.SaveChanges();

            // Create service
            _service = new ClearanceLevelsService(_dbContext);
        }

        #region Get All

        [Fact]
        public async Task GetAllAsync_ReturnsAllClearanceLevels()
        {
            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.True(result.IsSuccess);
            var levels = result.Data.ToList();
            Assert.Equal(_clearanceLevels.Count, levels.Count);

            foreach (var level in levels)
            {
                Assert.Contains(_clearanceLevels, c => c.Id == level.Id && c.Name == level.Name);
            }
        }

        [Fact]
        public async Task GetAllAsync_IncludesPeople()
        {
            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.True(result.IsSuccess);
            var levels = result.Data.ToList();

            for (int i = 0; i < _clearanceLevels.Count; i++)
            {
                Assert.NotNull(levels[i].People);
                Assert.Equal(_clearanceLevels[i].People.Count, levels[i].People.Count);
            }
        }

        #endregion

        #region Get By Id

        [Fact]
        public async Task GetById_ExistingId_ReturnsClearanceLevel()
        {
            // Arrange
            var id = _clearanceLevels.First().Id;

            // Act
            var result = await _service.GetByIdAsync(id);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(_clearanceLevels.First().Name, result.Data.Name);
        }

        [Fact]
        public async Task GetById_ExistingId_IncludesPeople()
        {
            // Arrange
            var level = _clearanceLevels.First();
            var id = level.Id;
            var expectedPeople = level.People;

            // Act
            var result = await _service.GetByIdAsync(id);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data.People);
            Assert.Equal(expectedPeople.Count, result.Data.People.Count);
            foreach (var person in expectedPeople)
            {
                Assert.Contains(result.Data.People, p => p.Id == person.Id);
            }
        }

        [Fact]
        public async Task GetById_NonExistingId_ReturnsNotFound()
        {
            // Arrange
            var id = Guid.NewGuid();

            // Act
            var result = await _service.GetByIdAsync(id);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.NotFound, result.ErrorType);
        }

        #endregion

        #region Create

        [Fact]
        public async Task CreateNewAsync_WithValidData_CreatesClearanceLevel()
        {
            // Arrange
            var model = new ClearanceLevelCreateRequestModel { Name = "Top Secret" };

            // Act
            var result = await _service.CreateNewAsync(model);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(model.Name, result.Data.Name);

            var levelInDb = await _dbContext.ClearanceLevels.FindAsync(result.Data.Id);
            Assert.NotNull(levelInDb);
            Assert.Equal(model.Name, levelInDb!.Name);
        }

        [Fact]
        public async Task CreateNewAsync_WithDuplicateName_ReturnsConflict()
        {
            // Arrange
            var model = new ClearanceLevelCreateRequestModel
            {
                Name = "Confidential", // already exists
            };

            // Act
            var result = await _service.CreateNewAsync(model);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.Conflict, result.ErrorType);
        }

        #endregion

        #region Update

        [Fact]
        public async Task UpdateAsync_WithValidData_UpdatesClearanceLevel()
        {
            // Arrange
            var existing = _clearanceLevels.First();
            var model = new ClearanceLevelUpdateRequestModel
            {
                Id = existing.Id,
                Name = "Updated Confidential",
            };

            // Act
            var result = await _service.UpdateAsync(model);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(model.Name, result.Data.Name);

            var levelInDb = await _dbContext.ClearanceLevels.FindAsync(existing.Id);
            Assert.NotNull(levelInDb);
            Assert.Equal(model.Name, levelInDb!.Name);
        }

        [Fact]
        public async Task UpdateAsync_WithDuplicateName_ReturnsConflict()
        {
            // Arrange
            var first = _clearanceLevels.First();
            var second = _clearanceLevels.Last();

            var model = new ClearanceLevelUpdateRequestModel
            {
                Id = first.Id,
                Name = second.Name, // same name as another level → conflict
            };

            // Act
            var result = await _service.UpdateAsync(model);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.Conflict, result.ErrorType);
        }

        [Fact]
        public async Task UpdateAsync_NonExistingId_ReturnsNotFound()
        {
            // Arrange
            var model = new ClearanceLevelUpdateRequestModel
            {
                Id = Guid.NewGuid(),
                Name = "NonExisting",
            };

            // Act
            var result = await _service.UpdateAsync(model);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.NotFound, result.ErrorType);
        }

        #endregion

        #region Delete

        [Fact]
        public async Task DeleteAsync_ExistingId_DeletesClearanceLevel()
        {
            // Arrange
            var level = _clearanceLevels.First();

            // Act
            var result = await _service.DeleteAsync(level.Id);

            // Assert
            Assert.True(result.IsSuccess);

            var levelInDb = await _dbContext.ClearanceLevels.FindAsync(level.Id);
            Assert.Null(levelInDb);
        }

        [Fact]
        public async Task DeleteAsync_NonExistingId_ReturnsNotFound()
        {
            // Arrange
            var id = Guid.NewGuid();

            // Act
            var result = await _service.DeleteAsync(id);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorType.NotFound, result.ErrorType);
        }

        #endregion
    }
}
