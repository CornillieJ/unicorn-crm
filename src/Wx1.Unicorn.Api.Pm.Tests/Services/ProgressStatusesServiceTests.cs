using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Pm.Core.Data;
using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Pm.Core.Services;
using Wx1.Unicorn.Api.Pm.Core.Services.Models.RequestModels;

namespace Wx1.Unicorn.Api.Pm.Tests.Services
{
    public class ProgressStatusesServiceTests
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ProgressStatusesService _service;
        private readonly List<ProgressStatus> _progressStatuses;

        public ProgressStatusesServiceTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _dbContext = new ApplicationDbContext(options);
            _service = new ProgressStatusesService(_dbContext);

            // Setup test data
            _progressStatuses = new List<ProgressStatus>
            {
                new ProgressStatus
                {
                    Id = Guid.NewGuid(),
                    Name = "Draft",
                    Description = "Project is in draft status",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
                new ProgressStatus
                {
                    Id = Guid.NewGuid(),
                    Name = "In Progress",
                    Description = "Project is currently in progress",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
                new ProgressStatus
                {
                    Id = Guid.NewGuid(),
                    Name = "Completed",
                    Description = "Project has been completed",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
            };

            _dbContext.ProgressStatuses.AddRange(_progressStatuses);
            _dbContext.SaveChanges();
        }

        [Fact]
        public async Task GetAllAsync_ReturnsAllProgressStatuses()
        {
            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.True(result.IsSuccess);
            var progressStatuses = result.Data.ToList();
            Assert.Equal(3, progressStatuses.Count);
            Assert.Contains(progressStatuses, ps => ps.Name == "Draft");
            Assert.Contains(progressStatuses, ps => ps.Name == "In Progress");
            Assert.Contains(progressStatuses, ps => ps.Name == "Completed");
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsProgressStatus()
        {
            // Arrange
            var expectedStatus = _progressStatuses[0];

            // Act
            var result = await _service.GetByIdAsync(expectedStatus.Id);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(expectedStatus.Id, result.Data.Id);
            Assert.Equal(expectedStatus.Name, result.Data.Name);
            Assert.Equal(expectedStatus.Description, result.Data.Description);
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
        public async Task CreateNewAsync_ValidData_CreatesProgressStatus()
        {
            // Arrange
            var newStatus = new ProgressStatusCreateRequestModel
            {
                Name = "On Hold",
                Description = "Project is currently on hold",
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
            var inDb = await _dbContext.ProgressStatuses.FindAsync(result.Data.Id);
            Assert.NotNull(inDb);
            Assert.Equal(newStatus.Name, inDb.Name);
        }

        [Fact]
        public async Task CreateNewAsync_DuplicateName_ReturnsFailure()
        {
            // Arrange
            var duplicateStatus = new ProgressStatusCreateRequestModel
            {
                Name = "Draft", // Already exists
                Description = "Duplicate Draft Status",
            };

            // Act
            var result = await _service.CreateNewAsync(duplicateStatus);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Null(result.Data);
        }

        [Fact]
        public async Task UpdateAsync_ValidData_UpdatesProgressStatus()
        {
            // Arrange
            var statusToUpdate = _progressStatuses[0];
            var updateModel = new ProgressStatusUpdateRequestModel
            {
                Id = statusToUpdate.Id,
                Name = "Draft - Updated",
                Description = "Updated description",
            };

            // Act
            var result = await _service.UpdateAsync(updateModel);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(updateModel.Name, result.Data.Name);
            Assert.Equal(updateModel.Description, result.Data.Description);

            // Verify in database
            var inDb = await _dbContext.ProgressStatuses.FindAsync(statusToUpdate.Id);
            Assert.NotNull(inDb);
            Assert.Equal(updateModel.Name, inDb.Name);
        }

        [Fact]
        public async Task UpdateAsync_DuplicateName_ReturnsFailure()
        {
            // Arrange
            var statusToUpdate = _progressStatuses[1];
            var updateModel = new ProgressStatusUpdateRequestModel
            {
                Id = statusToUpdate.Id,
                Name = "Completed", // Already exists
                Description = statusToUpdate.Description,
            };

            // Act
            var result = await _service.UpdateAsync(updateModel);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Null(result.Data);
        }

        [Fact]
        public async Task DeleteAsync_ExistingId_DeletesProgressStatus()
        {
            // Arrange
            var statusToDelete = _progressStatuses[0];

            // Act
            var result = await _service.DeleteAsync(statusToDelete.Id);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.True(result.Data);

            // Verify deleted
            var inDb = await _dbContext.ProgressStatuses.FindAsync(statusToDelete.Id);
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
