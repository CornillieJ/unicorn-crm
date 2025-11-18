using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using MapsterMapper;

namespace Wx1.Unicorn.Api.Crm.Mappers;

public class OrganisationMapper : BaseMapper<Organisation, OrganisationDto>
{
    private readonly IMapper<OrganisationType, OrganisationTypeDto> _organisationTypeMapper;
    private readonly IMapper<Country, CountryDto> _countryMapper;

    public OrganisationMapper(
        IMapper mapper,
        IMapper<OrganisationType, OrganisationTypeDto> organisationTypeMapper,
        IMapper<Country, CountryDto> countryMapper
    ) : base(mapper)
    {
        _organisationTypeMapper = organisationTypeMapper;
        _countryMapper = countryMapper;
    }

    public override ICreateRequestModel ToCreateRequestModel(OrganisationDto dto)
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

    public override IUpdateRequestModel ToUpdateRequestModel(OrganisationDto dto)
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
