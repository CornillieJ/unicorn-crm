using System;
using System.Collections.Generic;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Pm;

public class ProjectDto: IDto
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string GeographicZone { get; set; }

    public ProjectTypeDto ProjectType { get; set; }
    public ProjectStatusDto ProjectStatus { get; set; }
    public RequestStatusDto RequestStatus { get; set; }
    public ProgressStatusDto ProgressStatus { get; set; }
    public ClassificationLevelDto ClassificationLevel { get; set; }
    public ICollection<EventDto> Events { get; set; }
    public ICollection<TopicDto> Topics { get; set; }
    public ICollection<DocumentDto> Documents { get; set; }

    public Guid ProjectTypeId { get; set; }
    public Guid ProjectStatusId { get; set; }
    public Guid? ClassificationLevelId { get; set; }
    public Guid RequestStatusId { get; set; }
    public Guid ProgressStatusId { get; set; }
}
