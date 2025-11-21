using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;

namespace Wx1.Unicorn.Api.Crm.Tests.Services
{
    public class HistoryTypesServiceTests : IDisposable
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly HistoryTypesService _service;
        private readonly List<HistoryType> _testHistoryTypes;

        public HistoryTypesServiceTests()
        {
            // Setup in-memory database
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _dbContext = new ApplicationDbContext(options);
            _service = new HistoryTypesService(_dbContext);

            // Setup test data
            _testHistoryTypes = new List<HistoryType>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "diploma",
                    Description = "diploma",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "ervaring",
                    Description = "ervaring",
                    CreatedAt = DateTime.UtcNow.AddDays(-15),
                    UpdatedAt = DateTime.UtcNow.AddDays(-15),
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "training",
                    Description = "training",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                },
            };

            _dbContext.HistoryTypes.AddRange(_testHistoryTypes);
            _dbContext.SaveChanges();
        }

        public void Dispose()
        {
            _dbContext.Dispose();
        }

        [Fact]
        public async Task GetAllAsync_ReturnsAllHistoryTypes()
        {
            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.True(result.IsSuccess);
            var historyTypes = result.Data.ToList();
            Assert.Equal(3, historyTypes.Count);
            Assert.Contains(historyTypes, dt => dt.Name == "diploma");
            Assert.Contains(historyTypes, dt => dt.Name == "ervaring");
            Assert.Contains(historyTypes, dt => dt.Name == "training");
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsHistoryType()
        {
            // Arrange
            var expectedType = _testHistoryTypes[0];

            // Act
            var result = await _service.GetByIdAsync(expectedType.Id);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(expectedType.Id, result.Data.Id);
            Assert.Equal(expectedType.Name, result.Data.Name);
            Assert.Equal(expectedType.Description, result.Data.Description);
        }

        [Fact]
        public async Task GetByIdAsync_NonExistentId_ReturnsFailure()
        {
            // Act
            var result = await _service.GetByIdAsync(Guid.NewGuid());

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Null(result.Data);
        }

        [Fact]
        public async Task CreateNewAsync_ValidData_CreatesHistoryType()
        {
            // Arrange
            var newType = new HistoryTypeCreateRequestModel
            {
                Name = "test",
                Description = "test historytype",
            };

            // Act
            var result = await _service.CreateNewAsync(newType);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Equal(newType.Name, result.Data.Name);
            Assert.Equal(newType.Description, result.Data.Description);
            Assert.NotEqual(Guid.Empty, result.Data.Id);
            Assert.True(result.Data.CreatedAt > DateTime.UtcNow.AddMinutes(-1));
            Assert.True(result.Data.UpdatedAt > DateTime.UtcNow.AddMinutes(-1));

            // Verify in database
            var inDb = await _dbContext.HistoryTypes.FindAsync(result.Data.Id);
            Assert.NotNull(inDb);
            Assert.Equal(newType.Name, inDb.Name);
        }

        [Fact]
        public async Task CreateNewAsync_DuplicateName_ReturnsFailure()
        {
            // Arrange
            var duplicateType = new HistoryTypeCreateRequestModel
            {
                Name = "diploma", // Already exists
                Description = "diploma",
            };

            // Act
            var result = await _service.CreateNewAsync(duplicateType);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Null(result.Data);
        }

        [Fact]
        public async Task UpdateAsync_ValidData_UpdatesHistoryType()
        {
            // Arrange
            var typeToUpdate = _testHistoryTypes[0];
            var updateModel = new HistoryTypeUpdateRequestModel
            {
                Id = typeToUpdate.Id,
                Name = "Updated opleiding",
                Description = "Updated description",
            };

            // Act
            var result = await _service.UpdateAsync(updateModel);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(updateModel.Name, result.Data.Name);
            Assert.Equal(updateModel.Description, result.Data.Description);

            // Verify in database
            var inDb = await _dbContext.HistoryTypes.FindAsync(typeToUpdate.Id);
            Assert.NotNull(inDb);
            Assert.Equal(updateModel.Name, inDb.Name);
        }

        [Fact]
        public async Task UpdateAsync_DuplicateName_ReturnsFailure()
        {
            // Arrange
            var typeToUpdate = _testHistoryTypes[0];
            var updateModel = new HistoryTypeUpdateRequestModel
            {
                Id = typeToUpdate.Id,
                Name = "ervaring", // Already exists
                Description = typeToUpdate.Description,
            };

            // Act
            var result = await _service.UpdateAsync(updateModel);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Null(result.Data);
        }

        [Fact]
        public async Task DeleteAsync_ExistingId_DeletesHistoryType()
        {
            // Arrange
            var typeToDelete = _testHistoryTypes[0];

            // Act
            var result = await _service.DeleteAsync(typeToDelete.Id);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.True(result.Data);

            // Verify deleted
            var inDb = await _dbContext.HistoryTypes.FindAsync(typeToDelete.Id);
            Assert.Null(inDb);
        }

        [Fact]
        public async Task DeleteAsync_NonExistentId_ReturnsFailure()
        {
            // Act
            var result = await _service.DeleteAsync(Guid.NewGuid());

            // Assert
            Assert.False(result.IsSuccess);
            Assert.False(result.Data);
        }
    }
}
