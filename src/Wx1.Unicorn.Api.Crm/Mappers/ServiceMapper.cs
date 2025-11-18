using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;
using MapsterMapper;

namespace Wx1.Unicorn.Api.Crm.Mappers;

public class ServiceMapper : BaseMapper<Service, ServiceDto>
{
    private readonly IMapper<Country, CountryDto> _countryMapper;

    public ServiceMapper(
        IMapper mapper,
        IMapper<Country, CountryDto> countryMapper
    ) : base(mapper)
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
            Street = entity.Street,
            Number = entity.Number,
            PostalCode = entity.PostalCode,
            City = entity.City,
            CountryId = entity.CountryId,
            Country = _countryMapper.ToDto(entity.Country),
        };
    }

    public override ICreateRequestModel ToCreateRequestModel(ServiceDto dto)
    {
        if (dto == null)
            return null;

        return new ServiceCreateRequestModel
        {
            Name = dto.Name,
            Street = dto.Street,
            Number = dto.Number,
            PostalCode = dto.PostalCode,
            City = dto.City,
            CountryId = dto.CountryId,
        };
    }

    public override IUpdateRequestModel ToUpdateRequestModel(ServiceDto dto)
    {
        if (dto == null)
            return null;

        return new ServiceUpdateRequestModel
        {
            Id = dto.Id,
            Name = dto.Name,
            Street = dto.Street,
            Number = dto.Number,
            PostalCode = dto.PostalCode,
            City = dto.City,
            CountryId = dto.CountryId,
        };
    }
}
