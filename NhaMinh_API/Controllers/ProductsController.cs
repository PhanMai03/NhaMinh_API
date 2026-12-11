using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NhaMinh.API.DTOs;
using NhaMinh.API.Interfaces;

namespace NhaMinh.API.Controllers;

/// <summary>API quản trị danh sách món, bao gồm cả món tạm hết.</summary>
[ApiController, Route("api/products"), Authorize(Roles = "Admin")]
public sealed class ProductsController : ControllerBase
{
    private readonly IDrinkService _service;
    public ProductsController(IDrinkService service) => _service = service;

    [HttpGet]
    public Task<IReadOnlyList<DrinkDto>> List(int? categoryId, string? keyword, bool includeUnavailable = false, CancellationToken ct = default) =>
        _service.ListAsync(categoryId, keyword, !includeUnavailable, ct);

    [HttpPatch("{id:int}/availability")]
    public async Task<IActionResult> UpdateAvailability(int id, UpdateAvailabilityDto request, CancellationToken ct)
    {
        await _service.UpdateAvailabilityAsync(id, request.IsAvailable, ct);
        return Ok(new { id, isAvailable = request.IsAvailable });
    }
}
