using System;
using System.Collections.Generic;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Crm;

public class DocumentTypeDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

    // Navigation
    public ICollection<DocumentDto> Documents { get; set; }
}
