using System;
using System.Collections.Generic;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Pm;

public class ProjectDto : IDto
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string GeographicZone { get; set; }

    [SwaggerIgnore]
    public ProjectTypeDto ProjectType { get; set; }

    [SwaggerIgnore]
    public ProjectStatusDto ProjectStatus { get; set; }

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

    public Guid ProjectTypeId { get; set; }
    public Guid ProjectStatusId { get; set; }
    public Guid? ClassificationLevelId { get; set; }
    public Guid RequestStatusId { get; set; }
    public Guid ProgressStatusId { get; set; }
}
