#nullable enable

namespace Wx1.Unicorn.Blazor.Models.Crm;

public class PointOfContactModel : IModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string EmailAddress { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Mobile { get; set; } = string.Empty;

    // Navigation
    public DepartmentModel? Department { get; set; }
    public PersonModel? Person { get; set; }

    // Ids
    public Guid DepartmentId { get; set; }
    public Guid? PersonId { get; set; }
}
