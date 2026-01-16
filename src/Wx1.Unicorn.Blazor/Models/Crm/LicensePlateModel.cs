namespace Wx1.Unicorn.Blazor.Models.Crm;

public class LicensePlateModel : IModel
{
    public Guid Id { get; set; }
    public string Plate { get; set; }

    // Navigation
    public IEnumerable<DepartmentModel> Departments { get; set; }
    public IEnumerable<PersonModel> People { get; set; }
}
