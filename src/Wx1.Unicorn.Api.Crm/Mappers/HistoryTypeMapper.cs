using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using MapsterMapper;

namespace Wx1.Unicorn.Api.Crm.Mappers;

public class HistoryTypeMapper : BaseMapper<HistoryType, HistoryTypeDto>
{
    public HistoryTypeMapper(IMapper mapper) : base(mapper)
    {
    }

    public override ICreateRequestModel ToCreateRequestModel(HistoryTypeDto dto)
    {
        if (dto == null)
            return null;

        return new HistoryTypeCreateRequestModel { Name = dto.Name, Description = dto.Description };
    }

    public override IUpdateRequestModel ToUpdateRequestModel(HistoryTypeDto dto)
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
