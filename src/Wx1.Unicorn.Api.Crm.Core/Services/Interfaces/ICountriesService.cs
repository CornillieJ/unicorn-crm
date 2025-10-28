using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Shared.Services.Interfaces;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Crm.Core.Services.Interfaces
{
    public interface ICountriesService : IHasCrud<Country>
    {
        Task<ResultModel<IEnumerable<Service>>> GetServicesByCountyIdAsync(Guid countryId);
        Task<ResultModel<IEnumerable<Organisation>>> GetOrganisationsByCountryIdAsync(
            Guid countryId
        );
        Task<ResultModel<IEnumerable<Person>>> GetPeopleByCountryIdAsync(Guid countryId);
        Task<ResultModel<bool>> IsAbbreviationUniqueAsync(
            string abbreviation,
            Guid? ignoreId = null
        );
        Task<ResultModel<int>> GetServiceCountByCountryIdAsync(Guid countryId);
        Task<ResultModel<int>> GetOrganisationCountByCountryIdAsync(Guid countryId);
    }
}
