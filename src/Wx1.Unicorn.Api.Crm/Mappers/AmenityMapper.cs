using MapsterMapper;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Mappers;

public class AmenityMapper : BaseMapper<Amenity, AmenityDto>
{
    public AmenityMapper(IMapper mapper) : base(mapper) {}
    public override ICreateRequestModel ToCreateRequestModel(AmenityDto dto)
    {
        if (dto == null)
            return null;

        return new AmenityCreateRequestModel { Name = dto.Name };
    }

    public override IUpdateRequestModel ToUpdateRequestModel(AmenityDto dto)
    {
        if (dto == null)
            return null;

        return new AmenityUpdateRequestModel { Id = dto.Id, Name = dto.Name };
    }
}
