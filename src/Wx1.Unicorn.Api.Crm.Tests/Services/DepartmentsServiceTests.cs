using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared;

namespace Wx1.Unicorn.Api.Crm.Tests.Services;

public class DepartmentsServiceTests
{
    private readonly ApplicationDbContext _dbContext;
    private readonly DepartmentsService _service;
    private readonly List<Department> _departments;
    private readonly List<Organisation> _organisations;

    public DepartmentsServiceTests()
    {
        //Setup inMemory db
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _dbContext = new ApplicationDbContext(options);

        //Setup test data
        var organisationTypes = new List<OrganisationType>
        {
            new()
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Name = "Defensie",
                Description = "Nationaal defensie/leger",
                CreatedAt = DateTime.UtcNow.AddDays(-30),
                UpdatedAt = DateTime.UtcNow.AddDays(-30),
            },
        };

        _organisations = new List<Organisation>
        {
            new()
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Name = "Belgian Defense",
                Description = "Belgian military organization",
                TypeId = organisationTypes[0].Id,
                CreatedAt = DateTime.UtcNow.AddDays(-10),
                UpdatedAt = DateTime.UtcNow.AddDays(-10),
            },
            new()
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                Name = "Dutch Intelligence",
                Description = "Dutch intelligence service",
                TypeId = organisationTypes[0].Id,
                CreatedAt = DateTime.UtcNow.AddDays(-10),
                UpdatedAt = DateTime.UtcNow.AddDays(-10),
            },
        };

        var people = new List<Person>
        {
            new()
            {
                Id = Guid.NewGuid(),
                FirstName = "FirstName",
                LastName = "LastName",
            },
            new()
            {
                Id = Guid.NewGuid(),
                FirstName = "FirstName 2",
                LastName = "LastName 2",
            },
        };

        _departments = new List<Department>
        {
            new()
            {
                Id = Guid.Parse("672a4ca5-b2a7-43ef-a97c-df104b185051"),
                Name = "IT Department",
                Description = "Information Technology",
                Street = "Main Street",
                Number = "123",
                PostalCode = "1000",
                City = "Brussels",
                OrganisationId = _organisations[0].Id,
                People = new List<Person> { people[0], people[1] },
                CreatedAt = DateTime.UtcNow.AddDays(-5),
                UpdatedAt = DateTime.UtcNow.AddDays(-5),
            },
            new()
            {
                Id = Guid.Parse("75378667-821d-47ba-80c8-a355aef8cb02"),
                Name = "Security Department",
                Description = "Security and Safety",
                Street = "Security Avenue",
                Number = "456",
                PostalCode = "2000",
                City = "Antwerp",
                OrganisationId = _organisations[1].Id,
                People = new List<Person> { people[0] },
                CreatedAt = DateTime.UtcNow.AddDays(-5),
                UpdatedAt = DateTime.UtcNow.AddDays(-5),
            },
        };

        //Add test data to inMemory db
        _dbContext.OrganisationTypes.AddRange(organisationTypes);
        _dbContext.Organisations.AddRange(_organisations);
        _dbContext.People.AddRange(people);
        _dbContext.Departments.AddRange(_departments);
        _dbContext.SaveChanges();

        //Create service
        var pointsOfContactService = new PointsOfContactService(_dbContext);
        _service = new DepartmentsService(_dbContext, pointsOfContactService);
    }

    #region Get All
    [Fact]
    public async Task GetAllAsync_ReturnsAllDepartments()
    {
        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.True(result.IsSuccess);
        var departments = result.Data.ToList();
        Assert.Equal(2, departments.Count);
        Assert.Contains(departments, d => d.Name == "IT Department");
        Assert.Contains(departments, d => d.Name == "Security Department");
    }
    #endregion Get All

    #region Get By Id
    [Fact]
    public async Task GetByIdAsync_WithValidId_ReturnsDepartment()
    {
        // Arrange
        var departmentId = _departments[0].Id;

        // Act
        var result = await _service.GetByIdAsync(departmentId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("IT Department", result.Data.Name);
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_IncludesPeople()
    {
        // Arrange
        var departmentId = _departments[0].Id;
        var people = _departments[0].People;

        // Act
        var result = await _service.GetByIdAsync(departmentId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(people, result.Data.People);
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
    public async Task CreateNewAsync_WithValidData_CreatesDepartment()
    {
        // Arrange
        var newDepartment = new DepartmentCreateRequestModel
        {
            Name = "HR Department",
            Description = "Human Resources",
            Street = "HR Street",
            Number = "789",
            PostalCode = "3000",
            City = "Ghent",
            OrganisationId = _organisations[0].Id,
        };

        // Act
        var result = await _service.CreateNewAsync(newDepartment);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("HR Department", result.Data.Name);

        // Verify the department was added to the database
        var departmentInDb = await _dbContext.Departments.FirstOrDefaultAsync(d =>
            d.Name == "HR Department"
        );
        Assert.NotNull(departmentInDb);
    }

    [Fact]
    public async Task CreateNewAsync_WithDuplicateName_ReturnsConflict()
    {
        // Arrange
        var duplicateDepartment = new DepartmentCreateRequestModel
        {
            Name = "IT Department",
            Description = "Duplicate",
            Street = "Street",
            Number = "1",
            PostalCode = "1000",
            City = "City",
            OrganisationId = _organisations[0].Id,
        };

        // Act
        var result = await _service.CreateNewAsync(duplicateDepartment);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Conflict, result.ErrorType);
    }
    #endregion Create

    #region Update
    [Fact]
    public async Task UpdateAsync_WithValidData_UpdatesDepartment()
    {
        // Arrange
        var department = _departments[0];
        var updateModel = new DepartmentUpdateRequestModel
        {
            Id = department.Id,
            Name = "Updated IT Department",
            Description = "Updated description",
            Street = "Updated Street",
            Number = "999",
            PostalCode = "9999",
            City = "Updated City",
            OrganisationId = _organisations[0].Id,
        };

        // Act
        var result = await _service.UpdateAsync(updateModel);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("Updated IT Department", result.Data.Name);

        // Verify the update in the database
        var updatedDepartment = await _dbContext.Departments.FindAsync(department.Id);
        Assert.Equal("Updated IT Department", updatedDepartment?.Name);
    }

    [Fact]
    public async Task UpdateAsync_WithDuplicateName_ReturnsConflict()
    {
        // Arrange
        var department = _departments[0];
        var updateModel = new DepartmentUpdateRequestModel
        {
            Id = department.Id,
            Name = "Security Department",
            Description = department.Description,
            Street = department.Street,
            Number = department.Number,
            PostalCode = department.PostalCode,
            City = department.City,
            OrganisationId = department.OrganisationId,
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
        var updateModel = new DepartmentUpdateRequestModel
        {
            Id = nonExistentId,
            Name = "New Department",
            Description = "New description",
            Street = "Street",
            Number = "1",
            PostalCode = "1000",
            City = "City",
            OrganisationId = _organisations[0].Id,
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
    public async Task DeleteAsync_WithValidId_DeletesDepartment()
    {
        // Arrange
        var department = _departments[0];
        var departmentId = department.Id;

        // Act
        var result = await _service.DeleteAsync(departmentId);

        // Assert
        Assert.True(result.IsSuccess);

        // Verify the department was removed from the database
        var deletedDepartment = await _dbContext.Departments.FindAsync(departmentId);
        Assert.Null(deletedDepartment);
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
}
