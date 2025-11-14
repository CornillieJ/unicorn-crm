using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared;

namespace Wx1.Unicorn.Api.Crm.Tests.Services;

public class PositionsServiceTests
{
    private readonly ApplicationDbContext _dbContext;
    private readonly PositionsService _service;
    private readonly List<Position> _positions;

    public PositionsServiceTests()
    {
        //Setup inMemory db
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _dbContext = new ApplicationDbContext(options);

        //Setup test data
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

        _positions = new List<Position>
        {
            new()
            {
                Id = Guid.Parse("672a4ca5-b2a7-43ef-a97c-df104b185051"),
                Title = "Notulist",
                People = new List<Person> { people[0], people[1] },
            },
            new()
            {
                Id = Guid.Parse("75378667-821d-47ba-80c8-a355aef8cb02"),
                Title = "Security Specialist",
                People = new List<Person> { people[0] },
            },
        };

        //Add test data to inMemory db
        _dbContext.People.AddRange(people);
        _dbContext.Positions.AddRange(_positions);
        _dbContext.SaveChanges();

        //Create service
        _service = new PositionsService(_dbContext);
    }

    #region Get All
    [Fact]
    public async Task GetAllAsync_ReturnsAllPositions()
    {
        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.True(result.IsSuccess);
        var positions = result.Data.ToList();
        Assert.Equal(2, positions.Count);
        Assert.Contains(positions, p => p.Title == "Notulist");
        Assert.Contains(positions, p => p.Title == "Security Specialist");
    }
    #endregion Get All

    #region Get By Id
    [Fact]
    public async Task GetByIdAsync_WithValidId_ReturnsPosition()
    {
        // Arrange
        var positionId = _positions[0].Id;

        // Act
        var result = await _service.GetByIdAsync(positionId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("Notulist", result.Data.Title);
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_IncludesPeople()
    {
        // Arrange
        var positionId = _positions[0].Id;
        var people = _positions[0].People;

        // Act
        var result = await _service.GetByIdAsync(positionId);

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
    public async Task CreateNewAsync_WithValidData_CreatesPosition()
    {
        // Arrange
        var newPosition = new PositionCreateRequestModel { Title = "Tester" };

        // Act
        var result = await _service.CreateNewAsync(newPosition);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("Tester", result.Data.Title);

        // Verify the position was added to the database
        var positionInDb = await _dbContext.Positions.FirstOrDefaultAsync(p => p.Title == "Tester");
        Assert.NotNull(positionInDb);
    }

    [Fact]
    public async Task CreateNewAsync_WithDuplicateTitle_ReturnsConflict()
    {
        // Arrange
        var duplicatePosition = new PositionCreateRequestModel { Title = "Notulist" };

        // Act
        var result = await _service.CreateNewAsync(duplicatePosition);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Conflict, result.ErrorType);
    }
    #endregion Create

    #region Update
    [Fact]
    public async Task UpdateAsync_WithValidData_UpdatesPosition()
    {
        // Arrange
        var position = _positions[0];
        var updateModel = new PositionUpdateRequestModel
        {
            Id = position.Id,
            Title = "New Position",
        };

        // Act
        var result = await _service.UpdateAsync(updateModel);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("New Position", result.Data.Title);

        // Verify the update in the database
        var updatedPosition = await _dbContext.Positions.FindAsync(position.Id);
        Assert.Equal("New Position", updatedPosition?.Title);
    }

    [Fact]
    public async Task UpdateAsync_WithDuplicateTitle_ReturnsConflict()
    {
        // Arrange
        var position = _positions[0];
        var updateModel = new PositionUpdateRequestModel
        {
            Id = position.Id,
            Title = "Security Specialist",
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
        var updateModel = new PositionUpdateRequestModel
        {
            Id = nonExistentId,
            Title = "New Title",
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
    public async Task DeleteAsync_WithValidId_DeletesPosition()
    {
        // Arrange
        var position = _positions[0];
        var positionId = position.Id;

        // Act
        var result = await _service.DeleteAsync(positionId);

        // Assert
        Assert.True(result.IsSuccess);

        // Verify the position was removed from the database
        var deletedPosition = await _dbContext.Positions.FindAsync(positionId);
        Assert.Null(deletedPosition);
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
