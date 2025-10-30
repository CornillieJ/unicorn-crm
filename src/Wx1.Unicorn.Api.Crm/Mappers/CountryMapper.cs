using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Mappers;

public class CountryMapper : IMapper<Country, CountryDto>
{
    public CountryDto ToDto(Country entity)
    {
        if (entity == null)
            return null;

        return new CountryDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Abbreviation = entity.Abbreviation,
        };
    }

    public ICreateRequestModel ToCreateRequestModel(CountryDto dto)
    {
        if (dto == null)
            return null;

        return new CountryCreateRequestModel { Name = dto.Name, Abbreviation = dto.Abbreviation };
    }

    public IUpdateRequestModel ToUpdateRequestModel(CountryDto dto)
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
