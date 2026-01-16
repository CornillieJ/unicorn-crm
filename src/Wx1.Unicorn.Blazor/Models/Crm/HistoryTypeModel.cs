namespace Wx1.Unicorn.Blazor.Models.Crm;

public class HistoryTypeModel : LookupModel
{
    // Navigation
    public ICollection<HistoryModel> Histories { get; set; }
}
