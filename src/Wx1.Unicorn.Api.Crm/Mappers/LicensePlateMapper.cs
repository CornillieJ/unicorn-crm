using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using MapsterMapper;

namespace Wx1.Unicorn.Api.Crm.Mappers;

public class LicensePlateMapper : BaseMapper<LicensePlate, LicensePlateDto>
{
    public LicensePlateMapper(IMapper mapper) : base(mapper)
    {
    }

    public override ICreateRequestModel ToCreateRequestModel(LicensePlateDto dto)
    {
        if (dto == null)
            return null;

        return new LicensePlateCreateRequestModel { Plate = dto.Plate };
    }

    public override IUpdateRequestModel ToUpdateRequestModel(LicensePlateDto dto)
    {
        if (dto == null)
            return null;

        return new LicensePlateUpdateRequestModel { Id = dto.Id, Plate = dto.Plate };
    }
}
