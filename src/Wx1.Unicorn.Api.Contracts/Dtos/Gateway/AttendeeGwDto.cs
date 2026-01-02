namespace Wx1.Unicorn.Api.Contracts.Dtos.Gateway;

public class AttendeeGwDto : IDto
{
    public Guid Id { get; set; }
    
    public int SeatNumber { get; set; }
    public Guid MeetingId { get; set; }
    public Guid PositionId { get; set; }
    public Guid PersonId { get; set; }
    
    // Navigation
    [SwaggerIgnore]
    public IEnumerable<LogisticGwDto> Logistics { get; set; }
    
    public IEnumerable<Guid> LogisticsIds { get; set; }
}