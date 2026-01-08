using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Pm.Core.Data;
using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Pm.Core.Services;
using Wx1.Unicorn.Api.Pm.Core.Services.Models.RequestModels;

namespace Wx1.Unicorn.Api.Pm.Tests.Services
{
    public class ClassificationLevelsServiceTests
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ClassificationLevelsService _service;
        private readonly List<ClassificationLevel> _classificationLevels;

        public ClassificationLevelsServiceTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _dbContext = new ApplicationDbContext(options);
            _service = new ClassificationLevelsService(_dbContext);

            // Setup test data
            _classificationLevels = new List<ClassificationLevel>
            {
                new ClassificationLevel
                {
                    Id = Guid.NewGuid(),
                    Name = "Unclassified",
                    Description = "Unclassified level",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
                new ClassificationLevel
                {
                    Id = Guid.NewGuid(),
                    Name = "Internal",
                    Description = "Internal classification level",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
                new ClassificationLevel
                {
                    Id = Guid.NewGuid(),
                    Name = "Secret",
                    Description = "Secret classification level",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
            };

            _dbContext.ClassificationLevels.AddRange(_classificationLevels);
            _dbContext.SaveChanges();
        }

        [Fact]
        public async Task GetAllAsync_ReturnsAllClassificationLevels()
        {
            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.True(result.IsSuccess);
            var classificationLevels = result.Data.ToList();
            Assert.Equal(3, classificationLevels.Count);
            Assert.Contains(classificationLevels, cl => cl.Name == "Unclassified");
            Assert.Contains(classificationLevels, cl => cl.Name == "Internal");
            Assert.Contains(classificationLevels, cl => cl.Name == "Secret");
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsClassificationLevel()
        {
            // Arrange
            var expectedLevel = _classificationLevels[0];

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
        public async Task CreateNewAsync_ValidData_CreatesClassificationLevel()
        {
            // Arrange
            var newLevel = new ClassificationLevelCreateRequestModel
            {
                Name = "Top Secret",
                Description = "Top secret classification level",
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
            var inDb = await _dbContext.ClassificationLevels.FindAsync(result.Data.Id);
            Assert.NotNull(inDb);
            Assert.Equal(newLevel.Name, inDb.Name);
        }

        [Fact]
        public async Task CreateNewAsync_DuplicateName_ReturnsFailure()
        {
            // Arrange
            var duplicateLevel = new ClassificationLevelCreateRequestModel
            {
                Name = "Unclassified", // Already exists
                Description = "Duplicate Unclassified Level",
            };

            // Act
            var result = await _service.CreateNewAsync(duplicateLevel);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Null(result.Data);
        }

        [Fact]
        public async Task UpdateAsync_ValidData_UpdatesClassificationLevel()
        {
            // Arrange
            var levelToUpdate = _classificationLevels[0];
            var updateModel = new ClassificationLevelUpdateRequestModel
            {
                Id = levelToUpdate.Id,
                Name = "Unclassified - Updated",
                Description = "Updated description",
            };

            // Act
            var result = await _service.UpdateAsync(updateModel);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(updateModel.Name, result.Data.Name);
            Assert.Equal(updateModel.Description, result.Data.Description);

            // Verify in database
            var inDb = await _dbContext.ClassificationLevels.FindAsync(levelToUpdate.Id);
            Assert.NotNull(inDb);
            Assert.Equal(updateModel.Name, inDb.Name);
        }

        [Fact]
        public async Task UpdateAsync_DuplicateName_ReturnsFailure()
        {
            // Arrange
            var levelToUpdate = _classificationLevels[1];
            var updateModel = new ClassificationLevelUpdateRequestModel
            {
                Id = levelToUpdate.Id,
                Name = "Secret", // Already exists
                Description = levelToUpdate.Description,
            };

            // Act
            var result = await _service.UpdateAsync(updateModel);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Null(result.Data);
        }

        [Fact]
        public async Task DeleteAsync_ExistingId_DeletesClassificationLevel()
        {
            // Arrange
            var levelToDelete = _classificationLevels[0];

            // Act
            var result = await _service.DeleteAsync(levelToDelete.Id);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.True(result.Data);

            // Verify deleted
            var inDb = await _dbContext.ClassificationLevels.FindAsync(levelToDelete.Id);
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
