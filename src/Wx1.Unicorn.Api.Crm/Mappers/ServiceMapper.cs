using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Mappers;

public class ServiceMapper : IMapper<Service, ServiceDto>
{
    private readonly IMapper<Country, CountryDto> _countryMapper;

    public ServiceMapper(IMapper<Country, CountryDto> countryMapper)
    {
        _countryMapper = countryMapper;
    }

    public ServiceDto ToDto(Service entity)
    {
        if (entity == null)
            return null;

        return new ServiceDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Address = entity.Address,
            CountryId = entity.CountryId,
            Country = _countryMapper.ToDto(entity.Country),
        };
    }

    public ICreateRequestModel ToCreateRequestModel(ServiceDto dto)
    {
        if (dto == null)
            return null;

        return new ServiceCreateRequestModel
        {
            Name = dto.Name,
            Address = dto.Address,
            CountryId = dto.CountryId,
        };
    }

    public IUpdateRequestModel ToUpdateRequestModel(ServiceDto dto)
    {
        if (dto == null)
            return null;

        return new ServiceUpdateRequestModel
        {
            Id = dto.Id,
            Name = dto.Name,
            Address = dto.Address,
            CountryId = dto.CountryId,
        };
    }
}
