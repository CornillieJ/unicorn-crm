using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Mappers;

public class OrganisationMapper : IMapper<Organisation, OrganisationDto>
{
    private readonly IMapper<OrganisationType, OrganisationTypeDto> _organisationTypeMapper;
    private readonly IMapper<Country, CountryDto> _countryMapper;

    public OrganisationMapper(
        IMapper<OrganisationType, OrganisationTypeDto> organisationTypeMapper,
        IMapper<Country, CountryDto> countryMapper
    )
    {
        _organisationTypeMapper = organisationTypeMapper;
        _countryMapper = countryMapper;
    }

    public OrganisationDto ToDto(Organisation entity)
    {
        if (entity == null)
            return null;

        return new OrganisationDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            TypeId = entity.TypeId,
            CountryId = entity.CountryId,
            Type = _organisationTypeMapper.ToDto(entity.Type),
            Country = _countryMapper.ToDto(entity.Country),
        };
    }

    public ICreateRequestModel ToCreateRequestModel(OrganisationDto dto)
    {
        if (dto == null)
            return null;

        return new OrganisationCreateRequestModel
        {
            Name = dto.Name,
            Description = dto.Description,
            TypeId = dto.TypeId,
            CountryId = dto.CountryId,
        };
    }

    public IUpdateRequestModel ToUpdateRequestModel(OrganisationDto dto)
    {
        if (dto == null)
            return null;

        return new OrganisationUpdateRequestModel
        {
            Id = dto.Id,
            Name = dto.Name,
            Description = dto.Description,
            TypeId = dto.TypeId,
            CountryId = dto.CountryId,
        };
    }
}
