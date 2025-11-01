using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Mappers;

public class AmenityMapper : IMapper<Amenity, AmenityDto>
{
    public AmenityDto ToDto(Amenity entity)
    {
        if (entity == null)
            return null;

        return new AmenityDto { Id = entity.Id, Name = entity.Name };
    }

    public ICreateRequestModel ToCreateRequestModel(AmenityDto dto)
    {
        if (dto == null)
            return null;

        return new AmenityCreateRequestModel { Name = dto.Name };
    }

    public IUpdateRequestModel ToUpdateRequestModel(AmenityDto dto)
    {
        if (dto == null)
            return null;

        return new AmenityUpdateRequestModel { Id = dto.Id, Name = dto.Name };
    }
}
