using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Pm.Core.Data;
using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Pm.Core.Services;
using Wx1.Unicorn.Api.Pm.Core.Services.Models.RequestModels;

namespace Wx1.Unicorn.Api.Pm.Tests.Services
{
    public class ProjectTypesServiceTests
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ProjectTypesService _service;
        private readonly List<ProjectType> _projectTypes;

        public ProjectTypesServiceTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _dbContext = new ApplicationDbContext(options);
            _service = new ProjectTypesService(_dbContext);

            // Setup test data
            _projectTypes = new List<ProjectType>
            {
                new ProjectType
                {
                    Id = Guid.NewGuid(),
                    Name = "Research",
                    Description = "Research and development projects",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
                new ProjectType
                {
                    Id = Guid.NewGuid(),
                    Name = "Infrastructure",
                    Description = "Infrastructure development projects",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
                new ProjectType
                {
                    Id = Guid.NewGuid(),
                    Name = "Training",
                    Description = "Training and education projects",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
            };

            _dbContext.ProjectTypes.AddRange(_projectTypes);
            _dbContext.SaveChanges();
        }

        [Fact]
        public async Task GetAllAsync_ReturnsAllProjectTypes()
        {
            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.True(result.IsSuccess);
            var projectTypes = result.Data.ToList();
            Assert.Equal(3, projectTypes.Count);
            Assert.Contains(projectTypes, pt => pt.Name == "Research");
            Assert.Contains(projectTypes, pt => pt.Name == "Infrastructure");
            Assert.Contains(projectTypes, pt => pt.Name == "Training");
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsProjectType()
        {
            // Arrange
            var expectedType = _projectTypes[0];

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
        public async Task CreateNewAsync_ValidData_CreatesProjectType()
        {
            // Arrange
            var newType = new ProjectTypeCreateRequestModel
            {
                Name = "New Type",
                Description = "Description",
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
            var inDb = await _dbContext.ProjectTypes.FindAsync(result.Data.Id);
            Assert.NotNull(inDb);
            Assert.Equal(newType.Name, inDb.Name);
        }

        [Fact]
        public async Task CreateNewAsync_DuplicateName_ReturnsFailure()
        {
            // Arrange
            var duplicateType = new ProjectTypeCreateRequestModel
            {
                Name = "Research", // Already exists
                Description = "Duplicate Research",
            };

            // Act
            var result = await _service.CreateNewAsync(duplicateType);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Null(result.Data);
        }

        [Fact]
        public async Task UpdateAsync_ValidData_UpdatesProjectType()
        {
            // Arrange
            var typeToUpdate = _projectTypes[0];
            var updateModel = new ProjectTypeUpdateRequestModel
            {
                Id = typeToUpdate.Id,
                Name = "Updated Research",
                Description = "Updated description",
            };

            // Act
            var result = await _service.UpdateAsync(updateModel);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(updateModel.Name, result.Data.Name);
            Assert.Equal(updateModel.Description, result.Data.Description);

            // Verify in database
            var inDb = await _dbContext.ProjectTypes.FindAsync(typeToUpdate.Id);
            Assert.NotNull(inDb);
            Assert.Equal(updateModel.Name, inDb.Name);
        }

        [Fact]
        public async Task UpdateAsync_DuplicateName_ReturnsFailure()
        {
            // Arrange
            var typeToUpdate = _projectTypes[1];
            var updateModel = new ProjectTypeUpdateRequestModel
            {
                Id = typeToUpdate.Id,
                Name = "Research", // Already exists
                Description = typeToUpdate.Description,
            };

            // Act
            var result = await _service.UpdateAsync(updateModel);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Null(result.Data);
        }

        [Fact]
        public async Task DeleteAsync_ExistingId_DeletesProjectType()
        {
            // Arrange
            var typeToDelete = _projectTypes[0];

            // Act
            var result = await _service.DeleteAsync(typeToDelete.Id);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.True(result.Data);

            // Verify deleted
            var inDb = await _dbContext.ProjectTypes.FindAsync(typeToDelete.Id);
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
