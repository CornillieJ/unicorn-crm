using System;
using System.Collections.Generic;
using Swashbuckle.AspNetCore.Annotations;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Crm;

public class DocumentTypeDto : IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

    // Navigation
    [SwaggerIgnore]
    public ICollection<DocumentDto> Documents { get; set; }
}
