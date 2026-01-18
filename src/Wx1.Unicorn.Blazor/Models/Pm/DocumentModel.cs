namespace Wx1.Unicorn.Blazor.Models.Pm;

public class DocumentModel : IModel
{
    public Guid Id { get; set; }
    public string DocumentUrl { get; set; }
    public string Description { get; set; }
    public string Name { get; set; }
    public string ContentType { get; set; }
    public DateTime CreatedAt { get; set; }

    public DocumentTypeModel Type { get; set; }
    public ICollection<ProjectModel> Projects { get; set; }
    public ICollection<MeetingModel> Meetings { get; set; }

    public Guid TypeId { get; set; }
    public ICollection<Guid> MeetingIds { get; set; }
}
