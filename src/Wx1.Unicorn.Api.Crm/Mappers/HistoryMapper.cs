using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Mappers;

public class HistoryMapper : IMapper<History, HistoryDto>
{
    private readonly IMapper<Person, PersonDto> _personMapper;
    private readonly IMapper<HistoryType, HistoryTypeDto> _historyTypeMapper;

    public HistoryMapper(
        IMapper<Person, PersonDto> personMapper,
        IMapper<HistoryType, HistoryTypeDto> historyTypeMapper
    )
    {
        _personMapper = personMapper;
        _historyTypeMapper = historyTypeMapper;
    }

    public HistoryDto ToDto(History entity)
    {
        if (entity == null)
            return null;

        return new HistoryDto
        {
            Id = entity.Id,
            Title = entity.Title,
            Description = entity.Description,
            StartDate = entity.StartDate,
            EndDate = entity.EndDate,
            PersonId = entity.PersonId,
            HistoryTypeId = entity.HistoryTypeId,
            Person = _personMapper.ToDto(entity.Person),
            HistoryType = _historyTypeMapper.ToDto(entity.HistoryType),
        };
    }

    public ICreateRequestModel ToCreateRequestModel(HistoryDto dto)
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

    public IUpdateRequestModel ToUpdateRequestModel(HistoryDto dto)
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
