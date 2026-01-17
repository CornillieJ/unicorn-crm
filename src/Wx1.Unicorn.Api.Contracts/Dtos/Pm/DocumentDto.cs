using System;
using System.Collections.Generic;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Pm;

public class DocumentDto : IDto
{
    public Guid Id { get; set; }
    public string DocumentUrl { get; set; }
    public string Description { get; set; }
    public string Name { get; set; }
    public string ContentType { get; set; }
    public DateTime CreatedAt { get; set; }

    [SwaggerIgnore]
    public DocumentTypeDto Type { get; set; }

    [SwaggerIgnore]
    public ICollection<ProjectDto> Projects { get; set; }

    [SwaggerIgnore]
    public ICollection<MeetingDto> Meetings { get; set; }

    public Guid TypeId { get; set; }
    public ICollection<Guid> MeetingIds { get; set; }
}
