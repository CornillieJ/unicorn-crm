using Microsoft.AspNetCore.Mvc;
using Moq;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Controllers;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Crm.Tests.Controllers;

public class LicensePlatesControllerTests
{
    private readonly Mock<ILicensePlatesService> _serviceMock;
    private readonly Mock<IMapper<LicensePlate, LicensePlateDto>> _mapperMock;
    private readonly LicensePlatesController _controller;

    public LicensePlatesControllerTests()
    {
        _serviceMock = new Mock<ILicensePlatesService>();
        _mapperMock = new Mock<IMapper<LicensePlate, LicensePlateDto>>();
        _controller = new LicensePlatesController(_serviceMock.Object, _mapperMock.Object);
    }

    [Fact]
    public async Task GetAll_ReturnsOkResult_WithMappedLicensePlates()
    {
        // Arrange
        var licensePlates = new List<LicensePlate>
        {
            new() { Id = Guid.Parse("09ae5103-853b-4302-a887-f1b7404b2618"), Plate = "ABC-123" },
            new() { Id = Guid.Parse("1bf5353d-4fa2-41a3-87a6-8aacec9ac01a"), Plate = "DEF-456" },
        };
        var licensePlateDtos = new List<LicensePlateDto>
        {
            new() { Id = licensePlates[0].Id, Plate = "ABC-123" },
            new() { Id = licensePlates[1].Id, Plate = "DEF-456" },
        };
        var resultModel = ResultModel<IEnumerable<LicensePlate>>.Success(licensePlates);

        _serviceMock.Setup(s => s.GetAllAsync()).ReturnsAsync(resultModel);
        _mapperMock.Setup(m => m.ToDto(licensePlates)).Returns(licensePlateDtos);

        // Act
        var result = await _controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(licensePlateDtos, okResult.Value);
    }

    [Fact]
    public async Task GetById_ValidId_ReturnsOkResult_WithMappedLicensePlate()
    {
        // Arrange
        var id = Guid.NewGuid();
        var licensePlate = new LicensePlate { Id = id, Plate = "ABC-123" };
        var licensePlateDto = new LicensePlateDto { Id = id, Plate = "ABC-123" };
        var resultModel = ResultModel<LicensePlate>.Success(licensePlate);

        _serviceMock.Setup(s => s.GetByIdAsync(id)).ReturnsAsync(resultModel);
        _mapperMock.Setup(m => m.ToDto(licensePlate)).Returns(licensePlateDto);

        // Act
        var result = await _controller.GetById(id);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(licensePlateDto, okResult.Value);
    }

    [Fact]
    public async Task Create_ValidDto_ReturnsCreatedAtActionResult_WithMappedLicensePlate()
    {
        // Arrange
        var licensePlateDto = new LicensePlateDto { Plate = "ABC-123" };
        var createdLicensePlate = new LicensePlate { Id = Guid.NewGuid(), Plate = "ABC-123" };
        var createRequest = new LicensePlateUpdateRequestModel() { Plate = licensePlateDto.Plate };
        var resultModel = ResultModel<LicensePlate>.Success(createdLicensePlate);

        _mapperMock.Setup(m => m.ToCreateRequestModel(licensePlateDto)).Returns(createRequest);
        _serviceMock.Setup(s => s.CreateNewAsync(createRequest)).ReturnsAsync(resultModel);
        _mapperMock.Setup(m => m.ToDto(createdLicensePlate)).Returns(licensePlateDto);

        // Act
        var result = await _controller.Create(licensePlateDto);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal("GetById", createdResult.ActionName);

        Assert.True(createdResult.RouteValues.ContainsKey("id"));
        Assert.Equal(createdLicensePlate.Id, (Guid)createdResult.RouteValues["id"]);
        Assert.Equal(licensePlateDto, createdResult.Value);
    }

    [Fact]
    public async Task Update_ValidIdAndDto_ReturnsOkResult_WithUpdatedEntity()
    {
        // Arrange
        var id = Guid.Parse("cb054d93-85fe-47ea-9a2c-c4554dde258e");
        var licensePlateDto = new LicensePlateDto { Id = id, Plate = "ABC-123" };
        var updateRequest = new LicensePlateUpdateRequestModel()
        {
            Id = licensePlateDto.Id,
            Plate = licensePlateDto.Plate,
        };
        var updatedLicensePlate = new LicensePlate { Id = Guid.NewGuid(), Plate = "ABC-123" };
        var resultModel = ResultModel<LicensePlate>.Success(updatedLicensePlate);

        _mapperMock.Setup(m => m.ToUpdateRequestModel(licensePlateDto)).Returns(updateRequest);
        _serviceMock.Setup(s => s.UpdateAsync(updateRequest)).ReturnsAsync(resultModel);

        // Act
        var result = await _controller.Update(id, licensePlateDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(updatedLicensePlate, okResult.Value);
    }

    [Fact]
    public async Task Delete_ValidId_ReturnsNoContentResult()
    {
        // Arrange
        var id = Guid.NewGuid();
        var resultModel = ResultModel<bool>.Success(true);

        _serviceMock.Setup(s => s.DeleteAsync(id)).ReturnsAsync(resultModel);

        // Act
        var result = await _controller.Delete(id);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task GetById_NonExistentId_ReturnsNotFoundResult()
    {
        // Arrange
        var id = Guid.NewGuid();
        var resultModel = ResultModel<LicensePlate>.NotFound("License plate not found");

        _serviceMock.Setup(s => s.GetByIdAsync(id)).ReturnsAsync(resultModel);

        // Act
        var result = await _controller.GetById(id);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Create_InvalidDto_ReturnsBadRequestResult()
    {
        // Arrange
        var licensePlateDto = new LicensePlateDto { Plate = "" }; // Invalid data
        var createRequest = new LicensePlateUpdateRequestModel() { Plate = licensePlateDto.Plate };
        var resultModel = ResultModel<LicensePlate>.Failure(
            ErrorType.Validation,
            "Invalid license plate data"
        );

        _mapperMock.Setup(m => m.ToCreateRequestModel(licensePlateDto)).Returns(createRequest);
        _serviceMock.Setup(s => s.CreateNewAsync(createRequest)).ReturnsAsync(resultModel);

        // Act
        var result = await _controller.Create(licensePlateDto);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Update_NonExistentId_ReturnsNotFoundResult()
    {
        // Arrange
        var id = Guid.Parse("e6f6ea5b-9a42-4c44-8c06-8a0ae091e18b");
        var nonExistantId = Guid.Parse("a831ed97-3962-4934-98b8-0c0f43edcab9");
        var licensePlateDto = new LicensePlateDto { Id = nonExistantId, Plate = "ABC-123" };
        var updateRequest = new LicensePlateUpdateRequestModel()
        {
            Id = nonExistantId,
            Plate = licensePlateDto.Plate,
        };
        var resultModel = ResultModel<LicensePlate>.NotFound("License plate not found");

        _mapperMock.Setup(m => m.ToUpdateRequestModel(licensePlateDto)).Returns(updateRequest);
        _serviceMock.Setup(s => s.UpdateAsync(updateRequest)).ReturnsAsync(resultModel);

        // Act
        var result = await _controller.Update(id, licensePlateDto);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Update_ValidationFailure_ReturnsBadRequestResult()
    {
        // Arrange
        var id = Guid.Parse("34ff83fa-a88e-473e-9570-b012eb0737fe");
        var licensePlateDto = new LicensePlateDto { Id = id, Plate = "" };
        var updateRequest = new LicensePlateUpdateRequestModel()
        {
            Id = id,
            Plate = licensePlateDto.Plate,
        };
        var resultModel = ResultModel<LicensePlate>.Failure(
            ErrorType.Validation,
            "Invalid license plate format"
        );

        _mapperMock.Setup(m => m.ToUpdateRequestModel(licensePlateDto)).Returns(updateRequest);
        _serviceMock.Setup(s => s.UpdateAsync(updateRequest)).ReturnsAsync(resultModel);

        // Act
        var result = await _controller.Update(id, licensePlateDto);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Delete_NonExistentId_ReturnsNotFoundResult()
    {
        // Arrange
        var id = Guid.NewGuid();
        var resultModel = ResultModel<bool>.NotFound("License plate not found");

        _serviceMock.Setup(s => s.DeleteAsync(id)).ReturnsAsync(resultModel);

        // Act
        var result = await _controller.Delete(id);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }
}
