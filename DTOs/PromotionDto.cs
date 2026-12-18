using System.ComponentModel.DataAnnotations;

namespace NhaMinh.API.DTOs;

public sealed class UpsertBannerDto
{
    [Required, MaxLength(200)] public string Title { get; set; } = string.Empty;
    [Required, MaxLength(1000)] public string ImageUrl { get; set; } = string.Empty;
    [MaxLength(1000)] public string? LinkUrl { get; set; }
    [Range(0, int.MaxValue)] public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset? StartDate { get; set; }
    public DateTimeOffset? EndDate { get; set; }
}

public sealed class BannerDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string? LinkUrl { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
    public DateTimeOffset? StartDate { get; set; }
    public DateTimeOffset? EndDate { get; set; }
}

public sealed class UpdateBannerActiveDto { public bool IsActive { get; set; } }

public sealed class UpsertVoucherDto
{
    [Required, MaxLength(50)] public string Code { get; set; } = string.Empty;
    [Required, MaxLength(200)] public string Name { get; set; } = string.Empty;
    [Required] public string DiscountType { get; set; } = "Percentage";
    [Range(typeof(decimal), "0.01", "999999999")] public decimal DiscountValue { get; set; }
    [Range(typeof(decimal), "0", "999999999")] public decimal MinimumOrderAmount { get; set; }
    [Range(typeof(decimal), "0.01", "999999999")] public decimal? MaximumDiscountAmount { get; set; }
    public DateTimeOffset StartDate { get; set; }
    public DateTimeOffset EndDate { get; set; }
    [Range(1, int.MaxValue)] public int? UsageLimit { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class VoucherDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string DiscountType { get; set; } = string.Empty;
    public decimal DiscountValue { get; set; }
    public decimal MinimumOrderAmount { get; set; }
    public decimal? MaximumDiscountAmount { get; set; }
    public DateTimeOffset StartDate { get; set; }
    public DateTimeOffset EndDate { get; set; }
    public int? UsageLimit { get; set; }
    public int UsedCount { get; set; }
    public bool IsActive { get; set; }
}

public sealed class ValidateVoucherDto
{
    [Required, MaxLength(50)] public string Code { get; set; } = string.Empty;
    [Range(typeof(decimal), "0", "999999999")] public decimal OrderAmount { get; set; }
}

public sealed class VoucherValidationDto
{
    public string Code { get; set; } = string.Empty;
    public decimal OrderAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal FinalAmount { get; set; }
}
