using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;

namespace Wx1.Unicorn.Api.Crm.Tests.Services
{
    public class OrganisationTypesServiceTests
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly OrganisationTypesService _service;
        private readonly List<OrganisationType> _organisationTypes;

        public OrganisationTypesServiceTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _dbContext = new ApplicationDbContext(options);
            _service = new OrganisationTypesService(_dbContext);

            // Setup test data
            _organisationTypes = new List<OrganisationType>
            {
                new OrganisationType
                {
                    Id = Guid.NewGuid(),
                    Name = "Defensie",
                    Description = "Nationaal defensie/leger",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
                new OrganisationType
                {
                    Id = Guid.NewGuid(),
                    Name = "Inlichtingendienst",
                    Description = "Inlichtingen- en veiligheidsdienst",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
                new OrganisationType
                {
                    Id = Guid.NewGuid(),
                    Name = "Dienstverlener",
                    Description = "Externe leverancier of contractant",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
            };

            _dbContext.OrganisationTypes.AddRange(_organisationTypes);
            _dbContext.SaveChanges();
        }

        [Fact]
        public async Task GetAllAsync_ReturnsAllOrganisationTypes()
        {
            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.True(result.IsSuccess);
            var organisationTypes = result.Data.ToList();
            Assert.Equal(3, organisationTypes.Count);
            Assert.Contains(organisationTypes, dt => dt.Name == "Defensie");
            Assert.Contains(organisationTypes, dt => dt.Name == "Inlichtingendienst");
            Assert.Contains(organisationTypes, dt => dt.Name == "Dienstverlener");
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsOrganisationType()
        {
            // Arrange
            var expectedType = _organisationTypes[0];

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
        public async Task CreateNewAsync_ValidData_CreatesOrganisationType()
        {
            // Arrange
            var newType = new OrganisationTypeCreateRequestModel
            {
                Name = "Nieuw Type",
                Description = "Beschrijving",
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
            var inDb = await _dbContext.OrganisationTypes.FindAsync(result.Data.Id);
            Assert.NotNull(inDb);
            Assert.Equal(newType.Name, inDb.Name);
        }

        [Fact]
        public async Task CreateNewAsync_DuplicateName_ReturnsFailure()
        {
            // Arrange
            var duplicateType = new OrganisationTypeCreateRequestModel
            {
                Name = "Defensie", // Already exists
                Description = "Duplicate Defensie",
            };

            // Act
            var result = await _service.CreateNewAsync(duplicateType);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Null(result.Data);
        }

        [Fact]
        public async Task UpdateAsync_ValidData_UpdatesOrganisationType()
        {
            // Arrange
            var typeToUpdate = _organisationTypes[0];
            var updateModel = new OrganisationTypeUpdateRequestModel
            {
                Id = typeToUpdate.Id,
                Name = "Updated Defensie",
                Description = "Updated description",
            };

            // Act
            var result = await _service.UpdateAsync(updateModel);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(updateModel.Name, result.Data.Name);
            Assert.Equal(updateModel.Description, result.Data.Description);

            // Verify in database
            var inDb = await _dbContext.OrganisationTypes.FindAsync(typeToUpdate.Id);
            Assert.NotNull(inDb);
            Assert.Equal(updateModel.Name, inDb.Name);
        }

        [Fact]
        public async Task UpdateAsync_DuplicateName_ReturnsFailure()
        {
            // Arrange
            var typeToUpdate = _organisationTypes[1];
            var updateModel = new OrganisationTypeUpdateRequestModel
            {
                Id = typeToUpdate.Id,
                Name = "Defensie", // Already exists
                Description = typeToUpdate.Description,
            };

            // Act
            var result = await _service.UpdateAsync(updateModel);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Null(result.Data);
        }

        [Fact]
        public async Task DeleteAsync_ExistingId_DeletesOrganisationType()
        {
            // Arrange
            var typeToDelete = _organisationTypes[0];

            // Act
            var result = await _service.DeleteAsync(typeToDelete.Id);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.True(result.Data);

            // Verify deleted
            var inDb = await _dbContext.OrganisationTypes.FindAsync(typeToDelete.Id);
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
