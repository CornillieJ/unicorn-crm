using Microsoft.AspNetCore.Http;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Crm;

public class DocumentUploadDto
{
    public SimpleDocumentDto DocumentDto { get; set; }
    public IFormFile File { get; set; }
}
