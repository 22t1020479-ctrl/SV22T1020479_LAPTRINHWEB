namespace SV22T1020479.Shop.Models
{
    /// <summary>
    /// Model đại diện cho chi tiết của một dòng sản phẩm trong đơn hàng (Bảng OrderDetails).
    /// Lưu trữ thông tin cụ thể về số lượng, giá bán tại thời điểm đặt và các tùy chọn đi kèm.
    /// </summary>
    public class OrderDetail
    {
        /// <summary>
        /// Mã định danh của đơn hàng (Khóa ngoại liên kết với bảng Orders).
        /// Một phần của khóa chính kết hợp.
        /// </summary>
        public int OrderID { get; set; }

        /// <summary>
        /// Mã định danh của sản phẩm (Khóa ngoại liên kết với bảng Products).
        /// Một phần của khóa chính kết hợp.
        /// </summary>
        public int ProductID { get; set; }

        /// <summary>
        /// Số lượng sản phẩm cho dòng này trong đơn hàng.
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Giá bán thực tế tại thời điểm đặt hàng (có thể khác giá gốc do khuyến mãi hoặc topping).
        /// </summary>
        public decimal SalePrice { get; set; }

        /// <summary>
        /// Chuỗi lưu trữ các tùy chọn đặc thù của món ăn/đồ uống.
        /// Ví dụ: "Đường: 50%, Đá: Ít, Topping: Trân châu đen".
        /// </summary>
        public string? Attributes { get; set; }

        /// <summary>
        /// Thuộc tính điều hướng (Navigation Property) dẫn đến thông tin chi tiết của sản phẩm.
        /// Giúp Entity Framework thực hiện Join bảng để lấy Tên sản phẩm, Ảnh, v.v.
        /// </summary>
        public virtual Product? Product { get; set; }
    }
}