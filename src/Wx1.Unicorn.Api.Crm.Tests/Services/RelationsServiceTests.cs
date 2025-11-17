using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Crm.Tests.Services;

public class RelationsServiceTests
{
    private readonly ApplicationDbContext _dbContext;
    private readonly RelationsService _service;
    private readonly List<Person> _people;
    private readonly List<Relation> _relations;

    public RelationsServiceTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _dbContext = new ApplicationDbContext(options);

        // Setup test data
        _people = new List<Person>
        {
            new()
            {
                Id = Guid.NewGuid(),
                FirstName = "First 1",
                LastName = "Last 1",
            },
            new()
            {
                Id = Guid.NewGuid(),
                FirstName = "First 2",
                LastName = "Last 2",
            },
            new()
            {
                Id = Guid.NewGuid(),
                FirstName = "First 3",
                LastName = "Last 3",
            },
        };

        _relations = new List<Relation>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Person1 = _people[0],
                Person2 = _people[1],
            },
            new()
            {
                Id = Guid.NewGuid(),
                Person1 = _people[1],
                Person2 = _people[2],
            },
        };

        _dbContext.People.AddRange(_people);
        _dbContext.Relations.AddRange(_relations);
        _dbContext.SaveChanges();

        _service = new RelationsService(_dbContext);
    }

    #region Get All
    [Fact]
    public async Task GetAllAsync_ReturnsAllRelations()
    {
        // Act
        var result = await _service.GetAllAsync();
        var person1Id = _people[0].Id;
        var person2Id = _people[1].Id;
        var person3Id = _people[2].Id;

        // Assert
        Assert.True(result.IsSuccess);
        var relations = result.Data.ToList();
        Assert.Equal(2, relations.Count);
        Assert.Contains(relations, r => r.Person1Id == person1Id && r.Person2Id == person2Id);
        Assert.Contains(relations, r => r.Person1Id == person2Id && r.Person2Id == person3Id);
    }
    #endregion Get All

    #region Get By Id
    [Fact]
    public async Task GetByIdAsync_WithValidId_ReturnsRelation()
    {
        // Arrange
        var relationId = _relations[0].Id;

        // Act
        var result = await _service.GetByIdAsync(relationId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(_people[0].Id, result.Data.Person1.Id);
        Assert.Equal(_people[1].Id, result.Data.Person2.Id);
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


    #region Get All Relations Between People
    [Fact]
    public async Task GetAllRelationsBetweenPeopleAsync_WithExistingRelation_ReturnsRelations()
    {
        // Arrange
        var person1Id = _people[0].Id;
        var person2Id = _people[1].Id;

        // Act
        var result = await _service.GetAllRelationsBetweenPeopleAsync(person1Id, person2Id);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        var relations = result.Data.ToList();
        Assert.Single(relations);
        var relation = relations[0];
        Assert.True(
            (relation.Person1Id == person1Id && relation.Person2Id == person2Id)
                || (relation.Person1Id == person2Id && relation.Person2Id == person1Id)
        );
    }

    [Fact]
    public async Task GetAllRelationsBetweenPeopleAsync_WithNonExistentRelation_ReturnsEmptyCollection()
    {
        // Arrange
        var person1Id = _people[0].Id;
        var nonExistentPersonId = Guid.NewGuid();

        // Act
        var result = await _service.GetAllRelationsBetweenPeopleAsync(
            person1Id,
            nonExistentPersonId
        );

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Empty(result.Data);
    }

    [Fact]
    public async Task GetAllRelationsBetweenPeopleAsync_WithSamePersonIds_ReturnsEmptyCollection()
    {
        // Arrange
        var person1Id = _people[0].Id;

        // Act
        var result = await _service.GetAllRelationsBetweenPeopleAsync(person1Id, person1Id);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Empty(result.Data);
    }

    [Fact]
    public async Task GetAllRelationsBetweenPeopleAsync_WithReversedIds_ReturnsSameRelations()
    {
        // Arrange
        var person1Id = _people[0].Id;
        var person2Id = _people[1].Id;

        // Act
        var result1 = await _service.GetAllRelationsBetweenPeopleAsync(person1Id, person2Id);
        var result2 = await _service.GetAllRelationsBetweenPeopleAsync(person2Id, person1Id);
        var relations1 = result1.Data.ToList();
        var relations2 = result2.Data.ToList();

        // Assert
        Assert.True(result1.IsSuccess);
        Assert.True(result2.IsSuccess);

        Assert.Single(relations1);
        Assert.Single(relations2);
        Assert.Equal(relations1[0].Id, relations2[0].Id);
    }
    #endregion Get All Relations Between People


    #region Create New
    [Fact]
    public async Task CreateNewAsync_WithValidData_CreatesRelation()
    {
        // Arrange
        var newRelation = new RelationCreateRequestModel
        {
            Person1Id = _people[0].Id,
            Person2Id = _people[2].Id,
        };

        // Act
        var result = await _service.CreateNewAsync(newRelation);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(_people[0].Id, result.Data.Person1Id);
        Assert.Equal(_people[2].Id, result.Data.Person2Id);

        // Verify the relation was added to the database
        var relationInDb = await _dbContext.Relations.FirstOrDefaultAsync(r =>
            r.Id == result.Data.Id
        );

        Assert.NotNull(relationInDb);
    }

    [Fact]
    public async Task CreateNewAsync_WithDuplicateRelation_CreatesAnotherRelation()
    {
        // Arrange
        var duplicateRelation = new RelationCreateRequestModel
        {
            Person1Id = _relations[0].Person1Id,
            Person2Id = _relations[0].Person2Id,
        };

        // Act
        var result = await _service.CreateNewAsync(duplicateRelation);

        // Assert
        Assert.True(result.IsSuccess);

        // Verify the relation was added to the database
        var relationInDb = await _dbContext.Relations.FirstOrDefaultAsync(r =>
            r.Id == result.Data.Id
        );

        Assert.NotNull(relationInDb);
    }

    [Fact]
    public async Task CreateNewAsync_WithNonExistentPerson_ThrowsKeyNotFoundException()
    {
        // Arrange
        var invalidRelation = new RelationCreateRequestModel
        {
            Person1Id = Guid.NewGuid(), // Non-existent person
            Person2Id = _people[0].Id,
        };

        // Act
        var result = await _service.CreateNewAsync(invalidRelation);
        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.NotFound, result.ErrorType);
    }
    #endregion Create New

    #region Update
    [Fact]
    public async Task UpdateAsync_WithValidData_UpdatesRelation()
    {
        // Arrange
        var relation = _relations[0];
        var newPerson1Id = _people[0].Id;
        var newPerson2Id = _people[2].Id;
        var updateModel = new RelationUpdateRequestModel
        {
            Id = relation.Id,
            Person1Id = newPerson1Id,
            Person2Id = newPerson2Id,
        };

        // Act
        var result = await _service.UpdateAsync(updateModel);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(newPerson1Id, result.Data.Person1Id);
        Assert.Equal(newPerson2Id, result.Data.Person2Id);

        // Verify the update in the database
        var updatedRelation = await _dbContext.Relations.FindAsync(relation.Id);
        Assert.NotNull(updatedRelation);
    }

    #endregion Update

    #region Delete
    [Fact]
    public async Task DeleteAsync_WithValidId_DeletesRelation()
    {
        // Arrange
        var relationId = _relations[0].Id;
        var newRelation = new RelationCreateRequestModel
        {
            Person1Id = _people[0].Id,
            Person2Id = _people[2].Id,
        };
        var createResult = await _service.CreateNewAsync(newRelation);
        var createdRelation = await _dbContext.Relations.FindAsync(createResult.Data.Id);

        // Act
        var result = await _service.DeleteAsync(createResult.Data.Id);

        // Assert
        Assert.NotNull(createdRelation); // Verify the relation exists in the db
        Assert.True(result.IsSuccess);

        // Verify the relation was removed from the db
        var deletedRelation = await _dbContext.Relations.FindAsync(createResult.Data.Id);
        Assert.Null(deletedRelation);
    }

    [Fact]
    public async Task DeleteAsync_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var invalidId = Guid.NewGuid();

        // Act
        var result = await _service.DeleteAsync(invalidId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.NotFound, result.ErrorType);
    }
    #endregion Delete
}
