using System.Collections.Generic;
using Swashbuckle.AspNetCore.Annotations;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Gateway;

public class ProjectGwDto : IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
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
    public ClassificationGwDto Classification { get; set; }

    [SwaggerIgnore]
    public ICollection<EventDto> Events { get; set; }

    [SwaggerIgnore]
    public ICollection<TopicDto> Topics { get; set; }

    [SwaggerIgnore]
    public ICollection<DocumentDto> Documents { get; set; }

    // Gateway-specific properties
    [SwaggerIgnore]
    public IEnumerable<PersonProjectGwDto> PeopleInProject { get; set; }

    // Ids
    public Guid ProjectTypeId { get; set; }
    public Guid ProjectStatusId { get; set; }
    public Guid RequestStatusId { get; set; }
    public Guid ProgressStatusId { get; set; }
    public Guid SecurityLevelId { get; set; }
    public IEnumerable<Guid> PeopleInProjectIds { get; set; }
}
