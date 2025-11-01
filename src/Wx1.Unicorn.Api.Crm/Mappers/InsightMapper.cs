using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Mappers;

public class InsightMapper : IMapper<Insight, InsightDto>
{
    private readonly IMapper<Person, PersonDto> _personMapper;
    private readonly IMapper<InsightType, InsightTypeDto> _insightTypeMapper;

    public InsightMapper(
        IMapper<Person, PersonDto> personMapper,
        IMapper<InsightType, InsightTypeDto> insightTypeMapper
    )
    {
        _personMapper = personMapper;
        _insightTypeMapper = insightTypeMapper;
    }

    public InsightDto ToDto(Insight entity)
    {
        if (entity == null)
            return null;

        return new InsightDto
        {
            Id = entity.Id,
            Content = entity.Content,
            PersonId = entity.PersonId,
            TypeId = entity.TypeId,
            Person = _personMapper.ToDto(entity.Person),
            Type = _insightTypeMapper.ToDto(entity.Type),
        };
    }

    public ICreateRequestModel ToCreateRequestModel(InsightDto dto)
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

    public IUpdateRequestModel ToUpdateRequestModel(InsightDto dto)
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
