using MapsterMapper;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Mappers;

public class HistoryMapper : BaseMapper<History, HistoryDto>
{
    public HistoryMapper(IMapper mapper) : base(mapper) {}
    public override ICreateRequestModel ToCreateRequestModel(HistoryDto dto)
    {
        if (dto == null)
            return null;

        return new HistoryCreateRequestModel
        {
            Title = dto.Title,
            Description = dto.Description,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            PersonId = dto.PersonId,
            HistoryTypeId = dto.HistoryTypeId,
        };
    }

    public override IUpdateRequestModel ToUpdateRequestModel(HistoryDto dto)
    {
        if (dto == null)
            return null;

        return new HistoryUpdateRequestModel
        {
            Id = dto.Id,
            Title = dto.Title,
            Description = dto.Description,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            PersonId = dto.PersonId,
            HistoryTypeId = dto.HistoryTypeId,
        };
    }
}
