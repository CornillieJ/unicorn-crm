using System;
using System.Collections.Generic;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Pm;

public class DocumentDto: IDto
{
    public Guid Id { get; set; }
    public string DocumentUrl { get; set; }
    public string Description { get; set; }

    public DocumentTypeDto Type { get; set; }
    public ICollection<ProjectDto> Projects { get; set; }
    public ICollection<MeetingDto> Meetings { get; set; }

    public Guid TypeId { get; set; }
}
