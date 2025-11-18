using System;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Crm;

public class PointOfContactDto: IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string EmailAddress { get; set; }
    public string Phone { get; set; }
    public string Mobile { get; set; }

    // Navigation
    public DepartmentDto Department { get; set; }
    public PersonDto? Person { get; set; }

    // Ids
    public Guid DepartmentId { get; set; }
    public Guid? PersonId { get; set; }
}
