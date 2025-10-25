using Wx1.Unicorn.Api.Shared.Entities.Base;

namespace Wx1.Unicorn.Api.Crm.Core.Entities;

public class HistoryType : BaseEntity
{
    public string Name { get; set; }
    public string Description { get; set; }

    // Navigation props
    public ICollection<History> Histories { get; set; }
}
