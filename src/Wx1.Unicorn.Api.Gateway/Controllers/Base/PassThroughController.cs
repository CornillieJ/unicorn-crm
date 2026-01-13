using Microsoft.AspNetCore.Mvc;
using Wx1.Unicorn.Api.Contracts.Dtos;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Shared.Extensions;

namespace Wx1.Unicorn.Api.Gateway.Controllers.Base;

[ApiController]
[Route("api/[controller]")]
public class PassThroughController<T> : Controller
    where T : IDto
{
    protected IApiService ApiService { get; }
    protected string EndpointUrl { get; }

    public PassThroughController(IApiService apiService, string endpointUrl)
    {
        ApiService = apiService;
        EndpointUrl = endpointUrl;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllAsync()
    {
        var result = await ApiService.GetAsync<IEnumerable<T>>(EndpointUrl);
        return result.ToActionResult(this, x => Ok(x));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByIdAsync(Guid id)
    {
        var result = await ApiService.GetAsync<T>(EndpointUrl, id);
        return result.ToActionResult(this, x => Ok(x));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> PostAsync(T dto)
    {
        var result = await ApiService.PostAsync<T>(EndpointUrl, dto);
        return result.ToActionResult(
            this,
            x => CreatedAtAction(nameof(GetByIdAsync), new { id = x.Id }, x)
        );
    }

    [HttpPut]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> PutAsync(T dto)
    {
        var result = await ApiService.PutAsync<T>(EndpointUrl, dto);
        return result.ToActionResult(this, x => Ok(x));
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteAsync(Guid id)
    {
        var result = await ApiService.DeleteAsync(EndpointUrl, id.ToString());
        return result.ToActionResult(this, x => NoContent());
    }

    protected async Task<IActionResult> GetSubEndpoint<TSub>(Guid id, string sub)
    {
        var result = await ApiService.GetAsync<TSub>($"{EndpointUrl}/{id}/{sub}");
        return result.ToActionResult(this, x => Ok(x));
    }
}
