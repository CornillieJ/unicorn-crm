namespace Wx1.Unicorn.Blazor.Models.Crm;

public class RelationModel : IModel
{
    public Guid Id { get; set; }

    public PersonModel Person1 { get; set; }
    public PersonModel Person2 { get; set; }

    public Guid Person1Id { get; set; }
    public Guid Person2Id { get; set; }
}
