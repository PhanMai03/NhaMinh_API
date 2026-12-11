using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NhaMinh.API.DTOs;
using NhaMinh.API.Interfaces;
namespace NhaMinh.API.Controllers;
/// <summary>Quản lý bàn và trạng thái bàn.</summary>
[ApiController, Authorize]
[Route("api/tables")]
[Route("api/admin/tables")]
public class TablesController : ControllerBase
{
    private readonly ITableService _service;
    public TablesController(ITableService service) { _service = service; }
    [HttpGet, AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<TableDto>>> List(bool onlyActive, CancellationToken ct)
    { return Ok(await _service.ListAsync(onlyActive, ct)); }
    [HttpPost, HttpPut("{id:int?}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Save(int? id, UpsertTableDto request, CancellationToken ct)
    { request.Id = id ?? request.Id; await _service.SaveAsync(request.Id, request, ct); return NoContent(); }
    [HttpPatch("{id:int}/status"), Authorize(Roles = "Admin,Staff,Barista,Server")]
    public async Task<IActionResult> UpdateStatus(int id, string status, CancellationToken ct)
    { await _service.UpdateStatusAsync(id, status, ct); return NoContent(); }
    [HttpDelete("{id:int}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    { await _service.DeleteAsync(id, ct); return NoContent(); }
}
