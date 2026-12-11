using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NhaMinh.API.DTOs;
using NhaMinh.API.Interfaces;

namespace NhaMinh.API.Controllers;

[ApiController, Route("api/expenses"), Authorize(Roles = "Admin")]
public sealed class ExpensesController : ControllerBase
{
    private readonly IExpenseService _service;
    public ExpensesController(IExpenseService service) => _service = service;
    [HttpGet] public Task<IReadOnlyList<ExpenseDto>> List(int? month, int? year, string? category, CancellationToken ct) => _service.GetAllAsync(month, year, category, ct);
    [HttpGet("{id:int}")] public Task<ExpenseDto> Get(int id, CancellationToken ct) => _service.GetByIdAsync(id, ct);
    [HttpPost] public async Task<ActionResult<ExpenseDto>> Create(UpsertExpenseDto request, CancellationToken ct) { var result = await _service.CreateAsync(request, ct); return Created($"/api/expenses/{result.Id}", result); }
    [HttpPut("{id:int}")] public Task<ExpenseDto> Update(int id, UpsertExpenseDto request, CancellationToken ct) => _service.UpdateAsync(id, request, ct);
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id, CancellationToken ct) { await _service.DeleteAsync(id, ct); return NoContent(); }
}
