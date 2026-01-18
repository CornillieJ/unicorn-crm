using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Gateway.Core.Data;
using Wx1.Unicorn.Api.Gateway.Core.Entities;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Models.RequestModels;

namespace Wx1.Unicorn.Api.Gateway.Tests.Services
{
    public class LogisticProgressStatusServiceTest : IDisposable
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly LogisticProgressStatusService _service;
        private readonly List<LogisticProgressStatus> _logisticProgressStatuses;

        public LogisticProgressStatusServiceTest()
        {
            // Setup in-memory database
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _dbContext = new ApplicationDbContext(options);
            _service = new LogisticProgressStatusService(_dbContext);

            _logisticProgressStatuses = new List<LogisticProgressStatus>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Te plannen",
                    Description = "Logistiek moet nog gepland worden",
                    CreatedAt = DateTime.UtcNow.AddDays(-10),
                    UpdatedAt = DateTime.UtcNow.AddDays(-10),
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Gepland",
                    Description = "Logistiek is gepland",
                    CreatedAt = DateTime.UtcNow.AddDays(-5),
                    UpdatedAt = DateTime.UtcNow.AddDays(-5),
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "In voorbereiding",
                    Description = "Logistiek wordt voorbereid",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                },
            };

            _dbContext.LogisticsProgressStatuses.AddRange(_logisticProgressStatuses);
            _dbContext.SaveChanges();
        }

        [Fact]
        public async Task GetAllAsync_ReturnsAllLogisticProgressStatuses()
        {
            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.True(result.IsSuccess);
            var logisticProgressStatuss = result.Data.ToList();
            Assert.Equal(3, logisticProgressStatuss.Count);
            Assert.Contains(logisticProgressStatuss, ht => ht.Name == "Te plannen");
            Assert.Contains(logisticProgressStatuss, ht => ht.Name == "Gepland");
            Assert.Contains(logisticProgressStatuss, ht => ht.Name == "In voorbereiding");
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsLogisticProgressStatus()
        {
            // Arrange
            var expectedType = _logisticProgressStatuses[0];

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
        public async Task CreateNewAsync_ValidData_CreatesLogisticProgressStatus()
        {
            // Arrange
            var newStatus = new LogisticProgressStatusCreateRequestModel
            {
                Name = "test",
                Description = "test Logisticprogressstatus",
            };

            // Act
            var result = await _service.CreateNewAsync(newStatus);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Equal(newStatus.Name, result.Data.Name);
            Assert.Equal(newStatus.Description, result.Data.Description);
            Assert.NotEqual(Guid.Empty, result.Data.Id);
            Assert.True(result.Data.CreatedAt > DateTime.UtcNow.AddMinutes(-1));
            Assert.True(result.Data.UpdatedAt > DateTime.UtcNow.AddMinutes(-1));

            // Verify in database
            var inDb = await _dbContext.LogisticsProgressStatuses.FindAsync(result.Data.Id);
            Assert.NotNull(inDb);
            Assert.Equal(newStatus.Name, inDb.Name);
        }

        [Fact]
        public async Task CreateNewAsync_DuplicateName_ReturnsFailure()
        {
            // Arrange
            var duplicateType = new LogisticProgressStatusCreateRequestModel
            {
                Name = "Te plannen", // Already exists
                Description = "Logistiek moet nog gepland worden",
            };

            // Act
            var result = await _service.CreateNewAsync(duplicateType);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Null(result.Data);
        }

        [Fact]
        public async Task UpdateAsync_ValidData_UpdatesLogisticProgressStatus()
        {
            // Arrange
            var typeToUpdate = _logisticProgressStatuses[0];
            var updateModel = new LogisticProgressStatusUpdateRequestModel
            {
                Id = typeToUpdate.Id,
                Name = "Updated status",
                Description = "Updated description",
            };

            // Act
            var result = await _service.UpdateAsync(updateModel);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(updateModel.Name, result.Data.Name);
            Assert.Equal(updateModel.Description, result.Data.Description);

            // Verify in database
            var inDb = await _dbContext.LogisticsProgressStatuses.FindAsync(typeToUpdate.Id);
            Assert.NotNull(inDb);
            Assert.Equal(updateModel.Name, inDb.Name);
        }

        [Fact]
        public async Task UpdateAsync_DuplicateName_ReturnsFailure()
        {
            // Arrange
            var typeToUpdate = _logisticProgressStatuses[1];
            var updateModel = new LogisticProgressStatusUpdateRequestModel
            {
                Id = typeToUpdate.Id,
                Name = "Te plannen", // Already exists
                Description = typeToUpdate.Description,
            };

            // Act
            var result = await _service.UpdateAsync(updateModel);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Null(result.Data);
        }

        [Fact]
        public async Task DeleteAsync_ExistingId_DeletesLogisticProgressStatus()
        {
            // Arrange
            var typeToDelete = _logisticProgressStatuses[0];

            // Act
            var result = await _service.DeleteAsync(typeToDelete.Id);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.True(result.Data);

            // Verify deleted
            var inDb = await _dbContext.LogisticsProgressStatuses.FindAsync(typeToDelete.Id);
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

        public void Dispose()
        {
            _dbContext.Dispose();
        }
    }
}
