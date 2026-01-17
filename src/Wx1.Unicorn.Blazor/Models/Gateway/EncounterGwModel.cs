namespace Wx1.Unicorn.Blazor.Models.Gateway;

public class EncounterGwModel : IModel
{
    public Guid Id { get; set; }

    // CRM Ids
    public Guid RelationId { get; set; }

    // PM Ids
    public Guid MeetingId { get; set; }
}
