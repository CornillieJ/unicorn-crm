namespace Wx1.Unicorn.Blazor.Models.Crm;

public class InsightTypeModel : LookupModel
{
    // Navigation
    public ICollection<InsightModel> Insights { get; set; }
}
