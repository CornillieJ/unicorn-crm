using System;
using System.Collections.Generic;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Crm;

public class LicensePlateDto: IDto
{
    public Guid Id { get; set; }
    public string Plate { get; set; }

    // Navigation
    public ICollection<DepartmentDto> Departments { get; set; }
    public ICollection<PersonDto> People { get; set; }
}
