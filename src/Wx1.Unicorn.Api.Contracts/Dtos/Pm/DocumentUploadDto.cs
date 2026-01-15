using Microsoft.AspNetCore.Http;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Pm
{
    public class DocumentUploadDto
    {
        public DocumentDto DocumentDto { get; set; }
        public IFormFile File { get; set; }
    }
}
