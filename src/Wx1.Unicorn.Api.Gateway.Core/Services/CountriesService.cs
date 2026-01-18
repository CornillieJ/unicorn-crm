using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Gateway.Core.Data;
using Wx1.Unicorn.Api.Gateway.Core.Extensions;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Shared;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Core.Services
{
    public class CountriesService : ICountriesService
    {
        //Empty Now Might Be Usefull later
        private readonly ICrmApiService _crmApiService;
        private readonly IPmApiService _pmApiService;
        private readonly ApplicationDbContext _dbContext;

        public CountriesService(
            ApplicationDbContext dbContext,
            ICrmApiService crmApiService,
            IPmApiService pmApiService
        )
        {
            _dbContext = dbContext;
            _crmApiService = crmApiService;
            _pmApiService = pmApiService;
        }
    }
}
