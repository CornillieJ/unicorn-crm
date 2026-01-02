namespace Wx1.Unicorn.Api.Contracts.Dtos.Gateway;

public class LogisticGwDto : IDto
{
    public Guid Id { get; set; }
    
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal Price { get; set; }
    public string ExtraInfo { get; set; }
    
    public LogisticTypeGwDto TypeGw { get; set; }
    public LocationGwDto StartLocationGw { get; set; }
    public LocationGwDto EndLocationGw { get; set; }
    
    // CRM Ids
    public IEnumerable<Guid> AttendeeIds { get; set; }
    public Guid ServiceId { get; set; }
    
    // PM Ids
    public Guid SecurityLevelId { get; set; }
    
    // unshadowed ids
    public Guid TypeId { get; set; }
    public Guid ProgressStatusId { get; set; }
    public Guid StartLocationId { get; set; }
    public Guid EndLocationId { get; set; }
}