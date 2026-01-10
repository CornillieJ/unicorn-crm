namespace Wx1.Unicorn.Api.Contracts.Dtos.Crm;

public class SimpleDocumentDto : IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

    // Ids
    public Guid PersonId { get; set; }
    public Guid TypeId { get; set; }
}
