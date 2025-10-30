using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Mappers;

public class LicensePlateMapper : IMapper<LicensePlate, LicensePlateDto>
{
    public LicensePlateDto ToDto(LicensePlate entity)
    {
        if (entity == null)
            return null;

        return new LicensePlateDto { Id = entity.Id, Plate = entity.Plate };
    }

    public ICreateRequestModel ToCreateRequestModel(LicensePlateDto dto)
    {
        if (dto == null)
            return null;

        return new LicensePlateCreateRequestModel { Plate = dto.Plate };
    }

    public IUpdateRequestModel ToUpdateRequestModel(LicensePlateDto dto)
    {
        if (dto == null)
            return null;

        return new LicensePlateUpdateRequestModel { Id = dto.Id, Plate = dto.Plate };
    }
}
