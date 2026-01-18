using System.ComponentModel.DataAnnotations;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;

public class PersonCreateRequestModel : ICreateRequestModel
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string Mobile { get; set; }
    public string Street { get; set; }
    public string Number { get; set; }

    [DataType(DataType.PostalCode)]
    public string PostalCode { get; set; }
    public string City { get; set; }
    public string Website { get; set; }
    public Guid? DepartmentId { get; set; }
    public Guid? CountryId { get; set; }
    public Guid? ClearanceLevelId { get; set; }
    public IEnumerable<Guid> PositionIds { get; set; }
    public IEnumerable<Guid> LicensePlateIds { get; set; }
}
