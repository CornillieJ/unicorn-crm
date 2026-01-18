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

    // Navigation props
    public ICollection<Logistic> LogisticsWithThisStartLocation { get; set; }
    public ICollection<Logistic> LogisticsWithThisEndLocation { get; set; }

    public ICollection<LocationMeeting> LocationMeetings { get; set; }
}
