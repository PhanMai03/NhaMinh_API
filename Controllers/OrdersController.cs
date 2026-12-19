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

    [HttpPatch("{id:int}/table"), Authorize(Roles = "Admin,Staff,Server")]
    public async Task<ActionResult<OrderDto>> MoveTable(int id, MoveOrderTableDto request, CancellationToken ct)
        => Ok(await _service.MoveToTableAsync(id, request.TableId, ct));

    [HttpPatch("{orderId:int}/items/{itemId:int}"), Authorize(Roles = "Admin,Staff,Barista,Server")]
    public async Task<ActionResult<OrderDto>> UpdateItem(int orderId, int itemId, UpdateOrderItemDto request, CancellationToken ct)
        => Ok(await _service.UpdateItemAsync(orderId, itemId, request, ct));

    [HttpPost("{id:int}/merge"), Authorize(Roles = "Admin,Staff,Server")]
    public async Task<ActionResult<OrderDto>> Merge(int id, MergeOrderDto request, CancellationToken ct)
        => Ok(await _service.MergeAsync(id, request.TargetOrderId, ct));

    [HttpPost("{orderId:int}/items/{itemId:int}/split"), Authorize(Roles = "Admin,Staff,Server")]
    public async Task<ActionResult<OrderDto>> SplitItem(int orderId, int itemId, SplitOrderItemDto request, CancellationToken ct)
        => Ok(await _service.SplitItemAsync(orderId, itemId, request, ct));

    [HttpPost("{orderId:int}/items/{itemId:int}/cancel"), Authorize(Roles = "Admin,Staff,Barista,Server")]
    public async Task<ActionResult<OrderDto>> CancelItemQuantity(int orderId, int itemId, CancelOrderItemQuantityDto request, CancellationToken ct)
        => Ok(await _service.CancelItemQuantityAsync(orderId, itemId, request, ct));

    [HttpGet("{id:int}/print/bill"), Authorize(Roles = "Admin,Staff,Server")]
    public async Task<ActionResult<OrderBillPrintDto>> PrintBill(int id, CancellationToken ct)
        => Ok(await _service.GetBillPrintAsync(id, ct));

    [HttpGet("{id:int}/print/cup-labels"), Authorize(Roles = "Admin,Staff,Barista,Server")]
    public async Task<ActionResult<IReadOnlyList<CupLabelPrintDto>>> PrintCupLabels(int id, CancellationToken ct)
        => Ok(await _service.GetCupLabelsPrintAsync(id, ct));

    private bool TryGetUserId(out int userId)
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out userId);
    }
}
