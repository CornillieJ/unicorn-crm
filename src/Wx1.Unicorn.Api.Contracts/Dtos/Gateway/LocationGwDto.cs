namespace Wx1.Unicorn.Api.Contracts.Dtos.Gateway;

public class LocationGwDto : IDto
{
    public Guid Id { get; set; }

    public string Name { get; set; }
    public string Street { get; set; }
    public string Number { get; set; }
    public string City { get; set; }
    public string PostalCode { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }

    // PM Ids
    [SwaggerIgnore]
    public ICollection<Guid> MeetingIds { get; set; }

    [SwaggerIgnore]
    public ICollection<Guid> LogisticsWithThisStartLocation { get; set; }

    [SwaggerIgnore]
    public ICollection<Guid> LogisticsWithThisEndLocation { get; set; }
}
