using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NhaMinh.API.DTOs;
using NhaMinh.API.Constants;
using NhaMinh.API.Interfaces;

namespace NhaMinh.API.Controllers;

/// <summary>Quản lý đơn hàng và đặt món.</summary>
[ApiController, Authorize]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _service;

    public OrdersController(IOrderService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<ActionResult<OrderDto>> Create(CreateOrderDto request, CancellationToken ct)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var created = await _service.CreateOrderAsync(userId, request, ct);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpGet("my")]
    public async Task<ActionResult<IReadOnlyList<OrderDto>>> MyOrders(CancellationToken ct)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        if (RoleCodes.IsEmployee(role))
            return Ok(await _service.GetAllOrdersAsync(null, ct));
        return Ok(await _service.GetMyOrdersAsync(userId, ct));
    }

    [HttpGet, Authorize(Roles = "Admin,Staff,Barista,Server")]
    public async Task<ActionResult<IReadOnlyList<OrderDto>>> List(string? status, CancellationToken ct)
    {
        return Ok(await _service.GetAllOrdersAsync(status, ct));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDto>> Get(int id, CancellationToken ct)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        return Ok(await _service.GetByIdAsync(id, userId, role, ct));
    }

    [HttpPatch("{id:int}/status"), Authorize(Roles = "Admin,Staff,Barista,Server")]
    public async Task<IActionResult> UpdateStatus(int id, UpdateOrderStatusDto request, CancellationToken ct)
    {
        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        await _service.UpdateStatusAsync(id, request, role, ct);
        return NoContent();
    }

    private bool TryGetUserId(out int userId)
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out userId);
    }
}
