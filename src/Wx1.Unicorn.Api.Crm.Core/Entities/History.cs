using System.ComponentModel.DataAnnotations;
using Wx1.Unicorn.Api.Shared.Entities.Base;

namespace Wx1.Unicorn.Api.Crm.Core.Entities;

public class History : BaseEntity
{
    public string Title { get; set; }
    public string Description { get; set; }

    [DataType(DataType.Date)]
    public DateTime StartDate { get; set; }

    [DataType(DataType.Date)]
    public DateTime EndDate { get; set; }

    // Navigation props
    public Person Person { get; set; }
    public HistoryType HistoryType { get; set; }

    // Unshadowed Ids
    public Guid PersonId { get; set; }
    public Guid HistoryTypeId { get; set; }
}
