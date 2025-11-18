using Swashbuckle.AspNetCore.Annotations;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Crm;

public class LicensePlateDto : IDto
{
    public Guid Id { get; set; }
    public string Plate { get; set; }

    // Navigation
    [SwaggerIgnore]
    public IEnumerable<DepartmentDto> Departments { get; set; }

    [SwaggerIgnore]
    public IEnumerable<PersonDto> People { get; set; }
}
