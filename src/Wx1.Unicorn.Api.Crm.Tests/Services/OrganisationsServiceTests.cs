using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared;

namespace Wx1.Unicorn.Api.Crm.Tests.Services;

public class OrganisationsServiceTests
{
    private readonly ApplicationDbContext _dbContext;
    private readonly OrganisationsService _service;
    private readonly List<Organisation> _organisations;
    private readonly List<OrganisationType> _organisationTypes;
    private readonly List<Country> _countries;

    public OrganisationsServiceTests()
    {
        //Setup inMemory db
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _dbContext = new ApplicationDbContext(options);

        //Setup test data
        _organisationTypes = new List<OrganisationType>
        {
            new()
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Name = "Defensie",
                Description = "Nationaal defensie/leger",
                CreatedAt = DateTime.UtcNow.AddDays(-30),
                UpdatedAt = DateTime.UtcNow.AddDays(-30),
            },
            new()
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Name = "Inlichtingendienst",
                Description = "Inlichtingen- en veiligheidsdienst",
                CreatedAt = DateTime.UtcNow.AddDays(-30),
                UpdatedAt = DateTime.UtcNow.AddDays(-30),
            },
        };

        _countries = new List<Country>
        {
            new()
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                Name = "Belgium",
                Abbreviation = "BE",
                CreatedAt = DateTime.UtcNow.AddDays(-30),
                UpdatedAt = DateTime.UtcNow.AddDays(-30),
            },
            new()
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                Name = "Netherlands",
                Abbreviation = "NL",
                CreatedAt = DateTime.UtcNow.AddDays(-30),
                UpdatedAt = DateTime.UtcNow.AddDays(-30),
            },
        };

        _organisations = new List<Organisation>
        {
            new()
            {
                Id = Guid.Parse("672a4ca5-b2a7-43ef-a97c-df104b185051"),
                Name = "Belgian Defense",
                Description = "Belgian military organization",
                TypeId = _organisationTypes[0].Id,
                CountryId = _countries[0].Id,
                CreatedAt = DateTime.UtcNow.AddDays(-10),
                UpdatedAt = DateTime.UtcNow.AddDays(-10),
            },
            new()
            {
                Id = Guid.Parse("75378667-821d-47ba-80c8-a355aef8cb02"),
                Name = "Dutch Intelligence",
                Description = "Dutch intelligence service",
                TypeId = _organisationTypes[1].Id,
                CountryId = _countries[1].Id,
                CreatedAt = DateTime.UtcNow.AddDays(-10),
                UpdatedAt = DateTime.UtcNow.AddDays(-10),
            },
        };

        //Add test data to inMemory db
        _dbContext.OrganisationTypes.AddRange(_organisationTypes);
        _dbContext.Countries.AddRange(_countries);
        _dbContext.Organisations.AddRange(_organisations);
        _dbContext.SaveChanges();

        //Create service
        var organisationTypesService = new OrganisationTypesService(_dbContext);
        _service = new OrganisationsService(_dbContext, organisationTypesService);
    }

    #region Get All
    [Fact]
    public async Task GetAllAsync_ReturnsAllOrganisations()
    {
        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.True(result.IsSuccess);
        var organisations = result.Data.ToList();
        Assert.Equal(2, organisations.Count);
        Assert.Contains(organisations, o => o.Name == "Belgian Defense");
        Assert.Contains(organisations, o => o.Name == "Dutch Intelligence");
    }
    #endregion Get All

    #region Get By Id
    [Fact]
    public async Task GetByIdAsync_WithValidId_ReturnsOrganisation()
    {
        // Arrange
        var organisationId = _organisations[0].Id;

        // Act
        var result = await _service.GetByIdAsync(organisationId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("Belgian Defense", result.Data.Name);
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_IncludesType()
    {
        // Arrange
        var organisationId = _organisations[0].Id;

        // Act
        var result = await _service.GetByIdAsync(organisationId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data.Type);
        Assert.Equal(_organisationTypes[0].Id, result.Data.Type.Id);
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_IncludesCountry()
    {
        // Arrange
        var organisationId = _organisations[0].Id;

        // Act
        var result = await _service.GetByIdAsync(organisationId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data.Country);
        Assert.Equal(_countries[0].Id, result.Data.Country.Id);
    }

    [Fact]
    public async Task GetByIdAsync_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var invalidId = Guid.NewGuid();

        // Act
        var result = await _service.GetByIdAsync(invalidId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.NotFound, result.ErrorType);
    }
    #endregion Get By Id

    #region Create
    [Fact]
    public async Task CreateNewAsync_WithValidData_CreatesOrganisation()
    {
        // Arrange
        var newOrganisation = new OrganisationCreateRequestModel
        {
            Name = "New Organisation",
            Description = "A new organisation",
            TypeId = _organisationTypes[0].Id,
            CountryId = _countries[0].Id,
        };

        // Act
        var result = await _service.CreateNewAsync(newOrganisation);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("New Organisation", result.Data.Name);

        // Verify the organisation was added to the database
        var organisationInDb = await _dbContext.Organisations.FirstOrDefaultAsync(o =>
            o.Name == "New Organisation"
        );
        Assert.NotNull(organisationInDb);
    }

    [Fact]
    public async Task CreateNewAsync_WithValidDataWithoutCountry_CreatesOrganisation()
    {
        // Arrange
        var newOrganisation = new OrganisationCreateRequestModel
        {
            Name = "New Organisation Without Country",
            Description = "A new organisation without country",
            TypeId = _organisationTypes[0].Id,
            CountryId = null,
        };

        // Act
        var result = await _service.CreateNewAsync(newOrganisation);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("New Organisation Without Country", result.Data.Name);
        Assert.Null(result.Data.CountryId);
    }

    [Fact]
    public async Task CreateNewAsync_WithDuplicateName_ReturnsConflict()
    {
        // Arrange
        var duplicateOrganisation = new OrganisationCreateRequestModel
        {
            Name = "Belgian Defense",
            Description = "Duplicate",
            TypeId = _organisationTypes[0].Id,
        };

        // Act
        var result = await _service.CreateNewAsync(duplicateOrganisation);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Conflict, result.ErrorType);
    }

    [Fact]
    public async Task CreateNewAsync_WithInvalidTypeId_ReturnsNotFound()
    {
        // Arrange
        var newOrganisation = new OrganisationCreateRequestModel
        {
            Name = "New Organisation",
            Description = "A new organisation",
            TypeId = Guid.NewGuid(),
        };

        // Act
        var result = await _service.CreateNewAsync(newOrganisation);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.NotFound, result.ErrorType);
    }

    [Fact]
    public async Task CreateNewAsync_WithInvalidCountryId_ReturnsNotFound()
    {
        // Arrange
        var newOrganisation = new OrganisationCreateRequestModel
        {
            Name = "New Organisation",
            Description = "A new organisation",
            TypeId = _organisationTypes[0].Id,
            CountryId = Guid.NewGuid(),
        };

        // Act
        var result = await _service.CreateNewAsync(newOrganisation);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.NotFound, result.ErrorType);
    }
    #endregion Create

    #region Update
    [Fact]
    public async Task UpdateAsync_WithValidData_UpdatesOrganisation()
    {
        // Arrange
        var organisation = _organisations[0];
        var updateModel = new OrganisationUpdateRequestModel
        {
            Id = organisation.Id,
            Name = "Updated Organisation",
            Description = "Updated description",
            TypeId = _organisationTypes[0].Id,
            CountryId = _countries[0].Id,
        };

        // Act
        var result = await _service.UpdateAsync(updateModel);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("Updated Organisation", result.Data.Name);

        // Verify the update in the database
        var updatedOrganisation = await _dbContext.Organisations.FindAsync(organisation.Id);
        Assert.Equal("Updated Organisation", updatedOrganisation?.Name);
    }

    [Fact]
    public async Task UpdateAsync_WithDuplicateName_ReturnsConflict()
    {
        // Arrange
        var organisation = _organisations[0];
        var updateModel = new OrganisationUpdateRequestModel
        {
            Id = organisation.Id,
            Name = "Dutch Intelligence",
            Description = organisation.Description,
            TypeId = organisation.TypeId,
            CountryId = organisation.CountryId,
        };

        // Act
        var result = await _service.UpdateAsync(updateModel);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Conflict, result.ErrorType);
    }

    [Fact]
    public async Task UpdateAsync_WithNonExistentId_ReturnsNotFoundResult()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();
        var updateModel = new OrganisationUpdateRequestModel
        {
            Id = nonExistentId,
            Name = "New Name",
            Description = "New description",
            TypeId = _organisationTypes[0].Id,
        };

        // Act
        var result = await _service.UpdateAsync(updateModel);
        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.NotFound, result.ErrorType);
    }

    [Fact]
    public async Task UpdateAsync_WithInvalidTypeId_ReturnsNotFound()
    {
        // Arrange
        var organisation = _organisations[0];
        var updateModel = new OrganisationUpdateRequestModel
        {
            Id = organisation.Id,
            Name = "Updated Organisation",
            Description = "Updated description",
            TypeId = Guid.NewGuid(),
        };

        // Act
        var result = await _service.UpdateAsync(updateModel);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.NotFound, result.ErrorType);
    }
    #endregion Update

    #region Delete
    [Fact]
    public async Task DeleteAsync_WithValidId_DeletesOrganisation()
    {
        // Arrange
        var organisation = _organisations[0];
        var organisationId = organisation.Id;

        // Act
        var result = await _service.DeleteAsync(organisationId);

        // Assert
        Assert.True(result.IsSuccess);

        // Verify the organisation was removed from the database
        var deletedOrganisation = await _dbContext.Organisations.FindAsync(organisationId);
        Assert.Null(deletedOrganisation);
    }

    [Fact]
    public async Task DeleteAsync_WithNonExistentId_ReturnsNotFound()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var result = await _service.DeleteAsync(nonExistentId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.NotFound, result.ErrorType);
    }
    #endregion Delete

    #region Get By Organisation Type Id
    [Fact]
    public async Task GetOrganisationsByOrganisationTypeIdAsync_WithValidTypeId_ReturnsOrganisations()
    {
        // Arrange
        var organisationTypeId = _organisationTypes[0].Id;

        // Act
        var result = await _service.GetOrganisationsByOrganisationTypeIdAsync(organisationTypeId);

        // Assert
        Assert.True(result.IsSuccess);
        var organisations = result.Data.ToList();
        Assert.Single(organisations);
        Assert.Contains(organisations, o => o.Name == "Belgian Defense");
    }

    [Fact]
    public async Task GetOrganisationsByOrganisationTypeIdAsync_WithInvalidTypeId_ReturnsNotFound()
    {
        // Arrange
        var invalidTypeId = Guid.NewGuid();

        // Act
        var result = await _service.GetOrganisationsByOrganisationTypeIdAsync(invalidTypeId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.NotFound, result.ErrorType);
    }
    #endregion Get By Organisation Type Id
}

