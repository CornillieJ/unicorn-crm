namespace Wx1.Unicorn.Blazor.Models.Crm;

public class DocumentTypeModel : IModel
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

    // Navigation
    public ICollection<DocumentModel> Documents { get; set; }
}
