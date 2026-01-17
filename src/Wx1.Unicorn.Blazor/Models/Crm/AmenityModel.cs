namespace Wx1.Unicorn.Blazor.Models.Crm;

public class AmenityModel : IModel
{
    public Guid Id { get; set; }
    public string Name { get; set; }

    // Navigation
    public ICollection<ServiceModel> Services { get; set; }
}
