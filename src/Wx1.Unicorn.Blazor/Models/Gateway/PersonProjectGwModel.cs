namespace Wx1.Unicorn.Blazor.Models.Gateway;

public class PersonProjectGwModel : IModel
{
    public Guid Id { get; set; }

    // CRM Ids
    public Guid PersonId { get; set; }

    // PM Ids
    public Guid ProjectId { get; set; }
}
