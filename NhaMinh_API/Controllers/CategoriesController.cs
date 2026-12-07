using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NhaMinh.API.DTOs;
using NhaMinh.API.Interfaces;
namespace NhaMinh.API.Controllers;
/// <summary>Quản lý danh mục món nước.</summary>
[ApiController, Route("api/categories"), Authorize]
public class CategoriesController : ControllerBase
{
    private readonly IMenuMasterService _service;
    public CategoriesController(IMenuMasterService service) { _service = service; }
    [HttpGet, AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<CategoryDto>>> List(bool onlyActive, CancellationToken ct)
    { return Ok(await _service.ListCategoriesAsync(onlyActive, ct)); }
    [HttpPost, HttpPut("{id:int?}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Save(int? id, UpsertCategoryDto request, CancellationToken ct)
    { request.Id = id ?? request.Id; await _service.SaveCategoryAsync(request.Id, request, ct); return NoContent(); }
    [HttpDelete("{id:int}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    { await _service.DeleteCategoryAsync(id, ct); return NoContent(); }
}
