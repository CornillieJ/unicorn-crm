namespace Wx1.Unicorn.Blazor.Models.Gateway;

public class LogisticGwModel : IModel
{
    public Guid Id { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal Price { get; set; }
    public string ExtraInfo { get; set; }

    public LogisticTypeGwModel TypeGw { get; set; }
    public LocationGwModel StartLocationGw { get; set; }
    public LocationGwModel EndLocationGw { get; set; }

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
