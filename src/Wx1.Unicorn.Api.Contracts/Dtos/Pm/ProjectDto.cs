using System;
using System.Collections.Generic;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Pm;

public class ProjectDto : IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string GeographicZone { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    [SwaggerIgnore]
    public ProjectTypeDto ProjectType { get; set; }

    [SwaggerIgnore]
    public RequestStatusDto RequestStatus { get; set; }

    [SwaggerIgnore]
    public ProgressStatusDto ProgressStatus { get; set; }

    [SwaggerIgnore]
    public ClassificationLevelDto ClassificationLevel { get; set; }

    [SwaggerIgnore]
    public ICollection<EventDto> Events { get; set; }

    [SwaggerIgnore]
    public ICollection<TopicDto> Topics { get; set; }

    [SwaggerIgnore]
    public ICollection<DocumentDto> Documents { get; set; }
}
