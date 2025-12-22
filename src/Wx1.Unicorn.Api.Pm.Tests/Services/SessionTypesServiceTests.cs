using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Pm.Core.Data;
using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Pm.Core.Services;
using Wx1.Unicorn.Api.Pm.Core.Services.Models.RequestModels;

namespace Wx1.Unicorn.Api.Pm.Tests.Services
{
    public class SessionTypesServiceTests
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly SessionTypeService _service;
        private readonly List<SessionType> _sessionTypes;

        public SessionTypesServiceTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _dbContext = new ApplicationDbContext(options);
            _service = new SessionTypeService(_dbContext);

            _sessionTypes = new List<SessionType>
            {
                new()
                {
                    Id = Guid.Parse("99999999-3333-3333-3333-333333333001"),
                    Name = "Briefing",
                    Description = "Informatie/briefing sessie",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
                new()
                {
                    Id = Guid.Parse("99999999-3333-3333-3333-333333333002"),
                    Name = "Workshop",
                    Description = "Interactieve werksessie",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
            };

            _dbContext.SessionTypes.AddRange(_sessionTypes);
            _dbContext.SaveChanges();
        }

        [Fact]
        public async Task GetAllAsync_ReturnsAllSessionTypes()
        {
            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.True(result.IsSuccess);
            var sessionTypes = result.Data.ToList();
            Assert.Equal(2, sessionTypes.Count);
            Assert.Contains(sessionTypes, st => st.Name == "Briefing");
            Assert.Contains(sessionTypes, st => st.Name == "Workshop");
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsSessionType()
        {
            // Arrange
            var expectedType = _sessionTypes[0];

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
        public async Task CreateNewAsync_ValidData_CreatesSessionType()
        {
            // Arrange
            var newType = new SessionTypeCreateRequestModel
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
            var inDb = await _dbContext.SessionTypes.FindAsync(result.Data.Id);
            Assert.NotNull(inDb);
            Assert.Equal(newType.Name, inDb.Name);
        }

        [Fact]
        public async Task CreateNewAsync_DuplicateName_ReturnsFailure()
        {
            // Arrange
            var duplicateType = new SessionTypeCreateRequestModel
            {
                Name = "Briefing", // Already exists
                Description = "Duplicate Briefing",
            };

            // Act
            var result = await _service.CreateNewAsync(duplicateType);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Null(result.Data);
        }

        [Fact]
        public async Task UpdateAsync_ValidData_UpdatesSessionType()
        {
            // Arrange
            var typeToUpdate = _sessionTypes[0];
            var updateModel = new SessionTypeUpdateRequestModel
            {
                Id = typeToUpdate.Id,
                Name = "Updated type",
                Description = "Updated description",
            };

            // Act
            var result = await _service.UpdateAsync(updateModel);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(updateModel.Name, result.Data.Name);
            Assert.Equal(updateModel.Description, result.Data.Description);

            // Verify in database
            var inDb = await _dbContext.SessionTypes.FindAsync(typeToUpdate.Id);
            Assert.NotNull(inDb);
            Assert.Equal(updateModel.Name, inDb.Name);
        }

        [Fact]
        public async Task UpdateAsync_DuplicateName_ReturnsFailure()
        {
            // Arrange
            var typeToUpdate = _sessionTypes[1];
            var updateModel = new SessionTypeUpdateRequestModel
            {
                Id = typeToUpdate.Id,
                Name = "Briefing", // Already exists
                Description = typeToUpdate.Description,
            };

            // Act
            var result = await _service.UpdateAsync(updateModel);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Null(result.Data);
        }

        [Fact]
        public async Task DeleteAsync_ExistingId_DeletesSessionType()
        {
            // Arrange
            var typeToDelete = _sessionTypes[0];

            // Act
            var result = await _service.DeleteAsync(typeToDelete.Id);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.True(result.Data);

            // Verify deleted
            var inDb = await _dbContext.SessionTypes.FindAsync(typeToDelete.Id);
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
