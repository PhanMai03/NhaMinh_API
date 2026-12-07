using NhaMinh.API.DTOs;
using NhaMinh.API.Entities;
using NhaMinh.API.Interfaces;
namespace NhaMinh.API.Services;
public class TableService : ITableService
{
    private readonly ITableRepository _tables;
    public TableService(ITableRepository tables) { _tables = tables; }
    public async Task<IReadOnlyList<TableDto>> ListAsync(bool onlyActive, CancellationToken ct) { return (await _tables.GetAllAsync(onlyActive, ct)).Select(Map).ToList(); }
    public async Task SaveAsync(int? id, UpsertTableDto request, CancellationToken ct)
    { var x = id.HasValue ? await _tables.GetByIdAsync(id.Value, ct) ?? throw new AppException("Không tìm thấy bàn.", 404) : new DiningTable(); x.TableName = request.TableName.Trim(); x.Status = request.Status; x.IsActive = request.IsActive; if (id.HasValue) { if (!await _tables.UpdateAsync(x, ct)) throw new AppException("Không tìm thấy bàn.", 404); } else { await _tables.CreateAsync(x, ct); } }
    public async Task UpdateStatusAsync(int id, string status, CancellationToken ct) { if (status != "Available" && status != "Occupied") throw new AppException("Trạng thái bàn không hợp lệ."); if (!await _tables.UpdateStatusAsync(id, status, ct)) throw new AppException("Không tìm thấy bàn.", 404); }
    public async Task DeleteAsync(int id, CancellationToken ct) { if (!await _tables.SoftDeleteAsync(id, ct)) throw new AppException("Không tìm thấy bàn để xóa.", 404); }
    private static TableDto Map(DiningTable x) { return new TableDto { Id = x.Id, TableName = x.TableName, Status = x.Status, IsActive = x.IsActive }; }
}
