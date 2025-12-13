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
    public interface IOrganisationsService : IHasCrud<Organisation>
    {
        IOrganisationTypesService Types { get; }

        Task<ResultModel<IEnumerable<Organisation>>> GetOrganisationsByOrganisationTypeIdAsync(
            Guid organisationTypeId
        );
    }
}
