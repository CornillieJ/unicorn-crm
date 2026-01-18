namespace Wx1.Unicorn.Blazor.Models.Gateway;

public class LogisticProgressStatusGwModel : IModel
{
    public Guid Id { get; set; }

    public string Name { get; set; }
    public string Description { get; set; }

    public IEnumerable<Guid> LogisticsIds { get; set; }
}
