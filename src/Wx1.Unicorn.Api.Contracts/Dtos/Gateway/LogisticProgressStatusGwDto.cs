namespace Wx1.Unicorn.Api.Contracts.Dtos.Gateway;

public class LogisticProgressStatusGwDto : IDto
{
    public Guid Id { get; set; }
    
    public string Name { get; set; }
    public string Description { get; set; }
    
    public IEnumerable<Guid> LogisticsIds { get; set; }
}
