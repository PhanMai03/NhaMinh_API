using NhaMinh.API.DTOs;
namespace NhaMinh.API.Interfaces;
public interface ITableService
{
    Task<IReadOnlyList<TableDto>> ListAsync(bool onlyActive, CancellationToken ct);
    Task SaveAsync(int? id, UpsertTableDto request, CancellationToken ct);
    Task UpdateStatusAsync(int id, string status, CancellationToken ct);
    Task DeleteAsync(int id, CancellationToken ct);
}
