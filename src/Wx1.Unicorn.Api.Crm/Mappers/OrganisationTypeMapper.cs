using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Mappers;

public class OrganisationTypeMapper : IMapper<OrganisationType, OrganisationTypeDto>
{
    public OrganisationTypeDto ToDto(OrganisationType entity)
    {
        if (entity == null)
            return null;

        return new OrganisationTypeDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
        };
    }

    public ICreateRequestModel ToCreateRequestModel(OrganisationTypeDto dto)
    {
        if (dto == null)
            return null;

        return new OrganisationTypeCreateRequestModel
        {
            Name = dto.Name,
            Description = dto.Description,
        };
    }

    public IUpdateRequestModel ToUpdateRequestModel(OrganisationTypeDto dto)
    {
        if (dto == null)
            return null;

        return new OrganisationTypeUpdateRequestModel
        {
            Id = dto.Id,
            Name = dto.Name,
            Description = dto.Description,
        };
    }
}
