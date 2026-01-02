namespace Wx1.Unicorn.Api.Contracts.Dtos.Gateway;

public class MeetingHostGwDto : IDto
{
    public Guid Id { get; set; }
    
    // CRM Ids
    public Guid OrganisationId { get; set; }
    // PM Ids
    public Guid MeetingId { get; set; }
}
