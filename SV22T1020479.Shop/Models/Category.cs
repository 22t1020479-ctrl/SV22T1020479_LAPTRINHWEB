/// <summary>
/// Model đại diện cho loại sản phẩm (Category) trong hệ thống.
/// Dùng để phân loại sản phẩm như: Trà sữa, Topping, Trà trái cây, v.v.
/// </summary>
public class Category
{
    /// <summary>
    /// Mã định danh duy nhất của loại sản phẩm (Khóa chính trong Database).
    /// </summary>
    public int CategoryID { get; set; }

    /// <summary>
    /// Tên của loại sản phẩm (Ví dụ: "Topping", "Trà sữa Đặc Biệt").
    /// Có thể để trống (Nullable).
    /// </summary>
    public string? CategoryName { get; set; }

    /// <summary>
    /// Mô tả chi tiết về loại sản phẩm này.
    /// Có thể để trống (Nullable).
    /// </summary>
    public string? Description { get; set; }
}