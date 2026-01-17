using Microsoft.AspNetCore.Components.Forms;

namespace Wx1.Unicorn.Blazor.Models.Pm;

public class DocumentUploadModel
{
    public DocumentModel DocumentModel { get; set; }
    public IBrowserFile File { get; set; }
}
