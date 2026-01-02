namespace Wx1.Unicorn.Api.Contracts.Dtos.Gateway;

public class LogisticTypeGwDto : IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    
    // Navigation
    [SwaggerIgnore]
    public ICollection<LogisticGwDto> Logistics { get; set; }
    
}
