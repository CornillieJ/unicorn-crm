using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Crm.Core.Data;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared;

namespace Wx1.Unicorn.Api.Crm.Tests.Services;

public class DocumentsServiceTests
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IDocumentsService _service;
    private readonly List<Person> _people;
    private readonly List<DocumentType> _documentTypes;
    private readonly List<Document> _documents;

    public DocumentsServiceTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _dbContext = new ApplicationDbContext(options);
        var documentTypesService = new DocumentTypesService(_dbContext);
        _service = new DocumentsService(_dbContext, documentTypesService);

        // Setup test data
        _people =
        [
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
        ];

        _documentTypes =
        [
            new()
            {
                Id = Guid.NewGuid(),
                Name = "cv",
                Description = "Curriculum Vitae",
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Diploma",
                Description = "Officiele diplomas",
            },
        ];

        _documents =
        [
            new()
            {
                Id = Guid.NewGuid(),
                Name = "cv_person1",
                Description = "cv van Person1",
                DocumentUrl = "documents/cv1.pdf",
                ContentType = "application/pdf",
                PersonId = _people[0].Id,
                TypeId = _documentTypes[0].Id,
                CreatedAt = DateTime.UtcNow.AddDays(-30),
                UpdatedAt = DateTime.UtcNow.AddDays(-30),
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "diploma_person1",
                Description = "Diploma van Person1",
                DocumentUrl = "documents/diploma1.pdf",
                ContentType = "application/pdf",
                PersonId = _people[0].Id,
                TypeId = _documentTypes[1].Id,
                CreatedAt = DateTime.UtcNow.AddDays(-15),
                UpdatedAt = DateTime.UtcNow.AddDays(-15),
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "cv_person2",
                Description = "cv van Person2",
                DocumentUrl = "documents/cv2.pdf",
                ContentType = "application/pdf",
                PersonId = _people[1].Id,
                TypeId = _documentTypes[1].Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            },
        ];

        _dbContext.People.AddRange(_people);
        _dbContext.DocumentTypes.AddRange(_documentTypes);
        _dbContext.Documents.AddRange(_documents);
        _dbContext.SaveChanges();
    }

    #region GetAll
    [Fact]
    public async Task GetAllAsync_ReturnsAllDocuments()
    {
        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.True(result.IsSuccess);
        var documents = result.Data.ToList();
        Assert.Equal(3, documents.Count);
        Assert.Contains(documents, d => d.Id == _documents[0].Id);
        Assert.Contains(documents, d => d.Id == _documents[1].Id);
        Assert.Contains(documents, d => d.Id == _documents[2].Id);
    }
    #endregion

    #region GetById
    [Fact]
    public async Task GetByIdAsync_WithValidId_ReturnsDocument()
    {
        // Arrange
        var documentId = _documents[0].Id;

        // Act
        var result = await _service.GetByIdAsync(documentId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(_documents[0].Name, result.Data.Name);
        Assert.Equal(_people[0].Id, result.Data.PersonId);
        Assert.Equal(_documentTypes[0].Id, result.Data.TypeId);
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
    #endregion

    #region GetByPersonId
    [Fact]
    public async Task GetByPersonIdAsync_WithValidPersonId_ReturnsDocuments()
    {
        // Arrange
        var personId = _people[0].Id;

        // Act
        var result = await _service.GetByPersonIdAsync(personId);

        // Assert
        Assert.True(result.IsSuccess);
        var documents = result.Data.ToList();
        Assert.Equal(2, documents.Count);
        Assert.All(documents, d => Assert.Equal(personId, d.PersonId));
    }

    [Fact]
    public async Task GetByPersonIdAsync_WithNoDocuments_ReturnsEmptyList()
    {
        // Arrange
        var personWithNoDocuments = new Person
        {
            Id = Guid.NewGuid(),
            FirstName = "No",
            LastName = "Documents",
        };
        _dbContext.People.Add(personWithNoDocuments);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _service.GetByPersonIdAsync(personWithNoDocuments.Id);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Empty(result.Data);
    }
    #endregion

    #region GetByTypeId
    [Fact]
    public async Task GetByTypeIdAsync_WithValidTypeId_ReturnsDocuments()
    {
        // Arrange
        var typeId = _documentTypes[1].Id;

        // Act
        var result = await _service.GetByTypeIdAsync(typeId);

        // Assert
        Assert.True(result.IsSuccess);
        var documents = result.Data.ToList();
        Assert.Equal(2, documents.Count);
        Assert.All(documents, d => Assert.Equal(typeId, d.TypeId));
    }

    [Fact]
    public async Task GetByTypeIdAsync_WithNoMatchingDocuments_ReturnsEmptyList()
    {
        // Arrange
        var emptyTypeId = Guid.NewGuid();

        // Act
        var result = await _service.GetByTypeIdAsync(emptyTypeId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Empty(result.Data);
    }
    #endregion

    #region GetByTypeIds
    [Fact]
    public async Task GetByTypeIdsAsync_WithValidTypeIds_ReturnsDocuments()
    {
        // Arrange
        var typeIds = _documentTypes.Select(t => t.Id).ToList();

        // Act
        var result = await _service.GetByTypeIdsAsync(typeIds);

        // Assert
        Assert.True(result.IsSuccess);
        var documents = result.Data.ToList();
        Assert.Equal(3, documents.Count);
        Assert.All(documents, d => Assert.Contains(d.TypeId, typeIds));
    }

    [Fact]
    public async Task GetByTypeIdsAsync_WithEmptyTypeIds_ReturnsError()
    {
        // Arrange
        var emptyTypeIds = new List<Guid>();

        // Act
        var result = await _service.GetByTypeIdsAsync(emptyTypeIds);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Validation, result.ErrorType);
    }
    #endregion

    #region CreateNew
    [Fact]
    public async Task CreateNewAsync_WithValidData_CreatesDocument()
    {
        // Arrange
        var newDocument = new DocumentCreateRequestModel
        {
            Name = "cv_new",
            Description = "een nieuw cv",
            DocumentUrl = "documents/new_cv.pdf",
            ContentType = "application/pdf",
            PersonId = _people[1].Id,
            TypeId = _documentTypes[0].Id,
        };

        // Act
        var result = await _service.CreateNewAsync(newDocument);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("cv_new", result.Data.Name);
        Assert.Equal(_people[1].Id, result.Data.PersonId);
        Assert.Equal(_documentTypes[0].Id, result.Data.TypeId);

        // Verify in database
        var documentInDb = await _dbContext.Documents.FindAsync(result.Data.Id);
        Assert.NotNull(documentInDb);
        Assert.Equal("cv_new", documentInDb.Name);
    }

    [Fact]
    public async Task CreateNewAsync_WithInvalidPersonId_ReturnsError()
    {
        // Arrange
        var invalidDocument = new DocumentCreateRequestModel
        {
            Name = "Invalid Document",
            Description = "Document with invalid person ID",
            DocumentUrl = "documents/invalid.pdf",
            ContentType = "application/pdf",
            PersonId = Guid.NewGuid(),
            TypeId = _documentTypes[0].Id,
        };

        // Act
        var result = await _service.CreateNewAsync(invalidDocument);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.NotFound, result.ErrorType);
    }

    [Fact]
    public async Task CreateNewAsync_WithInvalidTypeId_ReturnsError()
    {
        // Arrange
        var invalidDocument = new DocumentCreateRequestModel
        {
            Name = "Invalid Type Document",
            Description = "Document with invalid type ID",
            DocumentUrl = "documents/invalid_type.pdf",
            ContentType = "application/pdf",
            PersonId = _people[0].Id,
            TypeId = Guid.NewGuid(), // Invalid type ID
        };

        // Act
        var result = await _service.CreateNewAsync(invalidDocument);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.NotFound, result.ErrorType);
    }
    #endregion

    #region Update
    [Fact]
    public async Task UpdateAsync_WithValidData_UpdatesDocument()
    {
        // Arrange
        var documentToUpdate = _documents[0];
        var updateModel = new DocumentUpdateRequestModel
        {
            Id = documentToUpdate.Id,
            Name = "updated_cv",
            Description = "Updated cv",
            PersonId = _people[1].Id, // Change person
            TypeId = _documentTypes[1].Id, // Change type
            DocumentUrl = documentToUpdate.DocumentUrl,
            ContentType = documentToUpdate.ContentType,
        };

        // Act
        var result = await _service.UpdateAsync(updateModel);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("updated_cv", result.Data.Name);
        Assert.Equal(_people[1].Id, result.Data.PersonId);
        Assert.Equal(_documentTypes[1].Id, result.Data.TypeId);

        // Verify in database
        var updatedInDb = await _dbContext.Documents.FindAsync(documentToUpdate.Id);
        Assert.Equal("updated_cv", updatedInDb.Name);
        Assert.Equal(_people[1].Id, updatedInDb.PersonId);
        Assert.Equal(_documentTypes[1].Id, updatedInDb.TypeId);
    }

    [Fact]
    public async Task UpdateAsync_WithNonExistentId_ReturnsNotFound()
    {
        // Arrange
        var updateModel = new DocumentUpdateRequestModel
        {
            Id = Guid.NewGuid(), // Non-existent ID
            Name = "Non-existent Document",
            Description = "This document doesn't exist",
            PersonId = _people[0].Id,
            TypeId = _documentTypes[0].Id,
            DocumentUrl = "documents/non_existent.pdf",
            ContentType = "application/pdf",
        };

        // Act
        var result = await _service.UpdateAsync(updateModel);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.NotFound, result.ErrorType);
    }
    #endregion

    #region Delete
    [Fact]
    public async Task DeleteAsync_WithValidId_DeletesDocument()
    {
        // Arrange
        var documentToDelete = _documents[0];

        // Act
        var result = await _service.DeleteAsync(documentToDelete.Id);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data);

        // Verify document is deleted
        var deletedDocument = await _dbContext.Documents.FindAsync(documentToDelete.Id);
        Assert.Null(deletedDocument);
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
    #endregion

    #region DoesEntityExist
    [Fact]
    public async Task DoesEntityExistAsync_WithExistingId_ReturnsTrue()
    {
        // Arrange
        var existingId = _documents[0].Id;

        // Act
        var result = await _service.DoesEntityExistAsync(existingId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data);
    }

    [Fact]
    public async Task DoesEntityExistAsync_WithNonExistingId_ReturnsFalse()
    {
        // Arrange
        var nonExistingId = Guid.NewGuid();

        // Act
        var result = await _service.DoesEntityExistAsync(nonExistingId);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.Data);
    }

    [Fact]
    public async Task DoesEntityExistAsync_WithNullId_ReturnsFalse()
    {
        // Act
        var result = await _service.DoesEntityExistAsync(null);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.Data);
    }
    #endregion
}
