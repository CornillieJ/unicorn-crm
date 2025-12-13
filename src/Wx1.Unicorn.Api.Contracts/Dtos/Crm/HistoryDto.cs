using System;
using Swashbuckle.AspNetCore.Annotations;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Crm;

public class HistoryDto : IDto
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    // Navigation
    [SwaggerIgnore]
    public PersonDto Person { get; set; }

    [SwaggerIgnore]
    public HistoryTypeDto HistoryType { get; set; }

    // Ids
    public Guid PersonId { get; set; }
    public Guid HistoryTypeId { get; set; }
}
