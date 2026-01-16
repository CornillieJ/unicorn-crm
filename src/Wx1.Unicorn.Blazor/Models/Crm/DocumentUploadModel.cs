using Microsoft.AspNetCore.Components.Forms;

namespace Wx1.Unicorn.Blazor.Models.Crm;

public class DocumentUploadModel
{
    public SimpleDocumentModel DocumentModel { get; set; }
    public IBrowserFile File { get; set; }
}
