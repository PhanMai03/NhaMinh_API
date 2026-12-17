using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NhaMinh.API.DTOs;
using NhaMinh.API.Interfaces;
namespace NhaMinh.API.Controllers;
/// <summary>Quản lý topping.</summary>
[ApiController, Route("api/toppings"), Authorize]
public class ToppingsController : ControllerBase
{
    private readonly IMenuMasterService _service;
    public ToppingsController(IMenuMasterService service) { _service = service; }
    [HttpGet, AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<ToppingDto>>> List(bool onlyAvailable, CancellationToken ct)
    { return Ok(await _service.ListToppingsAsync(onlyAvailable, ct)); }
    [HttpPost, HttpPut("{id:int?}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Save(int? id, UpsertToppingDto request, CancellationToken ct)
    { request.Id = id ?? request.Id; await _service.SaveToppingAsync(request.Id, request, ct); return NoContent(); }
    [HttpDelete("{id:int}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    { await _service.DeleteToppingAsync(id, ct); return NoContent(); }
}
