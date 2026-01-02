namespace Wx1.Unicorn.Api.Contracts.Dtos.Gateway;

public class PersonProjectGwDto : IDto
{
    public Guid Id { get; set; }
    
    // CRM Ids
    public Guid PersonId { get; set; }
    // PM Ids
    public Guid ProjectId { get; set; }
}
