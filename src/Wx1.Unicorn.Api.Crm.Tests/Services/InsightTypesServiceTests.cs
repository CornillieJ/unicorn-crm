using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;

namespace Wx1.Unicorn.Api.Crm.Tests.Services
{
    public class InsightTypesServiceTests : IDisposable
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly InsightTypesService _service;
        private readonly List<InsightType> _testInsightTypes;

        public InsightTypesServiceTests()
        {
            // Setup in-memory database
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _dbContext = new ApplicationDbContext(options);
            _service = new InsightTypesService(_dbContext);

            // Setup test data
            _testInsightTypes = new List<InsightType>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Notitie",
                    Description = "Algemene notitie",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Risico",
                    Description = "Risico gerelateerde informatie",
                    CreatedAt = DateTime.UtcNow.AddDays(-15),
                    UpdatedAt = DateTime.UtcNow.AddDays(-15),
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Voorkeur",
                    Description = "Voorkeuren",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                },
            };

            _dbContext.InsightTypes.AddRange(_testInsightTypes);
            _dbContext.SaveChanges();
        }

        [Fact]
        public async Task GetAllAsync_ReturnsAllInsightTypes()
        {
            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.True(result.IsSuccess);
            var insightTypes = result.Data.ToList();
            Assert.Equal(3, insightTypes.Count);
            Assert.Contains(insightTypes, dt => dt.Name == "Notitie");
            Assert.Contains(insightTypes, dt => dt.Name == "Risico");
            Assert.Contains(insightTypes, dt => dt.Name == "Voorkeur");
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsInsightType()
        {
            // Arrange
            var expectedType = _testInsightTypes[0];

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
        public async Task CreateNewAsync_ValidData_CreatesInsightType()
        {
            // Arrange
            var newType = new InsightTypeCreateRequestModel
            {
                Name = "Allergie",
                Description = "Allergieën",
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
            var inDb = await _dbContext.InsightTypes.FindAsync(result.Data.Id);
            Assert.NotNull(inDb);
            Assert.Equal(newType.Name, inDb.Name);
        }

        [Fact]
        public async Task CreateNewAsync_DuplicateName_ReturnsFailure()
        {
            // Arrange
            var duplicateType = new InsightTypeCreateRequestModel
            {
                Name = "Notitie", // Already exists
                Description = "Duplicate Notitie",
            };

            // Act
            var result = await _service.CreateNewAsync(duplicateType);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Null(result.Data);
        }

        [Fact]
        public async Task UpdateAsync_ValidData_UpdatesInsightType()
        {
            // Arrange
            var typeToUpdate = _testInsightTypes[0];
            var updateModel = new InsightTypeUpdateRequestModel
            {
                Id = typeToUpdate.Id,
                Name = "Updated Notitie",
                Description = "Updated description",
            };

            // Act
            var result = await _service.UpdateAsync(updateModel);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(updateModel.Name, result.Data.Name);
            Assert.Equal(updateModel.Description, result.Data.Description);

            // Verify in database
            var inDb = await _dbContext.InsightTypes.FindAsync(typeToUpdate.Id);
            Assert.NotNull(inDb);
            Assert.Equal(updateModel.Name, inDb.Name);
        }

        [Fact]
        public async Task UpdateAsync_DuplicateName_ReturnsFailure()
        {
            // Arrange
            var typeToUpdate = _testInsightTypes[0];
            var updateModel = new InsightTypeUpdateRequestModel
            {
                Id = typeToUpdate.Id,
                Name = "Voorkeur", // Already exists
                Description = typeToUpdate.Description,
            };

            // Act
            var result = await _service.UpdateAsync(updateModel);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Null(result.Data);
        }

        [Fact]
        public async Task DeleteAsync_ExistingId_DeletesInsightType()
        {
            // Arrange
            var typeToDelete = _testInsightTypes[0];

            // Act
            var result = await _service.DeleteAsync(typeToDelete.Id);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.True(result.Data);

            // Verify deleted
            var inDb = await _dbContext.InsightTypes.FindAsync(typeToDelete.Id);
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
