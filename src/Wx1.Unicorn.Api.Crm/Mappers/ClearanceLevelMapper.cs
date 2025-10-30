using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Mappers;

public class ClearanceLevelMapper : IMapper<ClearanceLevel, ClearanceLevelDto>
{
    public ClearanceLevelDto ToDto(ClearanceLevel entity)
    {
        if (entity == null)
            return null;

        return new ClearanceLevelDto { Id = entity.Id, Name = entity.Name };
    }

    public ICreateRequestModel ToCreateRequestModel(ClearanceLevelDto dto)
    {
        if (dto == null)
            return null;

        return new ClearanceLevelCreateRequestModel { Name = dto.Name };
    }

    public IUpdateRequestModel ToUpdateRequestModel(ClearanceLevelDto dto)
    {
        if (dto == null)
            return null;

        return new ClearanceLevelUpdateRequestModel { Id = dto.Id, Name = dto.Name };
    }
}
