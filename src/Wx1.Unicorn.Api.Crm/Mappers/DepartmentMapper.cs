using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using MapsterMapper;

namespace Wx1.Unicorn.Api.Crm.Mappers;

public class DepartmentMapper : BaseMapper<Department, DepartmentDto>
{

    public DepartmentMapper(IMapper mapper) : base(mapper) {}

    public override ICreateRequestModel ToCreateRequestModel(DepartmentDto dto)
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

    public override IUpdateRequestModel ToUpdateRequestModel(DepartmentDto dto)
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
