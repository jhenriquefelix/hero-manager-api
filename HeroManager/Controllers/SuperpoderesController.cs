using HeroManager.Application.Dtos;
using HeroManager.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace HeroManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SuperpoderesController(SuperpoderService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(List<SuperpoderDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct) =>
           Ok(await service.ListAsync(ct));

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(SuperpoderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById([FromRoute] int id, CancellationToken ct)
    {
        var sp = await service.GetAsync(id, ct);
        return sp is null ? NotFound(new { message = "Superpoder não encontrado." }) : Ok(sp);
    }
}
