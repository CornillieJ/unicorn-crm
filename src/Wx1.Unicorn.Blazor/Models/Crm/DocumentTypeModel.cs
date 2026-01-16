namespace Wx1.Unicorn.Blazor.Models.Crm;

public class DocumentTypeModel : LookupModel
{
    // Navigation
    public ICollection<DocumentModel> Documents { get; set; }
}
