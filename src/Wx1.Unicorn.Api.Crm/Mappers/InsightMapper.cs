using MapsterMapper;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Mappers;

public class InsightMapper : BaseMapper<Insight, InsightDto>
{
    public InsightMapper(IMapper mapper) : base(mapper) {}

    public override ICreateRequestModel ToCreateRequestModel(InsightDto dto)
    {
        if (dto == null)
            return null;

        return new InsightCreateRequestModel
        {
            Content = dto.Content,
            PersonId = dto.PersonId,
            TypeId = dto.TypeId,
        };
    }

    public override IUpdateRequestModel ToUpdateRequestModel(InsightDto dto)
    {
        if (dto == null)
            return null;

        return new InsightUpdateRequestModel
        {
            Id = dto.Id,
            Content = dto.Content,
            PersonId = dto.PersonId,
            TypeId = dto.TypeId,
        };
    }
}
