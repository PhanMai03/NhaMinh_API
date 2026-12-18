using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NhaMinh.API.DTOs;
using NhaMinh.API.Interfaces;

namespace NhaMinh.API.Controllers;

[ApiController, Route("api/vouchers"), Authorize]
public class VouchersController(IVoucherService service) : ControllerBase
{
    [HttpGet, Authorize(Roles = "Admin")]
    public async Task<ActionResult<IReadOnlyList<VoucherDto>>> List(CancellationToken ct) => Ok(await service.ListAsync(ct));
    [HttpPost, Authorize(Roles = "Admin")]
    public async Task<ActionResult<VoucherDto>> Create(UpsertVoucherDto request, CancellationToken ct)
    { var created = await service.SaveAsync(null, request, ct); return Created("/api/vouchers", created); }
    [HttpPut("{id:int}"), Authorize(Roles = "Admin")]
    public async Task<ActionResult<VoucherDto>> Update(int id, UpsertVoucherDto request, CancellationToken ct) => Ok(await service.SaveAsync(id, request, ct));
    [HttpDelete("{id:int}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct) { await service.DeleteAsync(id, ct); return NoContent(); }
    [HttpPost("validate")]
    public async Task<ActionResult<VoucherValidationDto>> Validate(ValidateVoucherDto request, CancellationToken ct) => Ok(await service.ValidateAsync(request.Code, request.OrderAmount, ct));
}
