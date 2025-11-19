using Moq;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Crm.Services;
using Wx1.Unicorn.Api.Crm.Services.Interfaces;
using Wx1.Unicorn.Api.Shared;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Tests.Services;

/// <summary>
/// Deze tests zijn vooral door AI, geen idee hoe ik hier aan moest beginnen om het filesysteem te mocken en files na te bootsen.
/// </summary>
public class FileServiceTests : IDisposable
{
    private readonly string _tempDir;
    private readonly string _originalDir;
    private readonly IFileService _fileService;

    public FileServiceTests()
    {
        // Setup test environment
        _tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(_tempDir);
        _originalDir = Directory.GetCurrentDirectory();
        Directory.SetCurrentDirectory(_tempDir);

        // Create wwwroot/Documents directory
        var documentsDir = Path.Combine(_tempDir, "wwwRoot", "Documents");
        Directory.CreateDirectory(documentsDir);

        // Setup mocks and dependencies
        var mockMapper = new Mock<IMapper<Document, DocumentDto>>();
        IFileSystem fileSystem = new FileSystem();
        _fileService = new FileService(mockMapper.Object, fileSystem);

        // Setup mock mapper to return a DocumentCreateRequestModel
        mockMapper
            .Setup(m => m.ToCreateRequestModel(It.IsAny<DocumentDto>()))
            .Returns(
                (DocumentDto dto) =>
                    new DocumentCreateRequestModel
                    {
                        Name = dto.Name,
                        Description = dto.Description,
                        PersonId = dto.PersonId,
                        TypeId = dto.TypeId,
                    }
            );
    }

    public void Dispose()
    {
        // Cleanup - restore original directory and delete temp directory
        Directory.SetCurrentDirectory(_originalDir);
        if (Directory.Exists(_tempDir))
        {
            try
            {
                Directory.Delete(_tempDir, true);
            }
            catch
            {
                // Ignore cleanup errors
            }
        }
    }

    #region SaveFileAndGetRequestModelAsync Tests

    [Fact]
    public async Task SaveFileAndGetRequestModelAsync_WithValidPdfFile_ReturnsSuccess()
    {
        // Arrange
        var dto = new DocumentDto
        {
            Name = "Test Document",
            Description = "Test Description",
            PersonId = Guid.NewGuid(),
            TypeId = Guid.NewGuid(),
        };

        // Create a PDF file in memory (PDF header: %PDF-1.4)
        var pdfContent = new byte[] { 0x25, 0x50, 0x44, 0x46, 0x2D, 0x31, 0x2E, 0x34 };
        using var stream = new MemoryStream(pdfContent);

        // Act
        var result = await _fileService.SaveFileAndGetRequestModelAsync(dto, stream);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Equal("Test Document", result.Data.Name);
        Assert.Equal("application/pdf", result.Data.ContentType);
        Assert.NotNull(result.Data.DocumentUrl);
        Assert.EndsWith(".pdf", result.Data.DocumentUrl);

        // Verify file was saved
        var fullPath = Path.Combine(Directory.GetCurrentDirectory(), result.Data.DocumentUrl);
        Assert.True(File.Exists(fullPath));
    }

    [Fact]
    public async Task SaveFileAndGetRequestModelAsync_WithNullDocument_ReturnsValidationError()
    {
        // Arrange
        using var stream = new MemoryStream(new byte[] { 1, 2, 3 });

        // Act
        var result = await _fileService.SaveFileAndGetRequestModelAsync(null, stream);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Validation, result.ErrorType);
    }

    [Fact]
    public async Task SaveFileAndGetRequestModelAsync_WithNullStream_ReturnsValidationError()
    {
        // Arrange
        var dto = new DocumentDto();

        // Act
        var result = await _fileService.SaveFileAndGetRequestModelAsync(dto, null);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Validation, result.ErrorType);
    }

    [Fact]
    public async Task SaveFileAndGetRequestModelAsync_WithUnrecognizedFileType_ReturnsValidationError()
    {
        // Arrange
        var dto = new DocumentDto();
        var invalidFileContent = new byte[] { 0x01, 0x02, 0x03, 0x04 };
        using var stream = new MemoryStream(invalidFileContent);

        // Act
        var result = await _fileService.SaveFileAndGetRequestModelAsync(dto, stream);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Validation, result.ErrorType);
    }

    #endregion

    #region GetReadOnlyStreamAsync Tests

    [Fact]
    public async Task GetReadOnlyStreamAsync_WithExistingFile_ReturnsStream()
    {
        // Arrange
        var testContent = "Test file content";
        var filePath = Path.Combine("wwwRoot", "Documents", "test.txt");
        var fullPath = Path.Combine(Directory.GetCurrentDirectory(), filePath);
        await File.WriteAllTextAsync(fullPath, testContent);

        // Act
        var result = await _fileService.GetReadOnlyStreamAsync(filePath);

        // Assert
        Assert.True(result.IsSuccess);
        using var reader = new StreamReader(result.Data);
        var content = await reader.ReadToEndAsync();
        Assert.Equal(testContent, content);
    }

    [Fact]
    public async Task GetReadOnlyStreamAsync_WithNonExistentFile_ReturnsNotFound()
    {
        // Act
        var result = await _fileService.GetReadOnlyStreamAsync("nonexistent/file.txt");

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.NotFound, result.ErrorType);
    }

    [Fact]
    public async Task GetReadOnlyStreamAsync_WithNullPath_ReturnsNotFound()
    {
        // Act
        var result = await _fileService.GetReadOnlyStreamAsync(null);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.NotFound, result.ErrorType);
    }

    #endregion

    #region DeleteFile Tests

    [Fact]
    public void DeleteFile_WithExistingFile_ReturnsSuccess()
    {
        // Arrange
        var filePath = Path.Combine("wwwRoot", "Documents", "to_delete.txt");
        var fullPath = Path.Combine(Directory.GetCurrentDirectory(), filePath);
        File.WriteAllText(fullPath, "Test content");
        Assert.True(File.Exists(fullPath));

        // Act
        var result = _fileService.DeleteFile(filePath);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data);
        Assert.False(File.Exists(fullPath));
    }

    [Fact]
    public void DeleteFile_WithNonExistentFile_ReturnsNotFound()
    {
        // Act
        var result = _fileService.DeleteFile("nonexistent/file.txt");

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.NotFound, result.ErrorType);
    }

    [Fact]
    public void DeleteFile_WithNullPath_ReturnsNotFound()
    {
        // Act
        var result = _fileService.DeleteFile(null);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.NotFound, result.ErrorType);
    }

    #endregion
}
