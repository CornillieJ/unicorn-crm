using System.ComponentModel.DataAnnotations;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Core.Services.Models.RequestModels;

public class ServiceCreateRequestModel : ICreateRequestModel
{
    public string Name { get; set; }
    public string Street { get; set; }
    public string Number { get; set; }

    [DataType(DataType.PostalCode)]
    public string PostalCode { get; set; }
    public string City { get; set; }
    public Guid CountryId { get; set; }
    public IEnumerable<Guid> AmenitiesIds { get; set; }
}
