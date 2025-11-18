using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using MapsterMapper;

namespace Wx1.Unicorn.Api.Crm.Mappers;

public class CountryMapper : BaseMapper<Country, CountryDto>
{
    public CountryMapper(IMapper mapper) : base(mapper)
    {
    }

    public override ICreateRequestModel ToCreateRequestModel(CountryDto dto)
    {
        if (dto == null)
            return null;

        return new CountryCreateRequestModel { Name = dto.Name, Abbreviation = dto.Abbreviation };
    }

    public override IUpdateRequestModel ToUpdateRequestModel(CountryDto dto)
    {
        if (dto == null)
            return null;

        return new CountryUpdateRequestModel
        {
            Id = dto.Id,
            Name = dto.Name,
            Abbreviation = dto.Abbreviation,
        };
    }
}
