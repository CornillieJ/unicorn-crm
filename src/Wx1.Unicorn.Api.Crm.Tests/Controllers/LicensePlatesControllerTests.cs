using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Controllers;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Crm.Tests.Controllers;

public class LicensePlatesControllerTests
{
    private readonly Mock<ILicensePlatesService> _serviceMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly LicensePlatesController _controller;
    private readonly Mock<IPeopleService> _peopleServiceMock;
    private readonly Mock<IDepartmentsService> _departmentServiceMock;

    public LicensePlatesControllerTests()
    {
        _serviceMock = new Mock<ILicensePlatesService>();
        _peopleServiceMock = new Mock<IPeopleService>();
        _departmentServiceMock = new Mock<IDepartmentsService>();
        _mapperMock = new Mock<IMapper>();
        _controller = new LicensePlatesController(
            _serviceMock.Object,
            _peopleServiceMock.Object,
            _departmentServiceMock.Object,
            _mapperMock.Object
        );
    }

    #region Get
    [Fact]
    public async Task GetAll_WithSpecificIds_ReturnsOkResult_WithMappedLicensePlates()
    {
        // Arrange
        var ids = new List<Guid>
        {
            Guid.Parse("09ae5103-853b-4302-a887-f1b7404b2618"),
            Guid.Parse("1bf5353d-4fa2-41a3-87a6-8aacec9ac01a"),
        };
        var licensePlates = new List<LicensePlate>
        {
            new() { Id = ids[0], Plate = "ABC-123" },
            new() { Id = ids[1], Plate = "DEF-456" },
        };
        var licensePlateDtos = new List<LicensePlateDto>
        {
            new() { Id = licensePlates[0].Id, Plate = "ABC-123" },
            new() { Id = licensePlates[1].Id, Plate = "DEF-456" },
        };
        var resultModel = ResultModel<IEnumerable<LicensePlate>>.Success(licensePlates);

        _serviceMock.Setup(s => s.GetByIdsAsync(ids)).ReturnsAsync(resultModel);
        _mapperMock
            .Setup(m =>
                m.Map<IEnumerable<LicensePlate>, IEnumerable<LicensePlateDto>>(licensePlates)
            )
            .Returns(licensePlateDtos);

        // Act
        var result = await _controller.GetAll(ids);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedDtos = Assert.IsAssignableFrom<IEnumerable<LicensePlateDto>>(okResult.Value);
        Assert.Equal(2, returnedDtos.Count());
        Assert.Contains(returnedDtos, dto => dto.Id == ids[0] && dto.Plate == "ABC-123");
        Assert.Contains(returnedDtos, dto => dto.Id == ids[1] && dto.Plate == "DEF-456");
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
        _mapperMock
            .Setup(m =>
                m.Map<IEnumerable<LicensePlate>, IEnumerable<LicensePlateDto>>(licensePlates)
            )
            .Returns(licensePlateDtos);

        // Act
        var result = await _controller.GetAll(null);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(licensePlateDtos, okResult.Value);
    }

    [Fact]
    public async Task GetById_ValidId_ReturnsOkResult_WithMappedLicensePlate()
    {
        // Arrange
        var id = Guid.Parse("6f532479-eb84-4790-97e6-2b0fdc5ee934");
        var licensePlate = new LicensePlate { Id = id, Plate = "ABC-123" };
        var licensePlateDto = new LicensePlateDto { Id = id, Plate = "ABC-123" };
        var resultModel = ResultModel<LicensePlate>.Success(licensePlate);

        _serviceMock.Setup(s => s.GetByIdAsync(id)).ReturnsAsync(resultModel);
        _mapperMock
            .Setup(m => m.Map<LicensePlate, LicensePlateDto>(licensePlate))
            .Returns(licensePlateDto);

        // Act
        var result = await _controller.GetById(id);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(licensePlateDto, okResult.Value);
    }

    [Fact]
    public async Task GetById_NonExistentId_ReturnsNotFoundResult()
    {
        // Arrange
        var id = Guid.Parse("79210849-3ce0-4171-a602-452eb69313c2");
        var resultModel = ResultModel<LicensePlate>.NotFound("License plate not found");

        _serviceMock.Setup(s => s.GetByIdAsync(id)).ReturnsAsync(resultModel);

        // Act
        var result = await _controller.GetById(id);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }
    #endregion Get

    #region Create
    [Fact]
    public async Task Create_ValidDto_ReturnsCreatedAtActionResult_WithMappedLicensePlate()
    {
        // Arrange
        var licensePlateDto = new LicensePlateDto { Plate = "ABC-123" };
        var createdLicensePlate = new LicensePlate
        {
            Id = Guid.Parse("28139658-4bff-42dc-9aad-5c66d851c114"),
            Plate = "ABC-123",
        };
        var resultModel = ResultModel<LicensePlate>.Success(createdLicensePlate);
        var mappedLicensePlateDto = new LicensePlateDto
        {
            Id = createdLicensePlate.Id,
            Plate = createdLicensePlate.Plate,
        };

        _serviceMock
            .Setup(s => s.CreateNewAsync(It.IsAny<LicensePlateCreateRequestModel>()))
            .ReturnsAsync(resultModel);
        _mapperMock
            .Setup(m => m.Map<LicensePlateDto>(createdLicensePlate))
            .Returns(mappedLicensePlateDto);

        // Act
        var result = await _controller.Create(licensePlateDto);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal("GetById", createdResult.ActionName);

        Assert.True(createdResult.RouteValues.ContainsKey("id"));
        Assert.Equal(createdLicensePlate.Id, (Guid)createdResult.RouteValues["id"]);
        Assert.Equal(mappedLicensePlateDto, createdResult.Value);
    }

    [Fact]
    public async Task Create_InvalidDto_ReturnsBadRequestResult()
    {
        // Arrange
        var licensePlateDto = new LicensePlateDto { Plate = "" }; // Invalid data
        var resultModel = ResultModel<LicensePlate>.Failure(
            ErrorType.Validation,
            "Invalid license plate data"
        );

        _serviceMock
            .Setup(s => s.CreateNewAsync(It.IsAny<LicensePlateCreateRequestModel>()))
            .ReturnsAsync(resultModel);

        // Act
        var result = await _controller.Create(licensePlateDto);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Create_LicensePlateAlreadyExists_ReturnsConflictResult()
    {
        // Arrange
        var licensePlateDto = new LicensePlateDto { Plate = "abc123" };
        var resultModel = ResultModel<LicensePlate>.Failure(
            ErrorType.Conflict,
            "License plate already exists"
        );

        _serviceMock
            .Setup(s => s.CreateNewAsync(It.IsAny<LicensePlateCreateRequestModel>()))
            .ReturnsAsync(resultModel);

        // Act
        var result = await _controller.Create(licensePlateDto);

        // Assert
        Assert.IsType<ConflictObjectResult>(result);
    }
    #endregion Create

    #region Update
    [Fact]
    public async Task Update_ValidIdAndDto_ReturnsOkResult_WithUpdatedEntity()
    {
        // Arrange
        var id = Guid.Parse("cb054d93-85fe-47ea-9a2c-c4554dde258e");
        var licensePlateDto = new LicensePlateDto
        {
            Id = id,
            Plate = "ABC-123",
            Departments = [],
            People = [],
        };
        var updatedLicensePlate = new LicensePlate
        {
            Id = id,
            Plate = licensePlateDto.Plate,
            Departments = [],
            People = [],
        };
        var updatedLicensePlateDto = new LicensePlateDto
        {
            Id = id,
            Plate = updatedLicensePlate.Plate,
            Departments = [],
            People = [],
        };
        var resultModel = ResultModel<LicensePlate>.Success(updatedLicensePlate);

        _serviceMock
            .Setup(s => s.UpdateAsync(It.IsAny<LicensePlateUpdateRequestModel>()))
            .ReturnsAsync(resultModel);
        _mapperMock
            .Setup(m => m.Map<LicensePlateDto>(updatedLicensePlate))
            .Returns(updatedLicensePlateDto);

        // Act
        var result = await _controller.Update(licensePlateDto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(updatedLicensePlateDto, okResult.Value);
    }

    [Fact]
    public async Task Update_LicensePlateAlreadyExists_ReturnsConflictResult()
    {
        // Arrange
        var id = Guid.Parse("cb054d93-85fe-47ea-9a2c-c4554dde258e");
        var licensePlateDto = new LicensePlateDto { Id = id, Plate = "ABC-123" };

        var resultModel = ResultModel<LicensePlate>.Failure(
            ErrorType.Conflict,
            "License plate already exists"
        );

        _serviceMock
            .Setup(s => s.UpdateAsync(It.IsAny<LicensePlateUpdateRequestModel>()))
            .ReturnsAsync(resultModel);

        // Act
        var result = await _controller.Update(licensePlateDto);

        // Assert
        Assert.IsType<ConflictObjectResult>(result);
    }

    [Fact]
    public async Task Update_NonExistentId_ReturnsNotFoundResult()
    {
        // Arrange
        var id = Guid.Parse("e6f6ea5b-9a42-4c44-8c06-8a0ae091e18b");
        var nonExistantId = Guid.Parse("a831ed97-3962-4934-98b8-0c0f43edcab9");
        var licensePlateDto = new LicensePlateDto { Id = nonExistantId, Plate = "ABC-123" };
        var resultModel = ResultModel<LicensePlate>.NotFound("License plate not found");

        _serviceMock
            .Setup(s => s.UpdateAsync(It.IsAny<LicensePlateUpdateRequestModel>()))
            .ReturnsAsync(resultModel);

        // Act
        var result = await _controller.Update(licensePlateDto);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Update_ValidationFailure_ReturnsBadRequestResult()
    {
        // Arrange
        var id = Guid.Parse("34ff83fa-a88e-473e-9570-b012eb0737fe");
        var licensePlateDto = new LicensePlateDto { Id = id, Plate = "" };
        var resultModel = ResultModel<LicensePlate>.Failure(
            ErrorType.Validation,
            "Invalid license plate format"
        );

        _serviceMock
            .Setup(s => s.UpdateAsync(It.IsAny<LicensePlateUpdateRequestModel>()))
            .ReturnsAsync(resultModel);

        // Act
        var result = await _controller.Update(licensePlateDto);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);
    }
    #endregion Update
    #region Delete
    [Fact]
    public async Task Delete_ValidId_ReturnsNoContentResult()
    {
        // Arrange
        var id = Guid.Parse("3077995b-ffa7-4987-ad9d-419b59023d08");
        var resultModel = ResultModel<bool>.Success(true);

        _serviceMock.Setup(s => s.DeleteAsync(id)).ReturnsAsync(resultModel);

        // Act
        var result = await _controller.Delete(id);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_NonExistentId_ReturnsNotFoundResult()
    {
        // Arrange
        var id = Guid.Parse("dfd9ca8f-7e46-4fa9-82ee-446d807c6731");
        var resultModel = ResultModel<bool>.NotFound("License plate not found");

        _serviceMock.Setup(s => s.DeleteAsync(id)).ReturnsAsync(resultModel);

        // Act
        var result = await _controller.Delete(id);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }
    #endregion Delete

    #region People
    [Fact]
    public async Task GetPeopleWithLicensePlate_ValidId_ReturnsOkResult_WithPeople()
    {
        // Arrange
        var id = Guid.Parse("9cb1a15e-933e-4510-9780-f9adf642c4a9");
        var people = new List<Person>
        {
            new()
            {
                Id = Guid.Parse("491db0c2-8399-4fb5-9c53-474a386be405"),
                FirstName = "John",
                LastName = "Doe",
            },
            new()
            {
                Id = Guid.Parse("71d6f608-b148-472c-b010-f7b08ae0107c"),
                FirstName = "Jane",
                LastName = "Smith",
            },
        };
        var peopleDtos = new List<PersonDto>
        {
            new()
            {
                Id = Guid.Parse("491db0c2-8399-4fb5-9c53-474a386be405"),
                FirstName = "John",
                LastName = "Doe",
            },
            new()
            {
                Id = Guid.Parse("71d6f608-b148-472c-b010-f7b08ae0107c"),
                FirstName = "Jane",
                LastName = "Smith",
            },
        };
        IEnumerable<Guid> peopleIds = [people[0].Id, people[1].Id];
        var licensePlate = new LicensePlate { Id = id, People = people };
        var resultModel = ResultModel<LicensePlate>.Success(licensePlate);
        var peopleResultModel = ResultModel<IEnumerable<Person>>.Success(people);

        _serviceMock.Setup(s => s.GetByIdAsync(id)).ReturnsAsync(resultModel);
        _peopleServiceMock.Setup(p => p.GetByIdsAsync(peopleIds)).ReturnsAsync(peopleResultModel);
        _mapperMock
            .Setup(m => m.Map<IEnumerable<Person>, IEnumerable<PersonDto>>(people))
            .Returns(peopleDtos);

        // Act
        var result = await _controller.GetPeopleWithLicensePlate(id);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(peopleDtos, okResult.Value);
    }

    [Fact]
    public async Task GetPeopleWithLicensePlate_NonExistentId_ReturnsNotFoundResult()
    {
        // Arrange
        var id = Guid.Parse("aa11ec39-e19a-458b-8e4f-22d06cad71b4");
        var resultModel = ResultModel<LicensePlate>.NotFound("License plate not found");

        _serviceMock.Setup(s => s.GetByIdAsync(id)).ReturnsAsync(resultModel);
        // Act
        var result = await _controller.GetPeopleWithLicensePlate(id);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }
    #endregion People

    #region Departments
    [Fact]
    public async Task GetDepartmentsWithLicensePlate_ValidId_ReturnsOkResult_WithDepartments()
    {
        // Arrange
        var id = Guid.Parse("94d1de75-fa32-446f-ae77-10b56e7da6b9");
        var departments = new List<Department>
        {
            new() { Id = Guid.Parse("c747800f-a207-49a9-8c96-513ca1c726bf"), Name = "Sales" },
            new() { Id = Guid.Parse("14aab94d-a591-4fb4-aa82-cbcd8e6ee7cd"), Name = "IT" },
        };
        var departmentDtos = new List<DepartmentDto>
        {
            new() { Id = Guid.Parse("c747800f-a207-49a9-8c96-513ca1c726bf"), Name = "Sales" },
            new() { Id = Guid.Parse("14aab94d-a591-4fb4-aa82-cbcd8e6ee7cd"), Name = "IT" },
        };
        IEnumerable<Guid> departmentIds = [departments[0].Id, departments[1].Id];
        var licensePlate = new LicensePlate { Id = id, Departments = departments };
        var resultModel = ResultModel<LicensePlate>.Success(licensePlate);
        var departmentsResultModel = ResultModel<IEnumerable<Department>>.Success(departments);

        _serviceMock.Setup(s => s.GetByIdAsync(id)).ReturnsAsync(resultModel);
        _departmentServiceMock
            .Setup(d => d.GetByIdsAsync(departmentIds))
            .ReturnsAsync(departmentsResultModel);
        _mapperMock
            .Setup(m => m.Map<IEnumerable<Department>, IEnumerable<DepartmentDto>>(departments))
            .Returns(departmentDtos);

        // Act
        var result = await _controller.GetDepartmentsWithLicensePlate(id);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(departmentDtos, okResult.Value);
    }

    [Fact]
    public async Task GetDepartmentsWithLicensePlate_NonExistentId_ReturnsNotFoundResult()
    {
        // Arrange
        var id = Guid.Parse("bc760144-e782-4b59-9846-38be70a54927");
        var resultModel = ResultModel<LicensePlate>.NotFound("License plate not found");

        _serviceMock.Setup(s => s.GetByIdAsync(id)).ReturnsAsync(resultModel);

        // Act
        var result = await _controller.GetDepartmentsWithLicensePlate(id);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }
    #endregion Departments
}
