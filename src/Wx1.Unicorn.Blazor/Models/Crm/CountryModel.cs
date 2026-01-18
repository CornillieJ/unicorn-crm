namespace Wx1.Unicorn.Blazor.Models.Crm;

public class CountryModel : IModel
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Abbreviation { get; set; }

    // Navigation
    public ICollection<ServiceModel> Services { get; set; }
    public ICollection<OrganisationModel> Organisations { get; set; }
    public ICollection<PersonModel> People { get; set; }
}
