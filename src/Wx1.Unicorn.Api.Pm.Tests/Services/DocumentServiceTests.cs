using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Pm.Core.Data;
using Wx1.Unicorn.Api.Pm.Core.Entities;
using Wx1.Unicorn.Api.Pm.Core.Services;
using Wx1.Unicorn.Api.Pm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Pm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared;

namespace Wx1.Unicorn.Api.Pm.Tests.Services
{
    public class DocumentServiceTests
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IDocumentsService _service;
        private readonly List<DocumentType> _documentTypes;
        private readonly List<Document> _documents;

        public DocumentServiceTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _dbContext = new ApplicationDbContext(options);
            var documentTypeService = new DocumentTypesService(_dbContext);
            _service = new DocumentsService(_dbContext, documentTypeService);

            _documentTypes =
            [
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Officieel document",
                    Description = "Officieel document",
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Overige",
                    Description = "Overige",
                },
            ];
            _documents =
            [
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Projectbeschrijving",
                    Description = "beschrijving van een project",
                    DocumentUrl = "documents/project.pdf",
                    ContentType = "application/pdf",
                    TypeId = _documentTypes[0].Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "MeetingSamenvatting",
                    Description = "Sammenvatting van een meeting",
                    DocumentUrl = "documents/meeting.pdf",
                    ContentType = "application/pdf",
                    TypeId = _documentTypes[0].Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-15),
                    UpdatedAt = DateTime.UtcNow.AddDays(-15),
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "affiche",
                    Description = "Affiche van het evenement",
                    DocumentUrl = "documents/affiche.pdf",
                    ContentType = "application/pdf",
                    TypeId = _documentTypes[1].Id,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                },
            ];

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
                Name = "sammenvatting_new",
                Description = "een nieuwe sammenvatting",
                DocumentUrl = "documents/new_samenvatting.pdf",
                ContentType = "application/pdf",
                TypeId = _documentTypes[0].Id,
            };

            // Act
            var result = await _service.CreateNewAsync(newDocument);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("sammenvatting_new", result.Data.Name);
            Assert.Equal(_documentTypes[0].Id, result.Data.TypeId);

            // Verify in database
            var documentInDb = await _dbContext.Documents.FindAsync(result.Data.Id);
            Assert.NotNull(documentInDb);
            Assert.Equal("sammenvatting_new", documentInDb.Name);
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
                Name = "updated_beschrijving",
                Description = "Updated beschrijving",
                TypeId = _documentTypes[1].Id, // Change type
                DocumentUrl = documentToUpdate.DocumentUrl,
                ContentType = documentToUpdate.ContentType,
            };

            // Act
            var result = await _service.UpdateAsync(updateModel);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("updated_beschrijving", result.Data.Name);
            Assert.Equal(_documentTypes[1].Id, result.Data.TypeId);

            // Verify in database
            var updatedInDb = await _dbContext.Documents.FindAsync(documentToUpdate.Id);
            Assert.Equal("updated_beschrijving", updatedInDb.Name);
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
}
