namespace Wx1.Unicorn.Blazor.Models.Crm;

public class InsightTypeModel : IModel
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

    // Navigation
    public ICollection<InsightModel> Insights { get; set; }
}
