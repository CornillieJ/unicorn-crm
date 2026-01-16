namespace Wx1.Unicorn.Blazor.Models.Crm;

public class OrganisationTypeModel : IModel
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

    // Navigation
    public ICollection<OrganisationModel> Organisations { get; set; }
}
