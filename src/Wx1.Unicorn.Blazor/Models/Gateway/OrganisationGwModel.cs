using Wx1.Unicorn.Blazor.Models.Crm;

namespace Wx1.Unicorn.Blazor.Models.Gateway;

public class OrganisationGwModel : IModel
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

    // Navigation
    public OrganisationTypeModel Type { get; set; }
    public CountryModel Country { get; set; }
    public ICollection<DepartmentModel> Departments { get; set; }

    // Gateway-specific properties
    public IEnumerable<MeetingHostGwModel> HostedMeetings { get; set; }

    // Unshadowed ids
    public Guid TypeId { get; set; }
    public Guid? CountryId { get; set; }
    public IEnumerable<Guid> HostedMeetingIds { get; set; }
}
