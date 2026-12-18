using NhaMinh.API.DTOs;

namespace NhaMinh.API.Interfaces;

public interface IVoucherService
{
    Task<IReadOnlyList<VoucherDto>> ListAsync(CancellationToken ct);
    Task<VoucherDto> SaveAsync(int? id, UpsertVoucherDto request, CancellationToken ct);
    Task DeleteAsync(int id, CancellationToken ct);
    Task<VoucherValidationDto> ValidateAsync(string code, decimal orderAmount, CancellationToken ct);
    Task<(int Id, string Code, decimal Discount)> ReserveAsync(string code, decimal orderAmount, CancellationToken ct);
}
