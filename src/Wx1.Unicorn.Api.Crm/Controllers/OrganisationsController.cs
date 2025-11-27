using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos.Crm;
using Wx1.Unicorn.Api.Crm.Controllers.Base;
using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Crm.Core.Services.Interfaces;
using Wx1.Unicorn.Api.Crm.Mappers;
using Wx1.Unicorn.Api.Shared.Mappers.Interfaces;

namespace Wx1.Unicorn.Api.Crm.Controllers;

public class OrganisationsController : CrudController<Organisation, OrganisationDto, IOrganisationsService>
{
    public OrganisationsController(IOrganisationsService organisationsService, IMapper mapper)
        : base(organisationsService, mapper)
    {
    }
}

