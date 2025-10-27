using System.ComponentModel.DataAnnotations;
using Wx1.Unicorn.Api.Shared.Entities.Base;

namespace Wx1.Unicorn.Api.Crm.Core.Entities;

public class Service : BaseEntity
{
    public string Name { get; set; }
    public string Street { get; set; }
    public string Number { get; set; }

    [DataType(DataType.PostalCode)]
    public string PostalCode { get; set; }
    public string City { get; set; }

    // Navigation props
    public Country Country { get; set; }
    public ICollection<Amenity> Amenities { get; set; }

    // Unshadowed Ids
    public Guid CountryId { get; set; }
}
