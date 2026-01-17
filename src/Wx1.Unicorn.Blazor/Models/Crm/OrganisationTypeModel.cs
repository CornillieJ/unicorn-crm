namespace Wx1.Unicorn.Blazor.Models.Crm;

public class OrganisationTypeModel : LookupModel
{
    // Navigation
    public ICollection<OrganisationModel> Organisations { get; set; }
}
