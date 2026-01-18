namespace Wx1.Unicorn.Blazor.Models.Crm;

public class SimpleDocumentModel : IModel
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

    // Ids
    public Guid PersonId { get; set; }
    public Guid TypeId { get; set; }
}
