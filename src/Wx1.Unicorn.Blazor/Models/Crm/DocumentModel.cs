namespace Wx1.Unicorn.Blazor.Models.Crm;

public class DocumentModel : SimpleDocumentModel, IModel
{
    public string ContentType { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation
    public PersonModel Person { get; set; }
    public DocumentTypeModel Type { get; set; }
}
