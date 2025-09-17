using HeroManager.Application.Dtos;
using HeroManager.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace HeroManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HeroisController(HeroiService service) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(CreateHeroiDto dto, CancellationToken ct)
    {
        try
        {
            var result = await service.CreateAsync(dto, ct);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct)
    {
        var list = await service.ListAsync(ct);
        if (list.Count == 0) return NoContent();
        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var h = await service.GetAsync(id, ct);
        return h is null ? NotFound(new { message = "Herói não encontrado." }) : Ok(h);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateHeroiDto dto, CancellationToken ct)
    {
        try
        {
            var h = await service.UpdateAsync(id, dto, ct);
            return h is null ? NotFound(new { message = "Herói não encontrado." }) : Ok(h);
        }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var ok = await service.DeleteAsync(id, ct);
        return ok ? Ok(new { message = "Herói excluído com sucesso." }) : NotFound(new { message = "Herói não encontrado." });
    }
}
