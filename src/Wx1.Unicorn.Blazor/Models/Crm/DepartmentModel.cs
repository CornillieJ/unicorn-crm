namespace Wx1.Unicorn.Blazor.Models.Crm;

public class DepartmentModel : IModel
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Street { get; set; }
    public string Number { get; set; }
    public string PostalCode { get; set; }
    public string City { get; set; }

    public Guid OrganisationId { get; set; }

    // Navigation
    public OrganisationModel Organisation { get; set; }
    public ICollection<PointOfContactModel> PointsOfContact { get; set; }
    public ICollection<PersonModel> People { get; set; }
    public ICollection<LicensePlateModel> LicensePlates { get; set; }
}
