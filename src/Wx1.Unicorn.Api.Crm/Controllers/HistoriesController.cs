using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Crm.Services.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HistoriesController : BaseController
    {
        private readonly IHistoriesService _service;
        private readonly IPeopleService _peopleService;
        private readonly IFileService _fileService;
        private readonly IMapper<History, HistoryDto> _mapper;
        private readonly IMapper<Person, PersonDto> _personMapper;
        private readonly IMapper<HistoryType, HistoryTypeDto> _historyTypeMapper;

        public HistoriesController(
            IPeopleService peopleService,
            IMapper<History, HistoryDto> mapper,
            IMapper<Person, PersonDto> personMapper,
            IMapper<HistoryType, HistoryTypeDto> historyTypeMapper
        )
        {
            _service = peopleService.Histories;
            _peopleService = peopleService;
            _personMapper = personMapper;
            _historyTypeMapper = historyTypeMapper;
            _mapper = mapper;
        }

        #region Normal endpoints
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public virtual async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return result.ToActionResult(this, items => Ok(_mapper.ToDto(items)));
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public virtual async Task<IActionResult> GetById(Guid id)
        {
            var result = await _service.GetByIdAsync(id);
            return result.ToActionResult(this, item => Ok(_mapper.ToDto(item)));
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public virtual async Task<IActionResult> Update([FromBody] HistoryDto dto)
        {
            var result = await _service.UpdateAsync(_mapper.ToUpdateRequestModel(dto));
            return result.ToActionResult(this, updated => Ok(_mapper.ToDto(updated)));
        }

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public virtual async Task<IActionResult> Delete(Guid id)
        {
            //Get history
            var historyResult = await _service.GetByIdAsync(id);
            if (!historyResult.IsSuccess)
                return historyResult.ToActionResult(this, Ok);

            //Delete from DB
            var result = await _service.DeleteAsync(id);
            return result.ToActionResult(this, _ => NoContent());
        }
        #endregion Normal endpoints
    }
}
