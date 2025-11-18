using System;
using Swashbuckle.AspNetCore.Annotations;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Crm;

public class PointOfContactDto : IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string EmailAddress { get; set; }
    public string Phone { get; set; }
    public string Mobile { get; set; }

    // Navigation
    [SwaggerIgnore]
    public DepartmentDto Department { get; set; }

    [SwaggerIgnore]
    public PersonDto? Person { get; set; }

    // Ids
    public Guid DepartmentId { get; set; }
    public Guid? PersonId { get; set; }
}
