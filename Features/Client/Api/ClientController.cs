using FuelTrack.Api.Features.Client.Domain;
using Microsoft.AspNetCore.Mvc;

namespace FuelTrack.Api.Features.Client.Api;

[ApiController]
[Route("api/client")]
public class ClientController : ControllerBase
{
    private readonly IClientRepository _repository;

    public ClientController(IClientRepository repository)
    {
        _repository = repository;
    }

    // GET /api/client/kpis
    [HttpGet("kpis")]
    public async Task<ActionResult<ClientKpis>> GetClientKpis()
    {
        var kpis = await _repository.GetClientKpisAsync(clientId: null);
        return Ok(kpis);
    }
}
