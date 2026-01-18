namespace Wx1.Unicorn.Blazor.Models.Crm;

public class InsightModel : IModel
{
    public Guid Id { get; set; }
    public string Content { get; set; }

    // Navigation
    public PersonModel Person { get; set; }
    public InsightTypeModel Type { get; set; }

    // Ids
    public Guid PersonId { get; set; }
    public Guid TypeId { get; set; }
}
