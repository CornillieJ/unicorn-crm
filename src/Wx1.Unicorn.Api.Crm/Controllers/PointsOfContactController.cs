using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Crm.Controllers.Base;
using Wx1.Unicorn.Api.Crm.Core.Services;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PointsOfContactController
        : CrudController<PointOfContact, PointOfContactDto, IPointsOfContactService>
    {
        private readonly IPointsOfContactService _pointsOfContactService;

        public PointsOfContactController(
            IPointsOfContactService pointsOfContactService,
            IMapper mapper
        )
            : base(pointsOfContactService, mapper)
        {
            _pointsOfContactService = pointsOfContactService;
        }

        [HttpGet("by-department/{departmentId:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPointsOfContactByDepartment(Guid departmentId)
        {
            var pointsOfContactResult = await _pointsOfContactService.GetByDepartmentIdAsync(
                departmentId
            );
            return pointsOfContactResult.ToActionResult(
                this,
                poc =>
                    Ok(Mapper.Map<IEnumerable<PointOfContact>, IEnumerable<PointOfContactDto>>(poc))
            );
        }

        [HttpGet("by-departmentids/{departmentIds:IEnumerable<Guid>}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPointsOfContactByDepartmentIds(
            IEnumerable<Guid> departmentIds
        )
        {
            var pointsOfContactResult = await _pointsOfContactService.GetByDepartmentIdsAsync(
                departmentIds
            );
            return pointsOfContactResult.ToActionResult(
                this,
                poc =>
                    Ok(Mapper.Map<IEnumerable<PointOfContact>, IEnumerable<PointOfContactDto>>(poc))
            );
        }
    }
}
