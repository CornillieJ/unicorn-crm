using System;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Crm;

public class DocumentDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string ContentType { get; set; }

    // Navigation props
    public PersonDto Person { get; set; }
    public DocumentTypeDto Type { get; set; }

    // Ids
    public Guid PersonId { get; set; }
    public Guid TypeId { get; set; }
}
