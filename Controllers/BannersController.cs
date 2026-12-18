using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NhaMinh.API.DTOs;
using NhaMinh.API.Interfaces;

namespace NhaMinh.API.Controllers;

[ApiController, Route("api/banners")]
public class BannersController(IBannerService service) : ControllerBase
{
    [HttpGet, AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<BannerDto>>> Public(CancellationToken ct) => Ok(await service.ListAsync(true, ct));

    [HttpGet("admin"), Authorize(Roles = "Admin")]
    public async Task<ActionResult<IReadOnlyList<BannerDto>>> Admin(CancellationToken ct) => Ok(await service.ListAsync(false, ct));

    [HttpPost, Authorize(Roles = "Admin")]
    public async Task<ActionResult<BannerDto>> Create(UpsertBannerDto request, CancellationToken ct)
    {
        var created = await service.SaveAsync(null, request, ct);
        return Created("/api/banners/admin", created);
    }

    [HttpPut("{id:int}"), Authorize(Roles = "Admin")]
    public async Task<ActionResult<BannerDto>> Update(int id, UpsertBannerDto request, CancellationToken ct) => Ok(await service.SaveAsync(id, request, ct));
    [HttpPatch("{id:int}/active"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> SetActive(int id, UpdateBannerActiveDto request, CancellationToken ct) { await service.SetActiveAsync(id, request.IsActive, ct); return Ok(new { id, request.IsActive }); }
    [HttpDelete("{id:int}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct) { await service.DeleteAsync(id, ct); return NoContent(); }
}
