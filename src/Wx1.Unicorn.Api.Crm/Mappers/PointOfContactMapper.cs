using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using MapsterMapper;

namespace Wx1.Unicorn.Api.Crm.Mappers;

public class PointOfContactMapper : BaseMapper<PointOfContact, PointOfContactDto>
{
    private readonly IMapper<Department, DepartmentDto> _departmentMapper;
    private readonly IMapper<Person, PersonDto> _personMapper;

    public PointOfContactMapper(
        IMapper mapper,
        IMapper<Department, DepartmentDto> departmentMapper,
        IMapper<Person, PersonDto> personMapper
    ) : base(mapper)
    {
        _departmentMapper = departmentMapper;
        _personMapper = personMapper;
    }

    public PointOfContactDto ToDto(PointOfContact entity)
    {
        if (entity == null)
            return null;

        return new PointOfContactDto
        {
            Id = entity.Id,
            Name = entity.Name,
            EmailAddress = entity.EmailAddress,
            Phone = entity.Phone,
            Mobile = entity.Mobile,
            DepartmentId = entity.DepartmentId,
            PersonId = entity.PersonId,
            Department = _departmentMapper.ToDto(entity.Department),
            Person = _personMapper.ToDto(entity.Person),
        };
    }

    public override ICreateRequestModel ToCreateRequestModel(PointOfContactDto dto)
    {
        if (dto == null)
            return null;

        return new PointOfContactCreateRequestModel
        {
            Name = dto.Name,
            EmailAddress = dto.EmailAddress,
            Phone = dto.Phone,
            Mobile = dto.Mobile,
            DepartmentId = dto.DepartmentId,
            PersonId = dto.PersonId,
        };
    }

    public override IUpdateRequestModel ToUpdateRequestModel(PointOfContactDto dto)
    {
        if (dto == null)
            return null;

        return new PointOfContactUpdateRequestModel
        {
            Id = dto.Id,
            Name = dto.Name,
            EmailAddress = dto.EmailAddress,
            Phone = dto.Phone,
            Mobile = dto.Mobile,
            DepartmentId = dto.DepartmentId,
            PersonId = dto.PersonId,
        };
    }
}
