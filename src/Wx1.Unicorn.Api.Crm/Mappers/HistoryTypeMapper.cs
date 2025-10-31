using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Mappers;

public class HistoryTypeMapper : IMapper<HistoryType, HistoryTypeDto>
{
    public HistoryTypeDto ToDto(HistoryType entity)
    {
        if (entity == null)
            return null;

        return new HistoryTypeDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
        };
    }

    public ICreateRequestModel ToCreateRequestModel(HistoryTypeDto dto)
    {
        if (dto == null)
            return null;

        return new HistoryTypeCreateRequestModel { Name = dto.Name, Description = dto.Description };
    }

    public IUpdateRequestModel ToUpdateRequestModel(HistoryTypeDto dto)
    {
        if (dto == null)
            return null;

        return new HistoryTypeUpdateRequestModel
        {
            Id = dto.Id,
            Name = dto.Name,
            Description = dto.Description,
        };
    }
}
