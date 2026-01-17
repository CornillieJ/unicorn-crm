namespace Wx1.Unicorn.Blazor.Models.Gateway;

/// <summary>
/// Unified Security Level Model that combines both Clearance (CRM) and Classification (PM) concepts.
/// The backend will ensure that clearance levels and classification levels remain synchronized.
/// Level 1 clearance matches Level 1 classification, etc.
/// </summary>
public class ClassificationGwModel : IModel
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public int Level { get; set; }

    // Navigation
    public ICollection<PersonGwModel> People { get; set; }
    public ICollection<ProjectGwModel> Projects { get; set; }
    public ICollection<MeetingGwModel> Meetings { get; set; }
    public IEnumerable<LogisticGwModel> Logistics { get; set; }
}
