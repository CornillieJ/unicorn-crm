namespace Wx1.Unicorn.Blazor.Models.Crm;

public class PositionModel : IModel
{
    public Guid Id { get; set; }
    public string Title { get; set; }

    // Navigation
    public ICollection<PersonModel> People { get; set; }
}
