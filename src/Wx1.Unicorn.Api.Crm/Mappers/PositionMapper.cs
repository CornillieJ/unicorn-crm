using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using MapsterMapper;

namespace Wx1.Unicorn.Api.Crm.Mappers;

public class PositionMapper : BaseMapper<Position, PositionDto>
{
    public PositionMapper(IMapper mapper) : base(mapper)
    {}

    public override ICreateRequestModel ToCreateRequestModel(PositionDto dto)
    {
        if (dto == null)
            return null;

        return new PositionCreateRequestModel { Title = dto.Title };
    }

    public override IUpdateRequestModel ToUpdateRequestModel(PositionDto dto)
    {
        if (dto == null)
            return null;

        return new PositionUpdateRequestModel { Id = dto.Id, Title = dto.Title };
    }
}
