using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Mappers;

public class PersonMapper : IMapper<Person, PersonDto>
{
    private readonly IMapper<Department, DepartmentDto> _departmentMapper;
    private readonly IMapper<Country, CountryDto> _countryMapper;
    private readonly IMapper<ClearanceLevel, ClearanceLevelDto> _clearanceLevelMapper;

    public PersonMapper(
        IMapper<Department, DepartmentDto> departmentMapper,
        IMapper<Country, CountryDto> countryMapper,
        IMapper<ClearanceLevel, ClearanceLevelDto> clearanceLevelMapper
    )
    {
        _departmentMapper = departmentMapper;
        _countryMapper = countryMapper;
        _clearanceLevelMapper = clearanceLevelMapper;
    }

    public PersonDto ToDto(Person entity)
    {
        if (entity == null)
            return null;

        return new PersonDto
        {
            Id = entity.Id,
            FirstName = entity.FirstName,
            LastName = entity.LastName,
            Email = entity.Email,
            Phone = entity.Phone,
            Mobile = entity.Mobile,
            Street = entity.Street,
            Number = entity.Number,
            PostalCode = entity.PostalCode,
            City = entity.City,
            Website = entity.Website,
            DepartmentId = entity.DepartmentId ?? Guid.Empty,
            CountryId = entity.CountryId ?? Guid.Empty,
            ClearanceLevelId = entity.ClearanceLevelId ?? Guid.Empty,
            Department = _departmentMapper.ToDto(entity.Department),
            Country = _countryMapper.ToDto(entity.Country),
            ClearanceLevel = _clearanceLevelMapper.ToDto(entity.ClearanceLevel),
        };
    }

    public ICreateRequestModel ToCreateRequestModel(PersonDto dto)
    {
        if (dto == null)
            return null;

        return new PersonCreateRequestModel
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Phone = dto.Phone,
            Mobile = dto.Mobile,
            Street = dto.Street,
            Number = dto.Number,
            PostalCode = dto.PostalCode,
            City = dto.City,
            Website = dto.Website,
            DepartmentId = dto.DepartmentId,
            CountryId = dto.CountryId,
            ClearanceLevelId = dto.ClearanceLevelId,
        };
    }

    public IUpdateRequestModel ToUpdateRequestModel(PersonDto dto)
    {
        if (dto == null)
            return null;

        return new PersonUpdateRequestModel
        {
            Id = dto.Id,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Phone = dto.Phone,
            Mobile = dto.Mobile,
            Street = dto.Street,
            Number = dto.Number,
            PostalCode = dto.PostalCode,
            City = dto.City,
            Website = dto.Website,
            DepartmentId = dto.DepartmentId,
            CountryId = dto.CountryId,
            ClearanceLevelId = dto.ClearanceLevelId,
        };
    }
}
