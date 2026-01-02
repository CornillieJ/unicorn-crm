namespace Wx1.Unicorn.Api.Contracts.Dtos.Gateway;

public class EncounterGwDto : IDto
{
    public Guid Id { get; set; }
    
    // CRM Ids
    public Guid RelationId { get; set; }
    // PM Ids
    public Guid MeetingId { get; set; }
}
