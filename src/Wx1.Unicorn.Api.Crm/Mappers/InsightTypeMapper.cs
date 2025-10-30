using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Mappers;

public class InsightTypeMapper : IMapper<InsightType, InsightTypeDto>
{
    public InsightTypeDto ToDto(InsightType entity)
    {
        if (entity == null)
            return null;

        return new InsightTypeDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
        };
    }

    public ICreateRequestModel ToCreateRequestModel(InsightTypeDto dto)
    {
        if (dto == null)
            return null;

        return new InsightTypeCreateRequestModel { Name = dto.Name, Description = dto.Description };
    }

    public IUpdateRequestModel ToUpdateRequestModel(InsightTypeDto dto)
    {
        if (dto == null)
            return null;

        return new InsightTypeUpdateRequestModel
        {
            Id = dto.Id,
            Name = dto.Name,
            Description = dto.Description,
        };
    }
}
