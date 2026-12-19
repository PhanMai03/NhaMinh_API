using System.ComponentModel.DataAnnotations;

namespace NhaMinh.API.DTOs;

/// <summary>Payload tạo đánh giá cho một món trong đơn hàng.</summary>
public class CreateReviewDto
{
    [Required]
    public int OrderId { get; set; }
    [Required]
    public int OrderItemId { get; set; }
    [Range(1, 5)]
    public int Rating { get; set; }
    [MaxLength(1000)]
    public string? Comment { get; set; }
}

/// <summary>Thông tin đánh giá sản phẩm.</summary>
public class ReviewDto
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int OrderItemId { get; set; }
    public int DrinkId { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedDate { get; set; }
}
