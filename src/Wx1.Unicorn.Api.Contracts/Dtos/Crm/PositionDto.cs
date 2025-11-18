using System;
using System.Collections.Generic;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Crm;

public class PositionDto: IDto
{
    public Guid Id { get; set; }
    public string Title { get; set; }

    // Navigation
    public ICollection<PersonDto> People { get; set; }
}
