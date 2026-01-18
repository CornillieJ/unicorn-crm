using Swashbuckle.AspNetCore.Annotations;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Crm;

public class DocumentDto : SimpleDocumentDto, IDto
{
    //public Guid Id { get; set; }
    public string ContentType { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation props
    [SwaggerIgnore]
    public PersonDto Person { get; set; }

    [SwaggerIgnore]
    public DocumentTypeDto Type { get; set; }
}
