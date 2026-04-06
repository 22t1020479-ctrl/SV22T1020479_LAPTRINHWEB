/// <summary>
/// Model đại diện cho thông tin chỉnh sửa một món hàng trong giỏ hàng.
/// Được sử dụng khi người dùng thay đổi tùy chọn (đường, đá, topping) hoặc số lượng của món đã chọn.
/// </summary>
public class CartEditModel
{
    /// <summary>
    /// ID của sản phẩm cần chỉnh sửa.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Mức đường cũ trước khi chỉnh sửa (dùng để định danh item cũ trong session).
    /// </summary>
    public string OldSugar { get; set; }

    /// <summary>
    /// Mức đá cũ trước khi chỉnh sửa (dùng để định danh item cũ trong session).
    /// </summary>
    public string OldIce { get; set; }

    /// <summary>
    /// Mức đường mới người dùng vừa chọn.
    /// </summary>
    public string NewSugar { get; set; }

    /// <summary>
    /// Mức đá mới người dùng vừa chọn.
    /// </summary>
    public string NewIce { get; set; }

    /// <summary>
    /// Danh sách các loại Topping mới được chọn (thường là chuỗi phân cách bởi dấu phẩy).
    /// </summary>
    public string NewToppings { get; set; }

    /// <summary>
    /// Số lượng sản phẩm sau khi thay đổi.
    /// </summary>
    public int Quantity { get; set; }
}