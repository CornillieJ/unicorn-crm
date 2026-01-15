using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Gateway.Core.Data;
using Wx1.Unicorn.Api.Gateway.Core.Entities;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Models.RequestModels;

namespace Wx1.Unicorn.Api.Gateway.Tests.Services
{
    public class LogisticTypesServiceTest : IDisposable
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly LogisticTypesService _service;
        private readonly List<LogisticType> _logisticTypes;

        public LogisticTypesServiceTest()
        {
            // Setup in-memory database
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _dbContext = new ApplicationDbContext(options);
            _service = new LogisticTypesService(_dbContext);

            _logisticTypes = new List<LogisticType>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Materiaal",
                    CreatedAt = DateTime.UtcNow.AddDays(-10),
                    UpdatedAt = DateTime.UtcNow.AddDays(-10),
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Transport",
                    CreatedAt = DateTime.UtcNow.AddDays(-5),
                    UpdatedAt = DateTime.UtcNow.AddDays(-5),
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Personeel",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                },
            };

            _dbContext.LogisticTypes.AddRange(_logisticTypes);
            _dbContext.SaveChanges();
        }

        public void Dispose()
        {
            _dbContext.Dispose();
        }

        [Fact]
        public async Task GetAllAsync_ReturnsAllLogisticTypes()
        {
            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.True(result.IsSuccess);
            var logisticTypes = result.Data.ToList();
            Assert.Equal(3, logisticTypes.Count);
            Assert.Contains(logisticTypes, lt => lt.Name == "Materiaal");
            Assert.Contains(logisticTypes, lt => lt.Name == "Transport");
            Assert.Contains(logisticTypes, lt => lt.Name == "Personeel");
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsLogisticType()
        {
            // Arrange
            var expectedType = _logisticTypes[0];

            // Act
            var result = await _service.GetByIdAsync(expectedType.Id);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(expectedType.Id, result.Data.Id);
            Assert.Equal(expectedType.Name, result.Data.Name);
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
        public async Task CreateNewAsync_ValidData_CreatesLogisticType()
        {
            // Arrange
            var newType = new LogisticTypeCreateRequestModel
            {
                Name = "TestType",
            };

            // Act
            var result = await _service.CreateNewAsync(newType);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Equal(newType.Name, result.Data.Name);
            Assert.NotEqual(Guid.Empty, result.Data.Id);
            Assert.True(result.Data.CreatedAt > DateTime.UtcNow.AddMinutes(-1));
            Assert.True(result.Data.UpdatedAt > DateTime.UtcNow.AddMinutes(-1));

            // Verify in database
            var inDb = await _dbContext.LogisticTypes.FindAsync(result.Data.Id);
            Assert.NotNull(inDb);
            Assert.Equal(newType.Name, inDb.Name);
        }

        [Fact]
        public async Task CreateNewAsync_DuplicateName_ReturnsFailure()
        {
            // Arrange
            var duplicateType = new LogisticTypeCreateRequestModel
            {
                Name = "Materiaal", // Already exists
            };

            // Act
            var result = await _service.CreateNewAsync(duplicateType);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Null(result.Data);
        }

        [Fact]
        public async Task UpdateAsync_ValidData_UpdatesLogisticType()
        {
            // Arrange
            var typeToUpdate = _logisticTypes[0];
            var updateModel = new LogisticTypeUpdateRequestModel
            {
                Id = typeToUpdate.Id,
                Name = "Updated type",
            };

            // Act
            var result = await _service.UpdateAsync(updateModel);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(updateModel.Name, result.Data.Name);

            // Verify in database
            var inDb = await _dbContext.LogisticTypes.FindAsync(typeToUpdate.Id);
            Assert.NotNull(inDb);
            Assert.Equal(updateModel.Name, inDb.Name);
        }

        [Fact]
        public async Task UpdateAsync_DuplicateName_ReturnsFailure()
        {
            // Arrange
            var typeToUpdate = _logisticTypes[1];
            var updateModel = new LogisticTypeUpdateRequestModel
            {
                Id = typeToUpdate.Id,
                Name = "Materiaal", // Already exists
            };

            // Act
            var result = await _service.UpdateAsync(updateModel);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Null(result.Data);
        }

        [Fact]
        public async Task DeleteAsync_ExistingId_DeletesLogisticType()
        {
            // Arrange
            var typeToDelete = _logisticTypes[0];

            // Act
            var result = await _service.DeleteAsync(typeToDelete.Id);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.True(result.Data);

            // Verify deleted
            var inDb = await _dbContext.LogisticTypes.FindAsync(typeToDelete.Id);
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