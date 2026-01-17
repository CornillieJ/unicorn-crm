using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Swashbuckle.AspNetCore.Annotations;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Crm;

public class ServiceDto : IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Street { get; set; }
    public string Number { get; set; }

    [DataType(DataType.PostalCode)]
    public string PostalCode { get; set; }
    public string City { get; set; }

    // Navigation
    [SwaggerIgnore]
    public CountryDto Country { get; set; }

    [SwaggerIgnore]
    public ICollection<AmenityDto> Amenities { get; set; }

    // Ids
    public Guid CountryId { get; set; }
    public IEnumerable<Guid> AmenityIds { get; set; }
}
