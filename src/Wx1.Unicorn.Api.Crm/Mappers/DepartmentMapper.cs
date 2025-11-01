using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Mappers;

public class DepartmentMapper : IMapper<Department, DepartmentDto>
{
    private readonly IMapper<Organisation, OrganisationDto> _organisationMapper;

    public DepartmentMapper(IMapper<Organisation, OrganisationDto> organisationMapper)
    {
        _organisationMapper = organisationMapper;
    }

    public DepartmentDto ToDto(Department entity)
    {
        if (entity == null)
            return null;

        return new DepartmentDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            Street = entity.Street,
            Number = entity.Number,
            PostalCode = entity.PostalCode,
            City = entity.City,
            OrganisationId = entity.OrganisationId,
            Organisation = _organisationMapper.ToDto(entity.Organisation),
        };
    }

    public ICreateRequestModel ToCreateRequestModel(DepartmentDto dto)
    {
        if (dto == null)
            return null;

        return new DepartmentCreateRequestModel
        {
            Name = dto.Name,
            Description = dto.Description,
            Street = dto.Street,
            Number = dto.Number,
            PostalCode = dto.PostalCode,
            City = dto.City,
            OrganisationId = dto.OrganisationId,
        };
    }

    public IUpdateRequestModel ToUpdateRequestModel(DepartmentDto dto)
    {
        if (dto == null)
            return null;

        return new DepartmentUpdateRequestModel
        {
            Id = dto.Id,
            Name = dto.Name,
            Description = dto.Description,
            Street = dto.Street,
            Number = dto.Number,
            PostalCode = dto.PostalCode,
            City = dto.City,
            OrganisationId = dto.OrganisationId,
        };
    }
}
