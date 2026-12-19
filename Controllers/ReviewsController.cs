using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NhaMinh.API.DTOs;
using NhaMinh.API.Interfaces;

namespace NhaMinh.API.Controllers;

/// <summary>Gửi và tra cứu đánh giá món nước.</summary>
[ApiController, Route("api/reviews")]
public sealed class ReviewsController(IReviewService service) : ControllerBase
{
    [HttpPost, Authorize]
    public async Task<ActionResult<ReviewDto>> Create(CreateReviewDto request, CancellationToken ct)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)) return Unauthorized();
        var result = await service.CreateAsync(userId, request, ct);
        return Created($"/api/reviews/orders/{result.OrderId}", result);
    }

    [HttpGet("drinks/{drinkId:int}"), AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<ReviewDto>>> ListByDrink(int drinkId, CancellationToken ct)
        => Ok(await service.ListByDrinkAsync(drinkId, ct));

    [HttpGet("orders/{orderId:int}"), Authorize]
    public async Task<ActionResult<IReadOnlyList<ReviewDto>>> ListByOrder(int orderId, CancellationToken ct)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)) return Unauthorized();
        return Ok(await service.ListByOrderAsync(userId, orderId, ct));
    }
}
