using Swashbuckle.AspNetCore.Annotations;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Crm;

public class DocumentDto : IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string ContentType { get; set; }

    // Navigation props
    [SwaggerIgnore]
    public PersonDto Person { get; set; }

    [SwaggerIgnore]
    public DocumentTypeDto Type { get; set; }

    // Ids
    public Guid PersonId { get; set; }
    public Guid TypeId { get; set; }
}
