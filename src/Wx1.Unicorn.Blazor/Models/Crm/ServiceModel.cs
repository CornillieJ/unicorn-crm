using System.ComponentModel.DataAnnotations;

namespace Wx1.Unicorn.Blazor.Models.Crm;

public class ServiceModel : IModel
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Street { get; set; }
    public string Number { get; set; }

    [DataType(DataType.PostalCode)]
    public string PostalCode { get; set; }
    public string City { get; set; }

    // Navigation
    public CountryModel Country { get; set; }
    public ICollection<AmenityModel> Amenities { get; set; }

    // Ids
    public Guid CountryId { get; set; }
    public IEnumerable<Guid> AmenityIds { get; set; }
}
