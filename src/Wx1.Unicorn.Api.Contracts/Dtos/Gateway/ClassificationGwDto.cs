using System.Collections.Generic;
using Swashbuckle.AspNetCore.Annotations;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Gateway;

/// <summary>
/// Unified Security Level DTO that combines both Clearance (CRM) and Classification (PM) concepts.
/// The backend will ensure that clearance levels and classification levels remain synchronized.
/// Level 1 clearance matches Level 1 classification, etc.
/// </summary>
public class ClassificationGwDto : IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public int Level { get; set; }

    // Navigation
    [SwaggerIgnore]
    public ICollection<PersonGwDto> People { get; set; }

    [SwaggerIgnore]
    public ICollection<ProjectGwDto> Projects { get; set; }

    [SwaggerIgnore]
    public ICollection<MeetingGwDto> Meetings { get; set; }

    [SwaggerIgnore]
    public IEnumerable<LogisticGwDto> Logistics { get; set; }
}
