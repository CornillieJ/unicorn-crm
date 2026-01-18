namespace Wx1.Unicorn.Blazor.Models.Crm;

public class HistoryModel : IModel
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    // Navigation
    public PersonModel Person { get; set; }
    public HistoryTypeModel HistoryType { get; set; }

    // Ids
    public Guid PersonId { get; set; }
    public Guid HistoryTypeId { get; set; }
}
