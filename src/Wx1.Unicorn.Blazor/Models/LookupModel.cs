namespace Wx1.Unicorn.Blazor.Models;

/// <summary>
/// Base class for lookup/reference type models (e.g., InsightType, HistoryType, ProjectType, etc.)
/// </summary>
public class LookupModel : IModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}
