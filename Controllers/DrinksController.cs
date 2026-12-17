using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NhaMinh.API.DTOs;
using NhaMinh.API.Interfaces;
namespace NhaMinh.API.Controllers;
/// <summary>Tra cứu và quản lý món nước.</summary>
[ApiController, Route("api/drinks"), Authorize]
public class DrinksController : ControllerBase
{
    private readonly IDrinkService _service;
    public DrinksController(IDrinkService service) { _service = service; }
    [HttpGet, AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<DrinkDto>>> List(int? categoryId, string? keyword, bool onlyAvailable, CancellationToken ct)
    { return Ok(await _service.ListAsync(categoryId, keyword, onlyAvailable, ct)); }
    [HttpGet("{id:int}"), AllowAnonymous]
    public async Task<ActionResult<DrinkDto>> Get(int id, CancellationToken ct)
    { return Ok(await _service.GetAsync(id, ct)); }
    [HttpPost, HttpPut("{id:int?}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Save(int? id, UpsertDrinkDto request, CancellationToken ct)
    { request.Id = id ?? request.Id; await _service.SaveAsync(request.Id, request, ct); return NoContent(); }
    [HttpDelete("{id:int}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    { await _service.DeleteAsync(id, ct); return NoContent(); }
    [HttpPatch("{id:int}/availability"), Authorize(Roles = "Admin,Staff,Barista,Server")]
    public async Task<IActionResult> UpdateAvailability(int id, UpdateAvailabilityDto request, CancellationToken ct)
    { await _service.UpdateAvailabilityAsync(id, request.IsAvailable, ct); return Ok(new { id, isAvailable = request.IsAvailable }); }
}

public sealed class UpdateAvailabilityDto
{
    public bool IsAvailable { get; set; }
}
