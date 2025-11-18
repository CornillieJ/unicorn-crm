using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using MapsterMapper;

namespace Wx1.Unicorn.Api.Crm.Mappers;

public class ClearanceLevelMapper : BaseMapper<ClearanceLevel, ClearanceLevelDto>
{
    public ClearanceLevelMapper(IMapper mapper) : base(mapper)
    {
    }

    public override ICreateRequestModel ToCreateRequestModel(ClearanceLevelDto dto)
    {
        if (dto == null)
            return null;

        return new ClearanceLevelCreateRequestModel { Name = dto.Name };
    }

    public override IUpdateRequestModel ToUpdateRequestModel(ClearanceLevelDto dto)
    {
        if (dto == null)
            return null;

        return new ClearanceLevelUpdateRequestModel { Id = dto.Id, Name = dto.Name };
    }
}
