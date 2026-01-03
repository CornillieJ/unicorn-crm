using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Pm.Core.Data;
using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Pm.Core.Services;
using Wx1.Unicorn.Api.Pm.Core.Services.Models.RequestModels;

namespace Wx1.Unicorn.Api.Pm.Tests.Services
{
    public class SecurityLevelsServiceTests
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly SecurityLevelsService _service;
        private readonly List<SecurityLevel> _securityLevels;

        public SecurityLevelsServiceTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _dbContext = new ApplicationDbContext(options);
            _service = new SecurityLevelsService(_dbContext);

            // Setup test data
            _securityLevels = new List<SecurityLevel>
            {
                new SecurityLevel
                {
                    Id = Guid.NewGuid(),
                    Name = "Public",
                    Description = "Public access level",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
                new SecurityLevel
                {
                    Id = Guid.NewGuid(),
                    Name = "Internal",
                    Description = "Internal access level",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
                new SecurityLevel
                {
                    Id = Guid.NewGuid(),
                    Name = "Confidential",
                    Description = "Confidential access level",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
            };

            _dbContext.SecurityLevels.AddRange(_securityLevels);
            _dbContext.SaveChanges();
        }

        [Fact]
        public async Task GetAllAsync_ReturnsAllSecurityLevels()
        {
            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.True(result.IsSuccess);
            var securityLevels = result.Data.ToList();
            Assert.Equal(3, securityLevels.Count);
            Assert.Contains(securityLevels, sl => sl.Name == "Public");
            Assert.Contains(securityLevels, sl => sl.Name == "Internal");
            Assert.Contains(securityLevels, sl => sl.Name == "Confidential");
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsSecurityLevel()
        {
            // Arrange
            var expectedLevel = _securityLevels[0];

            // Act
            var result = await _service.GetByIdAsync(expectedLevel.Id);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(expectedLevel.Id, result.Data.Id);
            Assert.Equal(expectedLevel.Name, result.Data.Name);
            Assert.Equal(expectedLevel.Description, result.Data.Description);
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
        public async Task CreateNewAsync_ValidData_CreatesSecurityLevel()
        {
            // Arrange
            var newLevel = new SecurityLevelCreateRequestModel
            {
                Name = "Secret",
                Description = "Secret access level",
            };

            // Act
            var result = await _service.CreateNewAsync(newLevel);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Equal(newLevel.Name, result.Data.Name);
            Assert.Equal(newLevel.Description, result.Data.Description);
            Assert.NotEqual(Guid.Empty, result.Data.Id);
            Assert.True(result.Data.CreatedAt > DateTime.UtcNow.AddMinutes(-1));
            Assert.True(result.Data.UpdatedAt > DateTime.UtcNow.AddMinutes(-1));

            // Verify in database
            var inDb = await _dbContext.SecurityLevels.FindAsync(result.Data.Id);
            Assert.NotNull(inDb);
            Assert.Equal(newLevel.Name, inDb.Name);
        }

        [Fact]
        public async Task CreateNewAsync_DuplicateName_ReturnsFailure()
        {
            // Arrange
            var duplicateLevel = new SecurityLevelCreateRequestModel
            {
                Name = "Public", // Already exists
                Description = "Duplicate Public Level",
            };

            // Act
            var result = await _service.CreateNewAsync(duplicateLevel);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Null(result.Data);
        }

        [Fact]
        public async Task UpdateAsync_ValidData_UpdatesSecurityLevel()
        {
            // Arrange
            var levelToUpdate = _securityLevels[0];
            var updateModel = new SecurityLevelUpdateRequestModel
            {
                Id = levelToUpdate.Id,
                Name = "Public - Updated",
                Description = "Updated description",
            };

            // Act
            var result = await _service.UpdateAsync(updateModel);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(updateModel.Name, result.Data.Name);
            Assert.Equal(updateModel.Description, result.Data.Description);

            // Verify in database
            var inDb = await _dbContext.SecurityLevels.FindAsync(levelToUpdate.Id);
            Assert.NotNull(inDb);
            Assert.Equal(updateModel.Name, inDb.Name);
        }

        [Fact]
        public async Task UpdateAsync_DuplicateName_ReturnsFailure()
        {
            // Arrange
            var levelToUpdate = _securityLevels[1];
            var updateModel = new SecurityLevelUpdateRequestModel
            {
                Id = levelToUpdate.Id,
                Name = "Confidential", // Already exists
                Description = levelToUpdate.Description,
            };

            // Act
            var result = await _service.UpdateAsync(updateModel);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Null(result.Data);
        }

        [Fact]
        public async Task DeleteAsync_ExistingId_DeletesSecurityLevel()
        {
            // Arrange
            var levelToDelete = _securityLevels[0];

            // Act
            var result = await _service.DeleteAsync(levelToDelete.Id);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.True(result.Data);

            // Verify deleted
            var inDb = await _dbContext.SecurityLevels.FindAsync(levelToDelete.Id);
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
