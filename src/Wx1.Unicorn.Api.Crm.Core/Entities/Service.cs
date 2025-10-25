using Wx1.Unicorn.Api.Shared.Entities.Base;
namespace Wx1.Unicorn.Api.Crm.Core.Entities;

public class Service : BaseEntity
{
    public string Name { get; set; }
    public string Address { get; set; }

    // Navigation props
    public Country Country { get; set; }
    public ICollection<Amenity> Amenities { get; set; }
    
    // Unshadowed Ids
    public Guid CountryId { get; set; }
}