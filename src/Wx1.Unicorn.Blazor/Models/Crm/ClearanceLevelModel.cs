namespace Wx1.Unicorn.Blazor.Models.Crm;

public class ClearanceLevelModel : IModel
{
    public Guid Id { get; set; }
    public string Name { get; set; }

    // Navigation
    public ICollection<PersonModel> People { get; set; }
}
