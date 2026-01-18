namespace Wx1.Unicorn.Blazor.Models.Gateway;

public class MeetingHostGwModel : IModel
{
    public Guid Id { get; set; }

    // CRM Ids
    public Guid OrganisationId { get; set; }

    // PM Ids
    public Guid MeetingId { get; set; }
}
