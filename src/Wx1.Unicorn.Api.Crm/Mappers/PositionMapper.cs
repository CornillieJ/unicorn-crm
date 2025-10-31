using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Mappers;

public class PositionMapper : IMapper<Position, PositionDto>
{
    public PositionDto ToDto(Position entity)
    {
        if (entity == null)
            return null;

        return new PositionDto { Id = entity.Id, Title = entity.Title };
    }

    public ICreateRequestModel ToCreateRequestModel(PositionDto dto)
    {
        if (dto == null)
            return null;

        return new PositionCreateRequestModel { Title = dto.Title };
    }

    public IUpdateRequestModel ToUpdateRequestModel(PositionDto dto)
    {
        if (dto == null)
            return null;

        return new PositionUpdateRequestModel { Id = dto.Id, Title = dto.Title };
    }
}
