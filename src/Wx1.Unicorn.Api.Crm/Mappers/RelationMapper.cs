using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Mappers;

public class RelationMapper : IMapper<Relation, RelationDto>
{
    private readonly IMapper<Person, PersonDto> _personMapper;

    public RelationMapper(IMapper<Person, PersonDto> personMapper)
    {
        _personMapper = personMapper;
    }

    public RelationDto ToDto(Relation entity)
    {
        if (entity == null)
            return null;

        return new RelationDto
        {
            Id = entity.Id,
            Person1Id = entity.Person1Id,
            Person2Id = entity.Person2Id,
            Person1 = _personMapper.ToDto(entity.Person1),
            Person2 = _personMapper.ToDto(entity.Person2),
        };
    }

    public ICreateRequestModel ToCreateRequestModel(RelationDto dto)
    {
        if (dto == null)
            return null;

        return new RelationCreateRequestModel
        {
            Person1Id = dto.Person1Id,
            Person2Id = dto.Person2Id,
        };
    }

    public IUpdateRequestModel ToUpdateRequestModel(RelationDto dto)
    {
        if (dto == null)
            return null;

        return new RelationUpdateRequestModel
        {
            Id = dto.Id,
            Person1Id = dto.Person1Id,
            Person2Id = dto.Person2Id,
        };
    }
}
