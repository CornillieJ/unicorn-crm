using System;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Crm;

public class DocumentDto: IDto
{
    public Guid Id { get; set; }
    public string DocumentUrl { get; set; }
    public string Description { get; set; }

    // Navigation props
    public PersonDto Person { get; set; }
    public DocumentTypeDto Type { get; set; }

    // Ids
    public Guid PersonId { get; set; }
    public Guid TypeId { get; set; }
}
