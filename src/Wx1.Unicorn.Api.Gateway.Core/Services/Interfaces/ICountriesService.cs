using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Contracts.Dtos.Pm;
using Wx1.Unicorn.Api.Shared.Services.Models.ResultModels;

namespace Wx1.Unicorn.Api.Gateway.Core.Services.Interfaces
{
    public interface ICountriesService
    {
        Task<ResultModel<IEnumerable<CountryDto>>> GetAllAsync();

        Task<ResultModel<CountryDto>> GetByIdAsync(Guid id);

        Task<ResultModel<CountryDto>> CreateAsync(CountryDto dto);

        Task<ResultModel<CountryDto>> UpdateAsync(Guid id, CountryDto dto);

        Task<ResultModel<bool>> DeleteAsync(Guid id);


        Task<ResultModel<IEnumerable<MeetingDto>>> GetHostedMeetings(Guid countryId);
        Task<ResultModel<IEnumerable<ProjectDto>>> GetHostedProjects(Guid countryId);
    }
}
