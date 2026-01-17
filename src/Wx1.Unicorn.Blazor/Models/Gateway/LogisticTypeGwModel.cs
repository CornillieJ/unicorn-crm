namespace Wx1.Unicorn.Blazor.Models.Gateway;

public class LogisticTypeGwModel : IModel
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

    // Navigation
    public ICollection<LogisticGwModel> Logistics { get; set; }
}
