using Wx1.Unicorn.Api.Shared.Entities.Base;
namespace Wx1.Unicorn.Api.Gateway.Core.Entities;

public class Location : BaseEntity
{
    public string Name { get; set; }
    public string Street { get; set; }
    public string Number { get; set; }
    public string City { get; set; }
    public string PostalCode { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public ICollection<Logistic> LogisticsAtThisLocation { get; set; }

    // Unshadowed Ids
    public ICollection<Guid> MeetingIds { get; set; }

}
