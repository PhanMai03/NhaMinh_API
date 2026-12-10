using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NhaMinh.API.DTOs;
using NhaMinh.API.Interfaces;

namespace NhaMinh.API.Controllers;

/// <summary>Quản lý giỏ hàng của người dùng.</summary>
[ApiController, Route("api/cart"), Authorize]
public class CartController : ControllerBase
{
    private readonly ICartService _service;

    public CartController(ICartService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<CartSummaryDto>> Get(CancellationToken ct)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        return Ok(await _service.GetCartAsync(userId, ct));
    }

    [HttpPost]
    public async Task<ActionResult<CartSummaryDto>> Add(AddCartItemDto request, CancellationToken ct)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        return Ok(await _service.AddItemAsync(userId, request, ct));
    }

    [HttpPatch("{id:int}")]
    public async Task<IActionResult> UpdateQuantity(int id, UpdateCartItemQuantityDto request, CancellationToken ct)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        await _service.UpdateQuantityAsync(userId, id, request.Quantity, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Remove(int id, CancellationToken ct)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        await _service.RemoveItemAsync(userId, id, ct);
        return NoContent();
    }

    [HttpDelete]
    public async Task<IActionResult> Clear(CancellationToken ct)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        await _service.ClearCartAsync(userId, ct);
        return NoContent();
    }

    private bool TryGetUserId(out int userId)
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out userId);
    }
}
