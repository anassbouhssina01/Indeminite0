using IndemnitySystem.Application.Common.Models;
using IndemnitySystem.Application.Features.RegistryEntries.Dtos;
using IndemnitySystem.Application.Features.RegistryEntries.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace IndemnitySystem.Web.Controllers;

[Authorize(Roles = "Admin,AgentBureauOrdre")]
[ApiController]
[Route("api/[controller]")]
public class RegistryController : ControllerBase
{
    private readonly IMediator _mediator;

    public RegistryController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<PaginatedList<RegistryEntryDto>>> GetRegistryEntries([FromQuery] GetRegistryEntriesQuery query)
    {
        return await _mediator.Send(query);
    }
}
