using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using MapsterMapper;

namespace Wx1.Unicorn.Api.Crm.Mappers;

public class PersonMapper : BaseMapper<Person, PersonDto>
{
    private readonly IMapper<Department, DepartmentDto> _departmentMapper;
    private readonly IMapper<Country, CountryDto> _countryMapper;
    private readonly IMapper<ClearanceLevel, ClearanceLevelDto> _clearanceLevelMapper;

    public PersonMapper(
        IMapper mapper,
        IMapper<Department, DepartmentDto> departmentMapper,
        IMapper<Country, CountryDto> countryMapper,
        IMapper<ClearanceLevel, ClearanceLevelDto> clearanceLevelMapper
    ) : base(mapper)
    {
        _departmentMapper = departmentMapper;
        _countryMapper = countryMapper;
        _clearanceLevelMapper = clearanceLevelMapper;
    }

    public override ICreateRequestModel ToCreateRequestModel(PersonDto dto)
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

    public override IUpdateRequestModel ToUpdateRequestModel(PersonDto dto)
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
