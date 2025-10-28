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
        //Possibly move this to IHasCrud? as a just checkifunique method that also checks the full country name
        Task<ResultModel<bool>> IsAbbreviationUniqueAsync(
            string abbreviation,
            Guid? ignoreId = null
        );
    }
}
