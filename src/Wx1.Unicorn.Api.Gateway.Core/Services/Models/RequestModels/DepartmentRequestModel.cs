using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Shared.Services.Models.Interfaces;

namespace Wx1.Unicorn.Api.Gateway.Core.Services.Models.RequestModels
{
    public class DepartmentRequestModel : IUpdateRequestModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Street { get; set; }
        public string Number { get; set; }
        public string PostalCode { get; set; }
        public string City { get; set; }

        public OrganisationDto Organisation { get; set; }
        public ICollection<PointOfContactDto> PointsOfContact { get; set; }
        public ICollection<PersonDto> People { get; set; }
        public ICollection<LicensePlateDto> LicensePlates { get; set; }
    }
}
