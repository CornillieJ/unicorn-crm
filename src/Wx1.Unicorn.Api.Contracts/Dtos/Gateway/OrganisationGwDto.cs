using System.Collections.Generic;
using Swashbuckle.AspNetCore.Annotations;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Gateway;

public class OrganisationGwDto : IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

    // Navigation
    [SwaggerIgnore]
    public OrganisationTypeDto Type { get; set; }

    [SwaggerIgnore]
    public CountryDto Country { get; set; }

    [SwaggerIgnore]
    public ICollection<DepartmentDto> Departments { get; set; }

    // Gateway-specific properties
    [SwaggerIgnore]
    public IEnumerable<MeetingHostGwDto> HostedMeetings { get; set; }

    // Unshadowed ids
    public Guid TypeId { get; set; }
    public Guid? CountryId { get; set; }
    public IEnumerable<Guid> HostedMeetingIds { get; set; }
}
