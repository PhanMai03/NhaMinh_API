using Microsoft.EntityFrameworkCore;
using NhaMinh.API.Data;
using NhaMinh.API.DTOs;
using NhaMinh.API.Entities;
using NhaMinh.API.Interfaces;

namespace NhaMinh.API.Services;

public sealed class VoucherService(AppDbContext db) : IVoucherService
{
    private static readonly string[] Types = ["Percentage", "FixedAmount"];

    public async Task<IReadOnlyList<VoucherDto>> ListAsync(CancellationToken ct) => await db.Vouchers.AsNoTracking().Where(x => !x.IsDeleted).OrderByDescending(x => x.Id).Select(MapExpression).ToListAsync(ct);

    public async Task<VoucherDto> SaveAsync(int? id, UpsertVoucherDto request, CancellationToken ct)
    {
        var type = Types.FirstOrDefault(x => x.Equals(request.DiscountType, StringComparison.OrdinalIgnoreCase)) ?? throw new AppException("Loại giảm giá không hợp lệ.");
        if (request.EndDate <= request.StartDate) throw new AppException("Hạn dùng phải sau thời gian bắt đầu.");
        if (type == "Percentage" && request.DiscountValue > 100) throw new AppException("Giảm theo phần trăm không được vượt quá 100.");
        var code = request.Code.Trim().ToUpperInvariant();
        if (await db.Vouchers.AnyAsync(x => x.Code == code && x.Id != id && !x.IsDeleted, ct)) throw new AppException("Mã voucher đã tồn tại.", 409);
        var voucher = id.HasValue ? await db.Vouchers.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct) : null;
        if (id.HasValue && voucher is null) throw new AppException("Không tìm thấy voucher.", 404);
        voucher ??= new Voucher { CreatedDate = DateTime.UtcNow };
        voucher.Code = code; voucher.Name = request.Name.Trim(); voucher.DiscountType = type; voucher.DiscountValue = request.DiscountValue;
        voucher.MinimumOrderAmount = request.MinimumOrderAmount; voucher.MaximumDiscountAmount = request.MaximumDiscountAmount;
        voucher.StartDate = request.StartDate; voucher.EndDate = request.EndDate; voucher.UsageLimit = request.UsageLimit; voucher.IsActive = request.IsActive; voucher.UpdatedDate = DateTime.UtcNow;
        if (!id.HasValue) db.Vouchers.Add(voucher);
        await db.SaveChangesAsync(ct); return Map(voucher);
    }

    public async Task DeleteAsync(int id, CancellationToken ct) { var x = await Find(id, ct); x.IsDeleted = true; x.UpdatedDate = DateTime.UtcNow; await db.SaveChangesAsync(ct); }

    public async Task<VoucherValidationDto> ValidateAsync(string code, decimal orderAmount, CancellationToken ct)
    {
        var x = await FindUsable(code, orderAmount, ct); var discount = Calculate(x, orderAmount);
        return new VoucherValidationDto { Code = x.Code, OrderAmount = orderAmount, DiscountAmount = discount, FinalAmount = orderAmount - discount };
    }

    public async Task<(int Id, string Code, decimal Discount)> ReserveAsync(string code, decimal orderAmount, CancellationToken ct)
    {
        var x = await FindUsable(code, orderAmount, ct);
        var discount = Calculate(x, orderAmount);
        var affected = await db.Vouchers.Where(v => v.Id == x.Id && (!v.UsageLimit.HasValue || v.UsedCount < v.UsageLimit.Value))
            .ExecuteUpdateAsync(setters => setters.SetProperty(v => v.UsedCount, v => v.UsedCount + 1).SetProperty(v => v.UpdatedDate, DateTime.UtcNow), ct);
        if (affected == 0) throw new AppException("Voucher đã hết lượt sử dụng.");
        return (x.Id, x.Code, discount);
    }

    private async Task<Voucher> FindUsable(string code, decimal amount, CancellationToken ct)
    {
        var x = await db.Vouchers.FirstOrDefaultAsync(v => v.Code == code.Trim().ToUpper() && !v.IsDeleted, ct) ?? throw new AppException("Mã voucher không tồn tại.", 400);
        var now = DateTimeOffset.UtcNow;
        if (!x.IsActive || now < x.StartDate || now > x.EndDate) throw new AppException("Voucher đã hết hạn hoặc chưa được kích hoạt.");
        if (x.UsageLimit.HasValue && x.UsedCount >= x.UsageLimit) throw new AppException("Voucher đã hết lượt sử dụng.");
        if (amount < x.MinimumOrderAmount) throw new AppException($"Đơn hàng tối thiểu để dùng voucher là {x.MinimumOrderAmount:N0}.");
        return x;
    }
    private static decimal Calculate(Voucher x, decimal amount) { var value = x.DiscountType == "Percentage" ? amount * x.DiscountValue / 100 : x.DiscountValue; if (x.MaximumDiscountAmount.HasValue) value = Math.Min(value, x.MaximumDiscountAmount.Value); return Math.Min(Math.Max(value, 0), amount); }
    private async Task<Voucher> Find(int id, CancellationToken ct) => await db.Vouchers.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct) ?? throw new AppException("Không tìm thấy voucher.", 404);
    private static VoucherDto Map(Voucher x) => new() { Id = x.Id, Code = x.Code, Name = x.Name, DiscountType = x.DiscountType, DiscountValue = x.DiscountValue, MinimumOrderAmount = x.MinimumOrderAmount, MaximumDiscountAmount = x.MaximumDiscountAmount, StartDate = x.StartDate, EndDate = x.EndDate, UsageLimit = x.UsageLimit, UsedCount = x.UsedCount, IsActive = x.IsActive };
    private static readonly System.Linq.Expressions.Expression<Func<Voucher, VoucherDto>> MapExpression = x => new VoucherDto { Id = x.Id, Code = x.Code, Name = x.Name, DiscountType = x.DiscountType, DiscountValue = x.DiscountValue, MinimumOrderAmount = x.MinimumOrderAmount, MaximumDiscountAmount = x.MaximumDiscountAmount, StartDate = x.StartDate, EndDate = x.EndDate, UsageLimit = x.UsageLimit, UsedCount = x.UsedCount, IsActive = x.IsActive };
}
