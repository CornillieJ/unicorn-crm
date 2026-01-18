namespace Wx1.Unicorn.Blazor.Models.Gateway;

public class RelationGwModel : IModel
{
    public Guid Id { get; set; }

    public PersonGwModel Person1 { get; set; }
    public PersonGwModel Person2 { get; set; }

    // Gateway-specific properties
    public EncounterGwModel EncounterGw { get; set; }

    // Ids
    public Guid Person1Id { get; set; }
    public Guid Person2Id { get; set; }
    public Guid EncounterId { get; set; }
}
