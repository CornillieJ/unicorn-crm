using Swashbuckle.AspNetCore.Annotations;

namespace Wx1.Unicorn.Api.Contracts.Dtos.Gateway;

public class RelationGwDto : IDto
{
    public Guid Id { get; set; }

    [SwaggerIgnore]
    public PersonGwDto Person1 { get; set; }

    [SwaggerIgnore]
    public PersonGwDto Person2 { get; set; }

    // Gateway-specific properties
    [SwaggerIgnore]
    public EncounterGwDto EncounterGw { get; set; }

    // Ids
    public Guid Person1Id { get; set; }
    public Guid Person2Id { get; set; }
    public Guid EncounterId { get; set; }
}
