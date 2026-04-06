namespace SV22T1020479.Shop.Models
{
    /// <summary>
    /// Model đại diện cho một món hàng trong giỏ hàng (Shopping Cart).
    /// Chứa thông tin sản phẩm, số lượng và các tùy chọn đặc thù của trà sữa (đường, đá, topping).
    /// </summary>
    public class CartItem
    {
        /// <summary>
        /// Mã định danh của sản phẩm.
        /// </summary>
        public int ProductID { get; set; }

        /// <summary>
        /// Tên sản phẩm hiển thị.
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// Tên file ảnh của sản phẩm để hiển thị trên giao diện giỏ hàng.
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// Giá bán của sản phẩm tại thời điểm đưa vào giỏ (đã bao gồm cộng thêm giá topping nếu có).
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Số lượng sản phẩm khách hàng đặt.
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Chuỗi tổng hợp các tùy chọn để hiển thị nhanh trên giao diện.
        /// Định dạng ví dụ: "Đường: 50%, Đá: Ít, Trà: Vừa, Topping: Trân châu".
        /// </summary>
        public string Attributes { get; set; }

        /// <summary>
        /// Mức đường được chọn (Dùng cho logic so sánh hoặc chỉnh sửa).
        /// </summary>
        public string Sugar { get; set; }

        /// <summary>
        /// Mức đá được chọn (Dùng cho logic so sánh hoặc chỉnh sửa).
        /// </summary>
        public string Ice { get; set; }

        /// <summary>
        /// Mức trà được chọn (Dùng cho logic so sánh hoặc chỉnh sửa).
        /// </summary>
        public string Tea { get; set; }

        /// <summary>
        /// Danh sách các loại Topping đã chọn dưới dạng chuỗi.
        /// </summary>
        public string Toppings { get; set; }

        /// <summary>
        /// Tổng tiền của dòng hàng này (Giá * Số lượng).
        /// </summary>
        public decimal TotalPrice => Price * Quantity;
    }
}